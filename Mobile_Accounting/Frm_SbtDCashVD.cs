namespace Mobile_Accounting
{
    using AMS.Profile;
    using Atf.UI;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Globalization;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using TakHesab.n_hesabdataDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_SbtDCashVD : Form
    {
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private bool bool_0;
        private RadButton btn_Check;
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private CheckBox checkBox1;
        private CheckBox checkBox4;
        private CheckBox chk_chapfaktor;
        private CheckBox chk_Check;
        private CheckBox chkbox_Bedehkar;
        private CheckBox chkbox_Bestankar;
        private CheckBox chkbox_takhfif;
        private Class2 class2_0;
        private ComboBox cmb_hesab;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_2;
        private double double_0;
        private double double_1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private IContainer icontainer_0;
        private khadamatTableAdapter khadamatTableAdapter_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label lbl_rprman;
        private Label lblbestankar;
        private string mHiEbXnOtu;
        private StiReportDataSource n_hesabdataDataSet;
        private TakHesab.n_hesabdataDataSet n_hesabdataDataSet_0;
        private OrdersTableAdapter ordersTableAdapter_0;
        private RadButton radButton1;
        private RadioButton rdb_A4Rasmi;
        private RadioButton rdb_A5;
        private RadioButton rdb_A6;
        private RadioButton rdb_forooshgah;
        private RadioButton rdb_Pozforooshgah;
        private RadioButton rdb_tamirkar;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private StiReport stiReport_2;
        private StiReport stiReport_3;
        private StiReport stiReport_4;
        private StiReport stiReport_5;
        private string string_0;
        private string string_1;
        private string string_10;
        private string string_11;
        private string string_12;
        private string string_13;
        private string string_14;
        private string string_15;
        private string string_16;
        private string string_17;
        private string string_18;
        private string string_19;
        private string string_2;
        private string string_20;
        private string string_21;
        private string string_22;
        private string string_23;
        private string string_24;
        private string string_25;
        private string string_26;
        private string string_27;
        private string string_28;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private string string_9;
        private System.Windows.Forms.TextBox textBox1;
        private StiReportDataSource textBox1_1;
        private StiReportDataSource textBox1_2;
        private StiReportDataSource textBox1_3;
        private System.Windows.Forms.TextBox txt_Bedehkar;
        private System.Windows.Forms.TextBox txt_Checkamount;
        private System.Windows.Forms.TextBox txt_Cost;
        private System.Windows.Forms.TextBox txt_CtmID;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_For;
        private System.Windows.Forms.TextBox txt_MCash;
        private System.Windows.Forms.TextBox txt_Name;
        private System.Windows.Forms.TextBox txt_Takhfif;

        public Frm_SbtDCashVD()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_2 = "0";
            this.string_6 = "1";
            this.string_7 = "";
            this.string_8 = "0";
            this.string_10 = "0";
            this.string_16 = "0";
            this.string_18 = "0";
            this.string_19 = "0";
            this.string_20 = "0";
            this.mHiEbXnOtu = "0";
            this.string_21 = "";
            this.string_27 = "99999";
            this.InitializeComponent();
        }

        private void btn_Check_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.string_13 == "1")
                {
                    Frm_SbtDCheck check2 = new Frm_SbtDCheck {
                        Datacheckamount = this.string_25,
                        Dataforb = this.txt_For.Text,
                        DataIdclose = "1",
                        DataCtmName = this.string_12,
                        Datamaxfakid123 = this.string_3
                    };
                    check2.ShowDialog();
                    if (Class1.string_4 == "0")
                    {
                        this.btn_Check.Enabled = false;
                        this.chk_Check.Enabled = false;
                        this.txt_Checkamount.Enabled = false;
                        this.btn_Sabt.Focus();
                        this.btn_Enseraf.Enabled = false;
                        this.btn_Sabt.Enabled = true;
                        Class1.string_4 = "1";
                    }
                }
                else if (this.string_10 != "0")
                {
                    string str = this.class2_0.method_5("SELECT FName + ' ' + LName + '-' + TPhone AS Fullname FROM Customers where ID= " + this.txt_CtmID.Text + " ");
                    Frm_SbtDCheck check4 = new Frm_SbtDCheck {
                        Datacheckamount = this.string_25,
                        Dataforb = this.txt_For.Text,
                        DataIdclose = "3",
                        DataCtmName = str,
                        DataIdessen = this.string_10
                    };
                    check4.ShowDialog();
                    if (Class1.string_4 == "0")
                    {
                        this.btn_Check.Enabled = false;
                        this.chk_Check.Enabled = false;
                        this.txt_Checkamount.Enabled = false;
                        this.btn_Sabt.Focus();
                        this.btn_Enseraf.Enabled = false;
                        this.btn_Sabt.Enabled = true;
                        Class1.string_4 = "1";
                    }
                }
                else
                {
                    string str2 = this.class2_0.method_5("SELECT FName + ' ' + LName + '-' + TPhone AS Fullname FROM Customers where ID= " + this.txt_CtmID.Text + " ");
                    Frm_SbtDCheck check6 = new Frm_SbtDCheck {
                        Datacheckamount = this.string_25,
                        Dataforb = this.txt_For.Text,
                        DataIdclose = "2",
                        DataCtmName = str2,
                        Dataorderidc = this.string_14
                    };
                    check6.ShowDialog();
                    if (Class1.string_4 == "0")
                    {
                        this.btn_Check.Enabled = false;
                        this.chk_Check.Enabled = false;
                        this.txt_Checkamount.Enabled = false;
                        this.btn_Sabt.Focus();
                        this.btn_Enseraf.Enabled = false;
                        this.btn_Sabt.Enabled = true;
                        Class1.string_4 = "1";
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "ثبت چک انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            Class1.string_3 = "3";
            base.Close();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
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

        private void chk_chapfaktor_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chk_chapfaktor.Checked)
            {
                this.rdb_A5.Enabled = true;
                this.rdb_A6.Enabled = true;
                this.rdb_A4Rasmi.Enabled = true;
            }
            else
            {
                this.rdb_A5.Enabled = false;
                this.rdb_A6.Enabled = false;
                this.rdb_A4Rasmi.Enabled = false;
            }
        }

        private void chk_Check_CheckedChanged(object sender, EventArgs e)
        {
            if (!this.chk_Check.Checked)
            {
                this.txt_Checkamount.Enabled = false;
                this.txt_Checkamount.Text = "0";
                if (this.txt_Checkamount.Text != "")
                {
                    this.string_25 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                    double num = System.Convert.ToDouble(this.string_25);
                    double num3 = System.Convert.ToDouble(this.string_24) - num;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                this.chkbox_Bedehkar.Enabled = true;
                this.btn_Check.Enabled = false;
                this.btn_Sabt.Enabled = true;
                if (!this.chkbox_Bedehkar.Checked && !this.chkbox_takhfif.Checked)
                {
                    this.txt_Cost.Text = this.string_22;
                }
                if (this.chkbox_takhfif.Checked)
                {
                    this.string_26 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                    double num4 = System.Convert.ToDouble(this.string_26);
                    double num6 = System.Convert.ToDouble(this.string_22) - num4;
                    this.txt_Cost.Text = System.Convert.ToString(num6);
                }
            }
            if (this.chk_Check.Checked)
            {
                this.txt_Checkamount.Enabled = true;
                this.chkbox_Bedehkar.Enabled = false;
                this.btn_Sabt.Enabled = false;
            }
            this.string_24 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
        }

        private void chkbox_Bedehkar_CheckedChanged(object sender, EventArgs e)
        {
            if (!this.chkbox_Bedehkar.Checked)
            {
                this.txt_Bedehkar.Enabled = false;
                this.txt_Bedehkar.Text = "0";
                if (this.txt_Bedehkar.Text != "")
                {
                    this.string_23 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                    double num = System.Convert.ToDouble(this.string_23);
                    double num3 = System.Convert.ToDouble(this.string_24) - num;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                if (!this.chkbox_takhfif.Checked && !this.chk_Check.Checked)
                {
                    this.txt_Cost.Text = this.string_22;
                }
                if (this.chkbox_takhfif.Checked)
                {
                    this.string_26 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                    double num4 = System.Convert.ToDouble(this.string_26);
                    double num6 = System.Convert.ToDouble(this.string_22) - num4;
                    this.txt_Cost.Text = System.Convert.ToString(num6);
                }
                this.chk_Check.Enabled = true;
            }
            if (this.chkbox_Bedehkar.Checked)
            {
                this.txt_Bedehkar.Enabled = true;
                this.chk_Check.Enabled = false;
            }
            this.string_24 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
        }

        private void chkbox_Bedehkar_Enter(object sender, EventArgs e)
        {
        }

        private void chkbox_Bestankar_CheckedChanged(object sender, EventArgs e)
        {
            if (this.double_1 > 0.0)
            {
                if (this.chkbox_Bestankar.Checked)
                {
                    double num = System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) - this.double_1;
                    this.txt_Cost.Text = System.Convert.ToString(num);
                }
                if (!this.chkbox_Bestankar.Checked)
                {
                    double num2 = System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) + this.double_1;
                    this.txt_Cost.Text = System.Convert.ToString(num2);
                }
            }
            if (this.double_1 < 0.0)
            {
                if (this.chkbox_Bestankar.Checked)
                {
                    double num3 = System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) - this.double_1;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                if (!this.chkbox_Bestankar.Checked)
                {
                    double num4 = System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) + this.double_1;
                    this.txt_Cost.Text = System.Convert.ToString(num4);
                }
            }
        }

        private void chkbox_takhfif_CheckedChanged(object sender, EventArgs e)
        {
            if (!this.chkbox_takhfif.Checked)
            {
                this.txt_Takhfif.Text = "0";
                if (this.txt_Takhfif.Text != "")
                {
                    this.string_26 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                    double num = System.Convert.ToDouble(this.string_26);
                    double num3 = System.Convert.ToDouble(this.string_24) - num;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                if (!this.chkbox_Bedehkar.Checked && !this.chk_Check.Checked)
                {
                    this.txt_Cost.Text = this.string_22;
                }
                if (this.chkbox_Bedehkar.Checked)
                {
                    this.string_23 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                    double num4 = System.Convert.ToDouble(this.string_23);
                    double num6 = System.Convert.ToDouble(this.string_22) - num4;
                    this.txt_Cost.Text = System.Convert.ToString(num6);
                }
                if (this.chk_Check.Checked)
                {
                    this.string_25 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                    double num7 = System.Convert.ToDouble(this.string_25);
                    double num9 = System.Convert.ToDouble(this.string_22) - num7;
                    this.txt_Cost.Text = System.Convert.ToString(num9);
                }
                this.txt_Takhfif.Enabled = false;
            }
            if (this.chkbox_takhfif.Checked)
            {
                this.txt_Takhfif.Enabled = true;
                this.string_24 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
            }
        }

        private void cmb_hesab_SelectedIndexChanged(object sender, EventArgs e)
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

        private void eJfEtTiuhj(object sender, KeyEventArgs e)
        {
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

        private void Frm_SbtDCashVD_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Frm_SbtDCashVD_Load(object sender, EventArgs e)
        {
            this.khadamatTableAdapter_0.Fill(this.n_hesabdataDataSet_0.khadamat);
            this.txt_Takhfif.MaxLength = 0x13;
            this.txt_Bedehkar.MaxLength = 0x13;
            this.txt_Checkamount.MaxLength = 0x13;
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
                this.string_24 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                this.string_21 = this.string_24;
                double num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT TMoney FROM Cash1 where ID= " + 1 + " "));
                this.txt_MCash.Text = System.Convert.ToString(num3);
                this.label6.Text = "موجودی صندوق شماره " + 1 + ":";
                this.lbl_rprman.Text = "(صندوق فروشگاه)";
                if (this.double_1 > 0.0)
                {
                    string str4 = System.Convert.ToString(this.double_1);
                    if (str4 != string.Empty)
                    {
                        str4 = string.Format("{0:N0}", double.Parse(str4.Replace(",", "")));
                    }
                    this.lblbestankar.Text = "مشتری مبلغ " + str4 + "ریال بیعانه بابت این سفارش پرداخت کرده است.این مبلغ به صورت خودکار از هزینه کل تعمیر کسر گردیده است.";
                    this.chkbox_Bestankar.Checked = true;
                    this.lblbestankar.Visible = true;
                    this.string_24 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                }
                if (this.string_0 == "dis")
                {
                    this.btn_Enseraf.Enabled = false;
                }
                if (this.string_0 == "disall")
                {
                    this.btn_Enseraf.Enabled = false;
                    this.chkbox_Bedehkar.Enabled = false;
                    this.chk_Check.Enabled = false;
                }
                if (this.string_9 == "1")
                {
                    this.btn_Enseraf.Enabled = false;
                }
                if (this.string_11 == "1")
                {
                    this.btn_Enseraf.Enabled = false;
                }
                this.string_22 = this.string_24;
                if (this.lbl_rprman.Text == "(صندوق فروشگاه)")
                {
                    this.rdb_forooshgah.Checked = true;
                    this.rdb_tamirkar.Enabled = false;
                }
                if (this.bool_0)
                {
                    this.rdb_forooshgah.Enabled = false;
                    this.rdb_tamirkar.Enabled = false;
                }
                if ((this.string_4 == "1") | (this.string_4 == "02"))
                {
                    this.chkbox_takhfif.Enabled = false;
                }
            }
            catch
            {
                MessageBox.Show("برنامه قادر به آماده سازی صحیح فرم دریافت وجه نقد نیست");
                base.Close();
                return;
            }
            if (this.txt_Cost.Text.Contains("-"))
            {
                this.rdb_Pozforooshgah.Enabled = false;
            }
            if (this.string_18 == "1")
            {
                this.rdb_forooshgah.Checked = true;
            }
            if (this.string_19 == "1")
            {
                this.rdb_Pozforooshgah.Checked = true;
                this.cmb_hesab.Text = this.string_20;
                this.string_28 = this.mHiEbXnOtu;
            }
            SqlTransaction transaction = null;
            SqlConnection connection = new SqlConnection {
                ConnectionString = Class2.string_1
            };
            SqlCommand command = new SqlCommand {
                Connection = connection
            };
            connection.Open();
            transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
            SqlDataReader reader = null;
            string str5 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
            SqlTransaction transaction2 = null;
            SqlConnection connection2 = new SqlConnection {
                ConnectionString = Class2.string_1
            };
            SqlCommand command2 = new SqlCommand {
                Connection = connection2
            };
            connection2.Open();
            transaction2 = connection2.BeginTransaction(IsolationLevel.RepeatableRead);
            SqlDataReader reader2 = null;
            if (str5 != "0")
            {
                int num4 = int.Parse(this.class2_0.method_5("SELECT ID FROM Customers where ID=" + this.txt_CtmID.Text));
                string str6 = "1";
                if (this.string_17 == "3")
                {
                    str6 = "3";
                }
                if (this.string_17 == "9")
                {
                    str6 = "9";
                }
                if (!((this.double_1 > 0.0) & this.chkbox_Bestankar.Checked))
                {
                    if (this.string_16 != "0")
                    {
                        bool flag = false;
                        try
                        {
                            reader = new SqlCommand("SELECT Receipt FROM Check1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_2 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                flag = System.Convert.ToBoolean(reader["Receipt"]);
                            }
                            reader.Close();
                        }
                        catch
                        {
                            transaction.Commit();
                            connection.Close();
                            flag = true;
                        }
                        if (flag)
                        {
                            transaction.Commit();
                            connection.Close();
                            MessageBox.Show("این چک توسط کاربر دیگری وصول شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                            base.Close();
                            return;
                        }
                        if (this.rdb_forooshgah.Checked)
                        {
                            int num52 = 0;
                            int num53 = 0;
                            do
                            {
                                num52++;
                                try
                                {
                                    double num54 = 0.0;
                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num54 = System.Convert.ToDouble(reader2["TMoney"]);
                                    }
                                    reader2.Close();
                                    double num55 = num54 + System.Convert.ToDouble(str5);
                                    command2.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num55), "'  WHERE ID= ", 1, " " });
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    num53 = 1;
                                }
                                catch (Exception exception7)
                                {
                                    try
                                    {
                                        if (transaction2 != null)
                                        {
                                            transaction2.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection2.Close();
                                    if (num52 > 5)
                                    {
                                        num53 = 1;
                                        MessageBox.Show(exception7.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            while (num53 == 0);
                        }
                        else if (this.rdb_Pozforooshgah.Checked)
                        {
                            int num56 = 0;
                            int num57 = 0;
                            do
                            {
                                num56++;
                                try
                                {
                                    double num58 = 0.0;
                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_28 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num58 = System.Convert.ToDouble(reader2["TMoney"]);
                                    }
                                    reader2.Close();
                                    double num59 = num58 + System.Convert.ToDouble(str5);
                                    command2.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num59) + "'  where ID= " + this.string_28 + " ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    num57 = 1;
                                }
                                catch (Exception exception8)
                                {
                                    try
                                    {
                                        if (transaction2 != null)
                                        {
                                            transaction2.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection2.Close();
                                    if (num56 > 5)
                                    {
                                        num57 = 1;
                                        MessageBox.Show(exception8.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            while (num57 == 0);
                        }
                        else
                        {
                            string str23 = "";
                            reader = new SqlCommand("SELECT Repairman_ID FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_16 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                str23 = reader["Repairman_ID"].ToString();
                            }
                            reader.Close();
                            string str24 = this.class2_0.method_5("SELECT Cash1 FROM Repairman where ID = " + str23 + " ");
                            int num60 = 0;
                            int num61 = 0;
                            do
                            {
                                num60++;
                                try
                                {
                                    double num62 = 0.0;
                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + str24 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num62 = System.Convert.ToDouble(reader2["TMoney"]);
                                    }
                                    reader2.Close();
                                    double num63 = num62 + System.Convert.ToDouble(str5);
                                    command2.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num63) + "'  WHERE ID= " + str24 + " ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    num61 = 1;
                                }
                                catch (Exception exception9)
                                {
                                    try
                                    {
                                        if (transaction2 != null)
                                        {
                                            transaction2.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection2.Close();
                                    if (num60 > 5)
                                    {
                                        num61 = 1;
                                        MessageBox.Show(exception9.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            while (num61 == 0);
                        }
                        double num64 = 0.0;
                        int num65 = 0;
                        reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection2) { Transaction = transaction2 }.ExecuteReader();
                        while (reader2.Read())
                        {
                            num65 = System.Convert.ToInt32(reader2[0]);
                        }
                        reader2.Close();
                        if (this.rdb_Pozforooshgah.Checked)
                        {
                            if (num65 > 0)
                            {
                                string str25 = "";
                                double num66 = 0.0;
                                try
                                {
                                    reader2 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        str25 = reader2[0].ToString();
                                    }
                                    reader2.Close();
                                    reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str25 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num66 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                    }
                                    reader2.Close();
                                }
                                catch
                                {
                                    num66 = 0.0;
                                }
                                num64 = (System.Convert.ToDouble(str5) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num66);
                            }
                        }
                        else if (num65 > 0)
                        {
                            string str26 = "";
                            double num67 = 0.0;
                            try
                            {
                                reader2 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    str26 = reader2[0].ToString();
                                }
                                reader2.Close();
                                reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str26 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    num67 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                }
                                reader2.Close();
                            }
                            catch
                            {
                                num67 = 0.0;
                            }
                            num64 = (System.Convert.ToDouble(str5) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num67);
                        }
                        command2.CommandText = string.Concat(new object[] { 
                            "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (N'", num4, "', N'", this.txt_Name.Text, "', '", str5, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str6, "', '", this.txt_For.Text, "', '", this.rdb_Pozforooshgah.Checked, "', N'", this.cmb_hesab.Text,
                            "', '", 0, "', '", num64, "' )"
                        });
                        command2.Transaction = transaction2;
                        command2.ExecuteNonQuery();
                        transaction2.Commit();
                        connection2.Close();
                        command.CommandText = string.Concat(new object[] { "update Check1 set Receipt='", 1, "',Receipt_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "'  WHERE ID = ", this.string_2 });
                        command.Transaction = transaction;
                        command.ExecuteNonQuery();
                        Class1.string_11 = "1";
                        if (this.string_7 == "OK")
                        {
                            double num68 = 0.0;
                            SqlCommand command33 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection) {
                                Transaction = transaction
                            };
                            reader = command33.ExecuteReader();
                            while (reader.Read())
                            {
                                num68 = System.Convert.ToDouble(reader["Takhfif"]);
                            }
                            reader.Close();
                            double num69 = num68;
                            double num70 = 0.0;
                            reader = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num70 = System.Convert.ToDouble(reader["Mandeh"]);
                            }
                            reader.Close();
                            double num71 = System.Convert.ToDouble(num70) - System.Convert.ToDouble(str5);
                            command.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num71, "',Takhfif='", num69, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                        }
                        Class1.string_3 = "0";
                        try
                        {
                            System.Convert.ToDouble(str5);
                        }
                        catch
                        {
                        }
                        transaction.Commit();
                        connection.Close();
                        PersianCalendar calendar4 = new PersianCalendar();
                        string str27 = "";
                        string str28 = "";
                        int num72 = calendar4.GetMonth(DateTime.Now);
                        int num73 = calendar4.GetDayOfMonth(DateTime.Now);
                        if (num72 < 10)
                        {
                            str27 = "0";
                        }
                        if (num73 < 10)
                        {
                            str28 = "0";
                        }
                        string str29 = string.Concat(new object[] { calendar4.GetYear(DateTime.Now), "/", str27, calendar4.GetMonth(DateTime.Now), "/", str28, calendar4.GetDayOfMonth(DateTime.Now) });
                        string str30 = DateTime.Now.ToString("T");
                        string str31 = "ثبت دریافت وجه - " + this.txt_For.Text;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str29 + "', N'" + str30 + "', N'" + str31 + "' )");
                        base.Close();
                    }
                    else
                    {
                        if (this.rdb_forooshgah.Checked)
                        {
                            int num74 = 0;
                            int num75 = 0;
                            do
                            {
                                num74++;
                                try
                                {
                                    double num76 = 0.0;
                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num76 = System.Convert.ToDouble(reader2["TMoney"]);
                                    }
                                    reader2.Close();
                                    double num77 = num76 + System.Convert.ToDouble(str5);
                                    command2.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num77), "'  WHERE ID= ", 1, " " });
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    num75 = 1;
                                }
                                catch (Exception exception10)
                                {
                                    try
                                    {
                                        if (transaction2 != null)
                                        {
                                            transaction2.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection2.Close();
                                    if (num74 > 5)
                                    {
                                        num75 = 1;
                                        MessageBox.Show(exception10.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            while (num75 == 0);
                        }
                        else if (this.rdb_Pozforooshgah.Checked)
                        {
                            int num78 = 0;
                            int num79 = 0;
                            do
                            {
                                num78++;
                                try
                                {
                                    double num80 = 0.0;
                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_28 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num80 = System.Convert.ToDouble(reader2["TMoney"]);
                                    }
                                    reader2.Close();
                                    double num81 = num80 + System.Convert.ToDouble(str5);
                                    command2.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num81) + "'  where ID= " + this.string_28 + " ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    num79 = 1;
                                }
                                catch (Exception exception11)
                                {
                                    try
                                    {
                                        if (transaction2 != null)
                                        {
                                            transaction2.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection2.Close();
                                    if (num78 > 5)
                                    {
                                        num79 = 1;
                                        MessageBox.Show(exception11.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            while (num79 == 0);
                        }
                        else
                        {
                            int num82 = 0;
                            int num83 = 0;
                            do
                            {
                                num82++;
                                try
                                {
                                    double num84 = 0.0;
                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_6 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num84 = System.Convert.ToDouble(reader2["TMoney"]);
                                    }
                                    reader2.Close();
                                    double num85 = num84 + System.Convert.ToDouble(str5);
                                    command2.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num85) + "'  WHERE ID= " + this.string_6 + " ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    num83 = 1;
                                }
                                catch (Exception exception12)
                                {
                                    try
                                    {
                                        if (transaction2 != null)
                                        {
                                            transaction2.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection2.Close();
                                    if (num82 > 5)
                                    {
                                        num83 = 1;
                                        MessageBox.Show(exception12.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            while (num83 == 0);
                        }
                        double num86 = 0.0;
                        int num87 = 0;
                        reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection2) { Transaction = transaction2 }.ExecuteReader();
                        while (reader2.Read())
                        {
                            num87 = System.Convert.ToInt32(reader2[0]);
                        }
                        reader2.Close();
                        if (this.rdb_Pozforooshgah.Checked)
                        {
                            if (num87 > 0)
                            {
                                string str32 = "";
                                double num88 = 0.0;
                                try
                                {
                                    reader2 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        str32 = reader2[0].ToString();
                                    }
                                    reader2.Close();
                                    reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str32 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num88 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                    }
                                    reader2.Close();
                                }
                                catch
                                {
                                    num88 = 0.0;
                                }
                                num86 = (System.Convert.ToDouble(str5) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num88);
                            }
                        }
                        else if (num87 > 0)
                        {
                            string str33 = "";
                            double num89 = 0.0;
                            try
                            {
                                reader2 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    str33 = reader2[0].ToString();
                                }
                                reader2.Close();
                                reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str33 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    num89 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                }
                                reader2.Close();
                            }
                            catch
                            {
                                num89 = 0.0;
                            }
                            num86 = (System.Convert.ToDouble(str5) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num89);
                        }
                        command2.CommandText = string.Concat(new object[] { 
                            "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (N'", num4, "', N'", this.txt_Name.Text, "', '", str5, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str6, "', '", this.txt_For.Text, "', '", this.rdb_Pozforooshgah.Checked, "', N'", this.cmb_hesab.Text,
                            "', '", 0, "', '", num86, "' )"
                        });
                        command2.Transaction = transaction2;
                        command2.ExecuteNonQuery();
                        transaction2.Commit();
                        connection2.Close();
                        Class1.string_11 = "1";
                        if (this.string_7 == "OK")
                        {
                            double num90 = 0.0;
                            SqlCommand command42 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection) {
                                Transaction = transaction
                            };
                            reader = command42.ExecuteReader();
                            while (reader.Read())
                            {
                                num90 = System.Convert.ToDouble(reader["Takhfif"]);
                            }
                            reader.Close();
                            double num91 = num90;
                            double num92 = 0.0;
                            reader = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num92 = System.Convert.ToDouble(reader["Mandeh"]);
                            }
                            reader.Close();
                            double num93 = System.Convert.ToDouble(num92) - System.Convert.ToDouble(str5);
                            command.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num93, "',Takhfif='", num91, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                        }
                        transaction.Commit();
                        connection.Close();
                        Class1.string_3 = "0";
                        try
                        {
                            System.Convert.ToDouble(str5);
                        }
                        catch
                        {
                        }
                        PersianCalendar calendar5 = new PersianCalendar();
                        string str34 = "";
                        string str35 = "";
                        int num94 = calendar5.GetMonth(DateTime.Now);
                        int num95 = calendar5.GetDayOfMonth(DateTime.Now);
                        if (num94 < 10)
                        {
                            str34 = "0";
                        }
                        if (num95 < 10)
                        {
                            str35 = "0";
                        }
                        string str36 = string.Concat(new object[] { calendar5.GetYear(DateTime.Now), "/", str34, calendar5.GetMonth(DateTime.Now), "/", str35, calendar5.GetDayOfMonth(DateTime.Now) });
                        string str37 = DateTime.Now.ToString("T");
                        string str38 = "ثبت دریافت وجه - " + this.txt_For.Text;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str36 + "', N'" + str37 + "', N'" + str38 + "' )");
                        base.Close();
                    }
                }
                else
                {
                    double num5 = 0.0;
                    try
                    {
                        num5 = System.Convert.ToDouble(str5);
                    }
                    catch
                    {
                        num5 = 0.0;
                    }
                    if (this.string_16 != "0")
                    {
                        new Class13.Class14();
                        if (this.rdb_forooshgah.Checked)
                        {
                            int num6 = 0;
                            int num7 = 0;
                            do
                            {
                                num6++;
                                try
                                {
                                    double num8 = 0.0;
                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num8 = System.Convert.ToDouble(reader2["TMoney"]);
                                    }
                                    reader2.Close();
                                    double num9 = num8 + System.Convert.ToDouble(str5);
                                    command2.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num9) + "'  WHERE ID= 1 ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    transaction2.Commit();
                                    num7 = 1;
                                    connection2.Close();
                                }
                                catch (Exception exception)
                                {
                                    try
                                    {
                                        if (transaction2 != null)
                                        {
                                            transaction2.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection2.Close();
                                    if (num6 > 5)
                                    {
                                        num7 = 1;
                                        MessageBox.Show(exception.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            while (num7 == 0);
                        }
                        else if (this.rdb_Pozforooshgah.Checked)
                        {
                            int num10 = 0;
                            int num11 = 0;
                            do
                            {
                                num10++;
                                try
                                {
                                    double num12 = 0.0;
                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_28 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num12 = System.Convert.ToDouble(reader2["TMoney"]);
                                    }
                                    reader2.Close();
                                    double num13 = num12 + System.Convert.ToDouble(str5);
                                    command2.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num13) + "'  where ID= " + this.string_28 + " ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    transaction2.Commit();
                                    num11 = 1;
                                    connection2.Close();
                                }
                                catch (Exception exception2)
                                {
                                    try
                                    {
                                        if (transaction2 != null)
                                        {
                                            transaction2.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection2.Close();
                                    if (num10 > 5)
                                    {
                                        num11 = 1;
                                        MessageBox.Show(exception2.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            while (num11 == 0);
                        }
                        else
                        {
                            string str7 = "";
                            reader = new SqlCommand("SELECT Repairman_ID FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_16 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                str7 = reader["Repairman_ID"].ToString();
                            }
                            reader.Close();
                            string str8 = this.class2_0.method_5("SELECT Cash1 FROM Repairman where ID = " + str7 + " ");
                            int num14 = 0;
                            int num15 = 0;
                            do
                            {
                                num14++;
                                try
                                {
                                    double num16 = 0.0;
                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + str8 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num16 = System.Convert.ToDouble(reader2["TMoney"]);
                                    }
                                    reader2.Close();
                                    double num17 = num16 + System.Convert.ToDouble(str5);
                                    command2.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num17) + "'  WHERE ID= " + str8 + " ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    transaction2.Commit();
                                    num15 = 1;
                                    connection2.Close();
                                }
                                catch (Exception exception3)
                                {
                                    try
                                    {
                                        if (transaction2 != null)
                                        {
                                            transaction2.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection2.Close();
                                    if (num14 > 5)
                                    {
                                        num15 = 1;
                                        MessageBox.Show(exception3.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            while (num15 == 0);
                        }
                        if (num5 < 0.0)
                        {
                            this.txt_For.Text = "*برگشت مانده پیش پرداخت به مشتری*" + this.txt_For.Text;
                        }
                        double num18 = 0.0;
                        int num19 = 0;
                        reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection2) { Transaction = transaction2 }.ExecuteReader();
                        while (reader2.Read())
                        {
                            num19 = System.Convert.ToInt32(reader2[0]);
                        }
                        reader2.Close();
                        if (this.rdb_Pozforooshgah.Checked)
                        {
                            if (num19 > 0)
                            {
                                string str9 = "";
                                double num20 = 0.0;
                                try
                                {
                                    reader2 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        str9 = reader2[0].ToString();
                                    }
                                    reader2.Close();
                                    reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str9 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num20 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                    }
                                    reader2.Close();
                                }
                                catch
                                {
                                    num20 = 0.0;
                                }
                                num18 = (System.Convert.ToDouble(str5) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num20);
                            }
                        }
                        else if (num19 > 0)
                        {
                            string str10 = "";
                            double num21 = 0.0;
                            try
                            {
                                reader2 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    str10 = reader2[0].ToString();
                                }
                                reader2.Close();
                                reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str10 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    num21 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                }
                                reader2.Close();
                            }
                            catch
                            {
                                num21 = 0.0;
                            }
                            num18 = (System.Convert.ToDouble(str5) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num21);
                        }
                        command2.CommandText = string.Concat(new object[] { 
                            "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (N'", num4, "', N'", this.txt_Name.Text, "', '", str5, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str6, "', '", this.txt_For.Text, "', '", this.rdb_Pozforooshgah.Checked, "', N'", this.cmb_hesab.Text,
                            "', '", 0, "', '", num18, "' )"
                        });
                        command2.Transaction = transaction2;
                        command2.ExecuteNonQuery();
                        transaction2.Commit();
                        connection2.Close();
                        Class1.string_11 = "1";
                        if (this.string_7 == "OK")
                        {
                            double num22 = 0.0;
                            SqlCommand command12 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection) {
                                Transaction = transaction
                            };
                            reader = command12.ExecuteReader();
                            while (reader.Read())
                            {
                                num22 = System.Convert.ToDouble(reader["Takhfif"]);
                            }
                            reader.Close();
                            double num23 = num22;
                            double num24 = 0.0;
                            reader = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num24 = System.Convert.ToDouble(reader["Mandeh"]);
                            }
                            reader.Close();
                            double num25 = System.Convert.ToDouble(num24) - System.Convert.ToDouble(str5);
                            command.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num25, "',Takhfif='", num23, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            transaction.Commit();
                            connection.Close();
                        }
                        Class1.string_3 = "0";
                        try
                        {
                            System.Convert.ToDouble(str5);
                        }
                        catch
                        {
                        }
                        PersianCalendar calendar2 = new PersianCalendar();
                        string str11 = "";
                        string str12 = "";
                        int num26 = calendar2.GetMonth(DateTime.Now);
                        int num27 = calendar2.GetDayOfMonth(DateTime.Now);
                        if (num26 < 10)
                        {
                            str11 = "0";
                        }
                        if (num27 < 10)
                        {
                            str12 = "0";
                        }
                        string str13 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str11, calendar2.GetMonth(DateTime.Now), "/", str12, calendar2.GetDayOfMonth(DateTime.Now) });
                        string str14 = DateTime.Now.ToString("T");
                        string str15 = "ثبت دریافت وجه - " + this.txt_For.Text;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str13 + "', N'" + str14 + "', N'" + str15 + "' )");
                        base.Close();
                    }
                    else
                    {
                        new Class13.Class14();
                        if (this.rdb_forooshgah.Checked)
                        {
                            int num28 = 0;
                            int num29 = 0;
                            do
                            {
                                num28++;
                                try
                                {
                                    double num30 = 0.0;
                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num30 = System.Convert.ToDouble(reader2["TMoney"]);
                                    }
                                    reader2.Close();
                                    double num31 = num30 + System.Convert.ToDouble(str5);
                                    command2.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num31), "'  WHERE ID= ", 1, " " });
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    num29 = 1;
                                }
                                catch (Exception exception4)
                                {
                                    try
                                    {
                                        if (transaction2 != null)
                                        {
                                            transaction2.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection2.Close();
                                    if (num28 > 5)
                                    {
                                        num29 = 1;
                                        MessageBox.Show(exception4.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            while (num29 == 0);
                        }
                        else if (this.rdb_Pozforooshgah.Checked)
                        {
                            int num32 = 0;
                            int num33 = 0;
                            do
                            {
                                num32++;
                                try
                                {
                                    double num34 = 0.0;
                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_28 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num34 = System.Convert.ToDouble(reader2["TMoney"]);
                                    }
                                    reader2.Close();
                                    double num35 = num34 + System.Convert.ToDouble(str5);
                                    command2.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num35) + "'  where ID= " + this.string_28 + " ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    num33 = 1;
                                }
                                catch (Exception exception5)
                                {
                                    try
                                    {
                                        if (transaction2 != null)
                                        {
                                            transaction2.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection2.Close();
                                    if (num32 > 5)
                                    {
                                        num33 = 1;
                                        MessageBox.Show(exception5.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            while (num33 == 0);
                        }
                        else
                        {
                            int num36 = 0;
                            int num37 = 0;
                            do
                            {
                                num36++;
                                try
                                {
                                    double num38 = 0.0;
                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_6 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num38 = System.Convert.ToDouble(reader2["TMoney"]);
                                    }
                                    reader2.Close();
                                    double num39 = (num38 + System.Convert.ToDouble(str5)) + this.double_1;
                                    command2.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num39) + "'  WHERE ID= " + this.string_6 + " ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    double num40 = 0.0;
                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num40 = System.Convert.ToDouble(reader2["TMoney"]);
                                    }
                                    reader2.Close();
                                    double num41 = System.Convert.ToDouble(num40) - this.double_1;
                                    command2.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num41), "'  WHERE ID= ", 1, " " });
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    num37 = 1;
                                }
                                catch (Exception exception6)
                                {
                                    try
                                    {
                                        if (transaction2 != null)
                                        {
                                            transaction2.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection2.Close();
                                    if (num36 > 5)
                                    {
                                        num37 = 1;
                                        MessageBox.Show(exception6.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    }
                                }
                            }
                            while (num37 == 0);
                        }
                        if (num5 < 0.0)
                        {
                            this.txt_For.Text = "*برگشت مانده پیش پرداخت به مشتری*" + this.txt_For.Text;
                        }
                        double num42 = 0.0;
                        int num43 = 0;
                        reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection2) { Transaction = transaction2 }.ExecuteReader();
                        while (reader2.Read())
                        {
                            num43 = System.Convert.ToInt32(reader2[0]);
                        }
                        reader2.Close();
                        if (this.rdb_Pozforooshgah.Checked)
                        {
                            if (num43 > 0)
                            {
                                string str16 = "";
                                double num44 = 0.0;
                                try
                                {
                                    reader2 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        str16 = reader2[0].ToString();
                                    }
                                    reader2.Close();
                                    reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str16 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num44 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                    }
                                    reader2.Close();
                                }
                                catch
                                {
                                    num44 = 0.0;
                                }
                                num42 = (System.Convert.ToDouble(str5) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num44);
                            }
                        }
                        else if (num43 > 0)
                        {
                            string str17 = "";
                            double num45 = 0.0;
                            try
                            {
                                reader2 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    str17 = reader2[0].ToString();
                                }
                                reader2.Close();
                                reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str17 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    num45 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                }
                                reader2.Close();
                            }
                            catch
                            {
                                num45 = 0.0;
                            }
                            num42 = (System.Convert.ToDouble(str5) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num45);
                        }
                        command2.CommandText = string.Concat(new object[] { 
                            "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (N'", num4, "', N'", this.txt_Name.Text, "', '", str5, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str6, "', '", this.txt_For.Text, "', '", this.rdb_Pozforooshgah.Checked, "', N'", this.cmb_hesab.Text,
                            "', '", 0, "', '", num42, "' )"
                        });
                        command2.Transaction = transaction2;
                        command2.ExecuteNonQuery();
                        transaction2.Commit();
                        connection2.Close();
                        Class1.string_11 = "1";
                        if (this.string_7 == "OK")
                        {
                            double num46 = 0.0;
                            SqlCommand command22 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection) {
                                Transaction = transaction
                            };
                            reader = command22.ExecuteReader();
                            while (reader.Read())
                            {
                                num46 = System.Convert.ToDouble(reader["Takhfif"]);
                            }
                            reader.Close();
                            double num47 = num46;
                            double num48 = 0.0;
                            reader = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num48 = System.Convert.ToDouble(reader["Mandeh"]);
                            }
                            reader.Close();
                            double num49 = System.Convert.ToDouble(num48) - System.Convert.ToDouble(str5);
                            command.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num49, "',Takhfif='", num47, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            transaction.Commit();
                            connection.Close();
                        }
                        Class1.string_3 = "0";
                        try
                        {
                            System.Convert.ToDouble(str5);
                        }
                        catch
                        {
                        }
                        PersianCalendar calendar3 = new PersianCalendar();
                        string str18 = "";
                        string str19 = "";
                        int num50 = calendar3.GetMonth(DateTime.Now);
                        int num51 = calendar3.GetDayOfMonth(DateTime.Now);
                        if (num50 < 10)
                        {
                            str18 = "0";
                        }
                        if (num51 < 10)
                        {
                            str19 = "0";
                        }
                        string str20 = string.Concat(new object[] { calendar3.GetYear(DateTime.Now), "/", str18, calendar3.GetMonth(DateTime.Now), "/", str19, calendar3.GetDayOfMonth(DateTime.Now) });
                        string str21 = DateTime.Now.ToString("T");
                        string str22 = "ثبت دریافت وجه - " + this.txt_For.Text;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str20 + "', N'" + str21 + "', N'" + str22 + "' )");
                        base.Close();
                    }
                }
            }
            if ((str5 == "0") & this.chkbox_Bestankar.Checked)
            {
                new Class13.Class14();
                if (this.rdb_forooshgah.Checked)
                {
                    int num96 = 0;
                    int num97 = 0;
                    do
                    {
                        num96++;
                        try
                        {
                            double num98 = 0.0;
                            reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                            while (reader2.Read())
                            {
                                num98 = System.Convert.ToDouble(reader2["TMoney"]);
                            }
                            reader2.Close();
                            double num99 = num98 + System.Convert.ToDouble(str5);
                            command2.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num99), "'  WHERE ID= ", 1, " " });
                            command2.Transaction = transaction2;
                            command2.ExecuteNonQuery();
                            transaction2.Commit();
                            num97 = 1;
                            connection2.Close();
                        }
                        catch (Exception exception13)
                        {
                            try
                            {
                                if (transaction2 != null)
                                {
                                    transaction2.Rollback();
                                }
                            }
                            catch
                            {
                            }
                            connection2.Close();
                            if (num96 > 5)
                            {
                                num97 = 1;
                                MessageBox.Show(exception13.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    while (num97 == 0);
                }
                else if (this.rdb_Pozforooshgah.Checked)
                {
                    int num100 = 0;
                    int num101 = 0;
                    do
                    {
                        num100++;
                        try
                        {
                            double num102 = 0.0;
                            reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_28 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                            while (reader2.Read())
                            {
                                num102 = System.Convert.ToDouble(reader2["TMoney"]);
                            }
                            reader2.Close();
                            double num103 = num102 + System.Convert.ToDouble(str5);
                            command2.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num103) + "'  where ID= " + this.string_28 + " ";
                            command2.Transaction = transaction2;
                            command2.ExecuteNonQuery();
                            transaction2.Commit();
                            num101 = 1;
                            connection2.Close();
                        }
                        catch (Exception exception14)
                        {
                            try
                            {
                                if (transaction2 != null)
                                {
                                    transaction2.Rollback();
                                }
                            }
                            catch
                            {
                            }
                            connection2.Close();
                            if (num100 > 5)
                            {
                                num101 = 1;
                                MessageBox.Show(exception14.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    while (num101 == 0);
                }
                else
                {
                    int num104 = 0;
                    int num105 = 0;
                    do
                    {
                        num104++;
                        try
                        {
                            double num106 = 0.0;
                            reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_6 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                            while (reader2.Read())
                            {
                                num106 = System.Convert.ToDouble(reader2["TMoney"]);
                            }
                            reader2.Close();
                            double num107 = (num106 + System.Convert.ToDouble(str5)) + this.double_1;
                            command2.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num107) + "'  WHERE ID= " + this.string_6 + " ";
                            command2.Transaction = transaction2;
                            command2.ExecuteNonQuery();
                            reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                            while (reader2.Read())
                            {
                                num106 = System.Convert.ToDouble(reader2["TMoney"]);
                            }
                            reader2.Close();
                            double num108 = (num106 + System.Convert.ToDouble(str5)) - this.double_1;
                            command2.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num108), "'  WHERE ID= ", 1, " " });
                            command2.Transaction = transaction2;
                            command2.ExecuteNonQuery();
                            transaction2.Commit();
                            num105 = 1;
                            connection2.Close();
                        }
                        catch (Exception exception15)
                        {
                            try
                            {
                                if (transaction2 != null)
                                {
                                    transaction2.Rollback();
                                }
                            }
                            catch
                            {
                            }
                            connection2.Close();
                            if (num104 > 5)
                            {
                                num105 = 1;
                                MessageBox.Show(exception15.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    while (num105 == 0);
                }
                if (this.string_7 == "OK")
                {
                    double num109 = 0.0;
                    SqlCommand command47 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection) {
                        Transaction = transaction
                    };
                    reader = command47.ExecuteReader();
                    while (reader.Read())
                    {
                        num109 = System.Convert.ToDouble(reader["Takhfif"]);
                    }
                    reader.Close();
                    double num110 = num109;
                    double num111 = 0.0;
                    reader = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection) { Transaction = transaction }.ExecuteReader();
                    while (reader.Read())
                    {
                        num111 = System.Convert.ToDouble(reader["Mandeh"]);
                    }
                    reader.Close();
                    double num112 = System.Convert.ToDouble(num111) - System.Convert.ToDouble(str5);
                    command.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num112, "',Takhfif='", num110, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                    command.Transaction = transaction;
                    command.ExecuteNonQuery();
                    transaction.Commit();
                    connection.Close();
                }
                Class1.string_3 = "0";
                base.Close();
            }
            else if ((str5 == "0") & !this.chkbox_Bestankar.Checked)
            {
                new Class13.Class14();
                try
                {
                    if (this.string_7 == "OK")
                    {
                        double num113 = 0.0;
                        SqlCommand command48 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection) {
                            Transaction = transaction
                        };
                        reader = command48.ExecuteReader();
                        while (reader.Read())
                        {
                            num113 = System.Convert.ToDouble(reader["Takhfif"]);
                        }
                        reader.Close();
                        double num114 = num113;
                        double num115 = 0.0;
                        reader = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num115 = System.Convert.ToDouble(reader["Mandeh"]);
                        }
                        reader.Close();
                        double num116 = System.Convert.ToDouble(num115) - System.Convert.ToDouble(str5);
                        command.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num116, "',Takhfif='", num114, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                        command.Transaction = transaction;
                        command.ExecuteNonQuery();
                        transaction.Commit();
                        connection.Close();
                    }
                }
                catch
                {
                    transaction.Commit();
                    connection.Close();
                }
                Class1.string_3 = "0";
                base.Close();
            }
            base.Close();
            base.Close();
        }

        [DllImport("user32.dll")]
        private static extern bool HideCaret(IntPtr intptr_0);
        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SbtDCashVD));
            this.label1 = new Label();
            this.label2 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.txt_CtmID = new System.Windows.Forms.TextBox();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.txt_For = new System.Windows.Forms.TextBox();
            this.groupBox1 = new GroupBox();
            this.txt_Date = new DateTimeSelector();
            this.chkbox_takhfif = new CheckBox();
            this.txt_Takhfif = new System.Windows.Forms.TextBox();
            this.btn_Check = new RadButton();
            this.txt_Checkamount = new System.Windows.Forms.TextBox();
            this.chk_Check = new CheckBox();
            this.txt_Bedehkar = new System.Windows.Forms.TextBox();
            this.chkbox_Bedehkar = new CheckBox();
            this.txt_Cost = new System.Windows.Forms.TextBox();
            this.label3 = new Label();
            this.chkbox_Bestankar = new CheckBox();
            this.groupBox3 = new GroupBox();
            this.checkBox1 = new CheckBox();
            this.lblbestankar = new Label();
            this.txt_MCash = new System.Windows.Forms.TextBox();
            this.label6 = new Label();
            this.btn_Sabt = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.lbl_rprman = new Label();
            this.rdb_tamirkar = new RadioButton();
            this.rdb_forooshgah = new RadioButton();
            this.groupBox2 = new GroupBox();
            this.cmb_hesab = new ComboBox();
            this.rdb_Pozforooshgah = new RadioButton();
            this.checkBox4 = new CheckBox();
            this.radButton1 = new RadButton();
            this.stiReport_0 = new StiReport();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox1_1 = new StiReportDataSource("textBox1", this.textBox1);
            this.stiReport_1 = new StiReport();
            this.stiReport_2 = new StiReport();
            this.textBox1_2 = new StiReportDataSource("textBox1", this.textBox1);
            this.stiReport_3 = new StiReport();
            this.textBox1_3 = new StiReportDataSource("textBox1", this.textBox1);
            this.stiReport_4 = new StiReport();
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.n_hesabdataDataSet_0 = new TakHesab.n_hesabdataDataSet();
            this.n_hesabdataDataSet = new StiReportDataSource("n_hesabdataDataSet", this.n_hesabdataDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.stiReport_5 = new StiReport();
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.chk_chapfaktor = new CheckBox();
            this.rdb_A6 = new RadioButton();
            this.rdb_A5 = new RadioButton();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            this.rdb_A4Rasmi = new RadioButton();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.khadamatTableAdapter_0 = new khadamatTableAdapter();
            this.groupBox1.SuspendLayout();
            this.btn_Check.BeginInit();
            this.groupBox3.SuspendLayout();
            this.btn_Sabt.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.groupBox2.SuspendLayout();
            this.radButton1.BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.n_hesabdataDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            base.SuspendLayout();
            this.label1.Location = new Point(0x1ec, 20);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x3f, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "کد مشتری:";
            this.label2.Location = new Point(300, 20);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x42, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "نام مشتری:";
            this.label4.Location = new Point(0x85, 20);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x27, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "تاریخ:";
            this.label5.Location = new Point(300, 0x3b);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x23, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "بابت:";
            this.txt_CtmID.Location = new Point(0x174, 0x12);
            this.txt_CtmID.Name = "txt_CtmID";
            this.txt_CtmID.ReadOnly = true;
            this.txt_CtmID.Size = new Size(0x73, 0x1c);
            this.txt_CtmID.TabIndex = 6;
            this.txt_CtmID.TabStop = false;
            this.txt_CtmID.TextAlign = HorizontalAlignment.Center;
            this.txt_Name.Location = new Point(0xb2, 0x12);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.ReadOnly = true;
            this.txt_Name.Size = new Size(0x77, 0x1c);
            this.txt_Name.TabIndex = 7;
            this.txt_Name.TabStop = false;
            this.txt_Name.TextAlign = HorizontalAlignment.Center;
            this.txt_For.Location = new Point(6, 0x35);
            this.txt_For.Multiline = true;
            this.txt_For.Name = "txt_For";
            this.txt_For.ReadOnly = true;
            this.txt_For.Size = new Size(0x123, 70);
            this.txt_For.TabIndex = 9;
            this.txt_For.TabStop = false;
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.chkbox_takhfif);
            this.groupBox1.Controls.Add(this.txt_Takhfif);
            this.groupBox1.Controls.Add(this.btn_Check);
            this.groupBox1.Controls.Add(this.txt_Checkamount);
            this.groupBox1.Controls.Add(this.chk_Check);
            this.groupBox1.Controls.Add(this.txt_Bedehkar);
            this.groupBox1.Controls.Add(this.chkbox_Bedehkar);
            this.groupBox1.Controls.Add(this.txt_Cost);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.chkbox_Bestankar);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_For);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_Name);
            this.groupBox1.Controls.Add(this.txt_CtmID);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(5, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(620, 0xfc);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(7, 0x11);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x7c, 0x1d);
            this.txt_Date.TabIndex = 0x31;
            this.txt_Date.UsePersianFormat = true;
            this.chkbox_takhfif.AutoSize = true;
            this.chkbox_takhfif.Location = new Point(500, 0x61);
            this.chkbox_takhfif.Name = "chkbox_takhfif";
            this.chkbox_takhfif.Size = new Size(0x55, 0x19);
            this.chkbox_takhfif.TabIndex = 0x12;
            this.chkbox_takhfif.Text = "ثبت تخفیف";
            this.chkbox_takhfif.UseVisualStyleBackColor = true;
            this.chkbox_takhfif.CheckedChanged += new EventHandler(this.chkbox_takhfif_CheckedChanged);
            this.txt_Takhfif.Enabled = false;
            this.txt_Takhfif.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Takhfif.Location = new Point(0x174, 0x5d);
            this.txt_Takhfif.Name = "txt_Takhfif";
            this.txt_Takhfif.RightToLeft = RightToLeft.No;
            this.txt_Takhfif.Size = new Size(0x73, 30);
            this.txt_Takhfif.TabIndex = 0x11;
            this.txt_Takhfif.Tag = "";
            this.txt_Takhfif.Text = "0";
            this.txt_Takhfif.TextAlign = HorizontalAlignment.Center;
            this.txt_Takhfif.TextChanged += new EventHandler(this.txt_Takhfif_TextChanged);
            this.txt_Takhfif.Enter += new EventHandler(this.txt_Takhfif_Enter);
            this.txt_Takhfif.KeyDown += new KeyEventHandler(this.eJfEtTiuhj);
            this.txt_Takhfif.KeyPress += new KeyPressEventHandler(this.txt_Takhfif_KeyPress);
            this.txt_Takhfif.KeyUp += new KeyEventHandler(this.txt_Takhfif_KeyUp);
            this.btn_Check.Cursor = Cursors.Hand;
            this.btn_Check.Enabled = false;
            this.btn_Check.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Check.Location = new Point(0x174, 0xc6);
            this.btn_Check.Name = "btn_Check";
            this.btn_Check.Size = new Size(0x73, 0x1d);
            this.btn_Check.TabIndex = 0x10;
            this.btn_Check.Text = "ثبت چک";
            this.btn_Check.Click += new EventHandler(this.btn_Check_Click);
            this.txt_Checkamount.Enabled = false;
            this.txt_Checkamount.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Checkamount.Location = new Point(0x174, 0xa3);
            this.txt_Checkamount.Name = "txt_Checkamount";
            this.txt_Checkamount.RightToLeft = RightToLeft.No;
            this.txt_Checkamount.Size = new Size(0x73, 30);
            this.txt_Checkamount.TabIndex = 15;
            this.txt_Checkamount.Tag = "";
            this.txt_Checkamount.Text = "0";
            this.txt_Checkamount.TextAlign = HorizontalAlignment.Center;
            this.txt_Checkamount.TextChanged += new EventHandler(this.txt_Checkamount_TextChanged);
            this.txt_Checkamount.Enter += new EventHandler(this.txt_Checkamount_Enter);
            this.txt_Checkamount.KeyPress += new KeyPressEventHandler(this.txt_Checkamount_KeyPress);
            this.txt_Checkamount.KeyUp += new KeyEventHandler(this.txt_Checkamount_KeyUp);
            this.txt_Checkamount.MouseEnter += new EventHandler(this.txt_Checkamount_MouseEnter);
            this.chk_Check.AutoSize = true;
            this.chk_Check.Location = new Point(0x201, 0xa6);
            this.chk_Check.Name = "chk_Check";
            this.chk_Check.Size = new Size(0x48, 0x19);
            this.chk_Check.TabIndex = 14;
            this.chk_Check.Text = "ثبت چک";
            this.chk_Check.UseVisualStyleBackColor = true;
            this.chk_Check.CheckedChanged += new EventHandler(this.chk_Check_CheckedChanged);
            this.txt_Bedehkar.Enabled = false;
            this.txt_Bedehkar.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Bedehkar.Location = new Point(0x174, 0x80);
            this.txt_Bedehkar.Name = "txt_Bedehkar";
            this.txt_Bedehkar.RightToLeft = RightToLeft.No;
            this.txt_Bedehkar.Size = new Size(0x73, 30);
            this.txt_Bedehkar.TabIndex = 3;
            this.txt_Bedehkar.Tag = "";
            this.txt_Bedehkar.Text = "0";
            this.txt_Bedehkar.TextAlign = HorizontalAlignment.Center;
            this.txt_Bedehkar.TextChanged += new EventHandler(this.txt_Bedehkar_TextChanged);
            this.txt_Bedehkar.Enter += new EventHandler(this.txt_Bedehkar_Enter);
            this.txt_Bedehkar.KeyPress += new KeyPressEventHandler(this.txt_Cost_KeyPress);
            this.txt_Bedehkar.KeyUp += new KeyEventHandler(this.txt_Bedehkar_KeyUp);
            this.txt_Bedehkar.MouseEnter += new EventHandler(this.txt_Bedehkar_MouseEnter);
            this.chkbox_Bedehkar.AutoSize = true;
            this.chkbox_Bedehkar.Location = new Point(0x1eb, 0x83);
            this.chkbox_Bedehkar.Name = "chkbox_Bedehkar";
            this.chkbox_Bedehkar.Size = new Size(0x5e, 0x19);
            this.chkbox_Bedehkar.TabIndex = 2;
            this.chkbox_Bedehkar.Text = "ثبت بدهکاری";
            this.chkbox_Bedehkar.UseVisualStyleBackColor = true;
            this.chkbox_Bedehkar.CheckedChanged += new EventHandler(this.chkbox_Bedehkar_CheckedChanged);
            this.chkbox_Bedehkar.Enter += new EventHandler(this.chkbox_Bedehkar_Enter);
            this.txt_Cost.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Cost.Location = new Point(0x174, 0x37);
            this.txt_Cost.Name = "txt_Cost";
            this.txt_Cost.ReadOnly = true;
            this.txt_Cost.RightToLeft = RightToLeft.No;
            this.txt_Cost.Size = new Size(0x73, 30);
            this.txt_Cost.TabIndex = 1;
            this.txt_Cost.TextAlign = HorizontalAlignment.Right;
            this.txt_Cost.TextChanged += new EventHandler(this.txt_Cost_TextChanged);
            this.txt_Cost.KeyPress += new KeyPressEventHandler(this.txt_Cost_KeyPress);
            this.label3.Location = new Point(0x1ec, 0x39);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x79, 0x15);
            this.label3.TabIndex = 12;
            this.label3.Text = "مبلغ دریافتی از مشتری:";
            this.chkbox_Bestankar.AutoSize = true;
            this.chkbox_Bestankar.Location = new Point(0x31, 0x11c);
            this.chkbox_Bestankar.Name = "chkbox_Bestankar";
            this.chkbox_Bestankar.Size = new Size(0xc5, 0x19);
            this.chkbox_Bestankar.TabIndex = 4;
            this.chkbox_Bestankar.TabStop = false;
            this.chkbox_Bestankar.Text = "وصول بدهکاری/ بستانکاری مشتری";
            this.chkbox_Bestankar.UseVisualStyleBackColor = true;
            this.chkbox_Bestankar.Visible = false;
            this.chkbox_Bestankar.CheckedChanged += new EventHandler(this.chkbox_Bestankar_CheckedChanged);
            this.groupBox3.Controls.Add(this.checkBox1);
            this.groupBox3.Controls.Add(this.lblbestankar);
            this.groupBox3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox3.Location = new Point(6, 0x76);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x123, 0x81);
            this.groupBox3.TabIndex = 0x1c;
            this.groupBox3.TabStop = false;
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new Point(0x31, 0x11c);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new Size(0xc5, 0x19);
            this.checkBox1.TabIndex = 4;
            this.checkBox1.TabStop = false;
            this.checkBox1.Text = "وصول بدهکاری/ بستانکاری مشتری";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.Visible = false;
            this.lblbestankar.Font = new Font("B Mitra", 9.7f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lblbestankar.ForeColor = Color.MediumBlue;
            this.lblbestankar.Location = new Point(6, 15);
            this.lblbestankar.Name = "lblbestankar";
            this.lblbestankar.Size = new Size(0x117, 0x6c);
            this.lblbestankar.TabIndex = 10;
            this.lblbestankar.TextAlign = ContentAlignment.TopCenter;
            this.lblbestankar.Visible = false;
            this.txt_MCash.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_MCash.Location = new Point(12, 0x10);
            this.txt_MCash.Name = "txt_MCash";
            this.txt_MCash.ReadOnly = true;
            this.txt_MCash.RightToLeft = RightToLeft.No;
            this.txt_MCash.Size = new Size(0x73, 0x1c);
            this.txt_MCash.TabIndex = 11;
            this.txt_MCash.TabStop = false;
            this.txt_MCash.TextAlign = HorizontalAlignment.Center;
            this.txt_MCash.TextChanged += new EventHandler(this.txt_MCash_TextChanged);
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x83, 0x12);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x8a, 0x15);
            this.label6.TabIndex = 10;
            this.label6.Text = "موجودی صندوق شماره 1:";
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x16e, 0x195);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x5c, 0x1d);
            this.btn_Sabt.TabIndex = 0x11;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0xad, 0x195);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4a, 0x1d);
            this.btn_Enseraf.TabIndex = 20;
            this.btn_Enseraf.Text = "انصراف";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.lbl_rprman.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_rprman.ForeColor = Color.Blue;
            this.lbl_rprman.Location = new Point(7, 0x30);
            this.lbl_rprman.Name = "lbl_rprman";
            this.lbl_rprman.Size = new Size(0x80, 0x15);
            this.lbl_rprman.TabIndex = 0x19;
            this.lbl_rprman.TextAlign = ContentAlignment.TopCenter;
            this.rdb_tamirkar.AutoSize = true;
            this.rdb_tamirkar.Enabled = false;
            this.rdb_tamirkar.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_tamirkar.Location = new Point(0x18e, 20);
            this.rdb_tamirkar.Name = "rdb_tamirkar";
            this.rdb_tamirkar.Size = new Size(0xd4, 0x18);
            this.rdb_tamirkar.TabIndex = 0x1a;
            this.rdb_tamirkar.Text = "واریز مبلغ دریافتی به صندوق تعمیرکار";
            this.rdb_tamirkar.UseVisualStyleBackColor = true;
            this.rdb_forooshgah.AutoSize = true;
            this.rdb_forooshgah.Checked = true;
            this.rdb_forooshgah.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_forooshgah.Location = new Point(0x16f, 0x34);
            this.rdb_forooshgah.Name = "rdb_forooshgah";
            this.rdb_forooshgah.Size = new Size(0xf3, 0x18);
            this.rdb_forooshgah.TabIndex = 0x1b;
            this.rdb_forooshgah.TabStop = true;
            this.rdb_forooshgah.Text = "واریز مبلغ دریافتی به صندوق اصلی فروشگاه";
            this.rdb_forooshgah.UseVisualStyleBackColor = true;
            this.rdb_forooshgah.CheckedChanged += new EventHandler(this.rdb_forooshgah_CheckedChanged);
            this.groupBox2.Controls.Add(this.cmb_hesab);
            this.groupBox2.Controls.Add(this.rdb_Pozforooshgah);
            this.groupBox2.Controls.Add(this.rdb_forooshgah);
            this.groupBox2.Controls.Add(this.checkBox4);
            this.groupBox2.Controls.Add(this.rdb_tamirkar);
            this.groupBox2.Controls.Add(this.txt_MCash);
            this.groupBox2.Controls.Add(this.lbl_rprman);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(5, 250);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(620, 0x72);
            this.groupBox2.TabIndex = 0x13;
            this.groupBox2.TabStop = false;
            this.cmb_hesab.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_hesab.Font = new Font("B Yekan", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_hesab.FormattingEnabled = true;
            this.cmb_hesab.Location = new Point(12, 0x52);
            this.cmb_hesab.Name = "cmb_hesab";
            this.cmb_hesab.Size = new Size(0x126, 0x1a);
            this.cmb_hesab.TabIndex = 0x33;
            this.cmb_hesab.Visible = false;
            this.cmb_hesab.SelectedIndexChanged += new EventHandler(this.cmb_hesab_SelectedIndexChanged);
            this.rdb_Pozforooshgah.AutoSize = true;
            this.rdb_Pozforooshgah.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_Pozforooshgah.Location = new Point(0x133, 0x52);
            this.rdb_Pozforooshgah.Name = "rdb_Pozforooshgah";
            this.rdb_Pozforooshgah.Size = new Size(0x12f, 0x18);
            this.rdb_Pozforooshgah.TabIndex = 0x34;
            this.rdb_Pozforooshgah.Text = "دریافت وجه از طریق دستگاه کارت خوان(واریز به حساب)";
            this.rdb_Pozforooshgah.UseVisualStyleBackColor = true;
            this.rdb_Pozforooshgah.CheckedChanged += new EventHandler(this.rdb_Pozforooshgah_CheckedChanged);
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new Point(0x31, 0x11c);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new Size(0xc5, 0x19);
            this.checkBox4.TabIndex = 4;
            this.checkBox4.TabStop = false;
            this.checkBox4.Text = "وصول بدهکاری/ بستانکاری مشتری";
            this.checkBox4.UseVisualStyleBackColor = true;
            this.checkBox4.Visible = false;
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(0xfd, 0x195);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x6b, 0x1d);
            this.radButton1.TabIndex = 0x13;
            this.radButton1.Text = "صدور فیش";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.textBox1_1);
            this.stiReport_0.ReportGuid = "b9ede1badaa447f0822b7315362b4663";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.textBox1.Enabled = false;
            this.textBox1.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.textBox1.Location = new Point(0x278, 0x14f);
            this.textBox1.Name = "textBox1";
            this.textBox1.RightToLeft = RightToLeft.No;
            this.textBox1.Size = new Size(0x73, 30);
            this.textBox1.TabIndex = 50;
            this.textBox1.Tag = "";
            this.textBox1.Text = "0";
            this.textBox1.TextAlign = HorizontalAlignment.Center;
            this.textBox1.Visible = false;
            this.textBox1_1.Item = this.textBox1;
            this.textBox1_1.Name = "textBox1";
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.textBox1_1);
            this.stiReport_1.ReportGuid = "b85e968a2caa4c748f0d46207151ddca";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.stiReport_2.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_2.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_2.ReportAlias = "Report";
            this.stiReport_2.ReportDataSources.Add(this.textBox1_2);
            this.stiReport_2.ReportGuid = "aa6b11f1e6584a6d98e0f7fd19e8d7ed";
            this.stiReport_2.ReportName = "Report";
            this.stiReport_2.ReportSource = manager.GetString("stiReport4.ReportSource");
            this.stiReport_2.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_2.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_2.UseProgressInThread = false;
            this.textBox1_2.Item = this.textBox1;
            this.textBox1_2.Name = "textBox1";
            this.stiReport_3.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_3.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_3.ReportAlias = "Report";
            this.stiReport_3.ReportDataSources.Add(this.textBox1_3);
            this.stiReport_3.ReportGuid = "de06ced0a4214e6aa1c4f1f05ba771da";
            this.stiReport_3.ReportName = "Report";
            this.stiReport_3.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_3.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_3.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_3.UseProgressInThread = false;
            this.textBox1_3.Item = this.textBox1;
            this.textBox1_3.Name = "textBox1";
            this.stiReport_4.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_4.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_4.ReportAlias = "Report";
            this.stiReport_4.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_4.ReportDataSources.Add(this.n_hesabdataDataSet);
            this.stiReport_4.ReportGuid = "acad5576c52b41e39d9cb38d890945fe";
            this.stiReport_4.ReportName = "Report";
            this.stiReport_4.ReportSource = manager.GetString("stiReport5.ReportSource");
            this.stiReport_4.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_4.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_4.UseProgressInThread = false;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.n_hesabdataDataSet_0.DataSetName = "n_hesabdataDataSet";
            this.n_hesabdataDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.n_hesabdataDataSet.Item = this.n_hesabdataDataSet_0;
            this.n_hesabdataDataSet.Name = "n_hesabdataDataSet";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.stiReport_5.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_5.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_5.ReportAlias = "Report";
            this.stiReport_5.ReportDataSources.Add(this.DatabaseDataSet_2);
            this.stiReport_5.ReportGuid = "f4424599698e41d385efcc1ad8a2d0c8";
            this.stiReport_5.ReportName = "Report";
            this.stiReport_5.ReportSource = manager.GetString("stiReport6.ReportSource");
            this.stiReport_5.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_5.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_5.UseProgressInThread = false;
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.chk_chapfaktor.AutoSize = true;
            this.chk_chapfaktor.Location = new Point(0x1d4, 0x175);
            this.chk_chapfaktor.Name = "chk_chapfaktor";
            this.chk_chapfaktor.Size = new Size(150, 0x11);
            this.chk_chapfaktor.TabIndex = 50;
            this.chk_chapfaktor.Text = "چاپ فاکتور تعمیر بعد از ثبت";
            this.chk_chapfaktor.UseVisualStyleBackColor = true;
            this.chk_chapfaktor.Visible = false;
            this.chk_chapfaktor.CheckedChanged += new EventHandler(this.chk_chapfaktor_CheckedChanged);
            this.rdb_A6.AutoSize = true;
            this.rdb_A6.Checked = true;
            this.rdb_A6.Enabled = false;
            this.rdb_A6.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A6.Location = new Point(0x189, 0x175);
            this.rdb_A6.Name = "rdb_A6";
            this.rdb_A6.Size = new Size(0x3f, 0x11);
            this.rdb_A6.TabIndex = 0x1d;
            this.rdb_A6.TabStop = true;
            this.rdb_A6.Text = "سایز A6";
            this.rdb_A6.UseVisualStyleBackColor = true;
            this.rdb_A5.AutoSize = true;
            this.rdb_A5.Enabled = false;
            this.rdb_A5.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A5.Location = new Point(0x13c, 0x175);
            this.rdb_A5.Name = "rdb_A5";
            this.rdb_A5.Size = new Size(0x3f, 0x11);
            this.rdb_A5.TabIndex = 0x1c;
            this.rdb_A5.Text = "سایز A5";
            this.rdb_A5.UseVisualStyleBackColor = true;
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            this.rdb_A4Rasmi.AutoSize = true;
            this.rdb_A4Rasmi.Enabled = false;
            this.rdb_A4Rasmi.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A4Rasmi.Location = new Point(0xc9, 0x175);
            this.rdb_A4Rasmi.Name = "rdb_A4Rasmi";
            this.rdb_A4Rasmi.Size = new Size(0x63, 0x11);
            this.rdb_A4Rasmi.TabIndex = 0x33;
            this.rdb_A4Rasmi.Text = "سایز A4 رسمی";
            this.rdb_A4Rasmi.UseVisualStyleBackColor = true;
            this.rdb_A4Rasmi.CheckedChanged += new EventHandler(this.rdb_A4Rasmi_CheckedChanged);
            this.bindingSource_1.DataSource = this.n_hesabdataDataSet_0;
            this.bindingSource_1.Position = 0;
            this.bindingSource_2.DataMember = "khadamat";
            this.bindingSource_2.DataSource = this.bindingSource_1;
            this.khadamatTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(630, 0x1b7);
            base.ControlBox = false;
            base.Controls.Add(this.rdb_A4Rasmi);
            base.Controls.Add(this.rdb_A6);
            base.Controls.Add(this.chk_chapfaktor);
            base.Controls.Add(this.rdb_A5);
            base.Controls.Add(this.textBox1);
            base.Controls.Add(this.radButton1);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.groupBox2);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_SbtDCashVD";
            base.Opacity = 0.0;
            this.RightToLeft = RightToLeft.Yes;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت دریافت وجه نقد";
            base.WindowState = FormWindowState.Minimized;
            base.Load += new EventHandler(this.Frm_SbtDCashVD_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SbtDCashVD_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Check.EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.btn_Sabt.EndInit();
            this.btn_Enseraf.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.radButton1.EndInit();
            this.databaseDataSet_0.EndInit();
            this.n_hesabdataDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void method_0(object sender, MouseEventArgs e)
        {
            HideCaret(this.txt_Date.Handle);
        }

        private void method_1(object sender, EventArgs e)
        {
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            try
            {
                string str = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Fishprinter").ToString();
                if (str == "")
                {
                    MessageBox.Show("فیش پرینتر پیش فرض در برنامه مشخص نشده است.با مراجعه به قسمت تنظیمات پرینتر، فیش پرینتر پیش فرض برنامه را مشخص نمایید");
                }
                else
                {
                    PrinterSettings printerSettings = new PrinterSettings {
                        PrinterName = str
                    };
                    string str2 = this.class2_0.method_5("SELECT Shop_Name FROM Shop where ID = 1 ");
                    string str3 = this.class2_0.method_5("SELECT Shop_Phone FROM Shop where ID = 1 ");
                    string str4 = DateTime.Now.ToString("T");
                    string str5 = "";
                    this.textBox1.Text = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                    if (this.string_4 == "1")
                    {
                        this.stiReport_2.Load(Application.StartupPath + @"\Fishprinterfak.mrt");
                        str5 = this.string_3;
                    }
                    else
                    {
                        this.stiReport_2.Load(Application.StartupPath + @"\Fishprinter1.mrt");
                        str5 = this.string_14;
                    }
                    (this.stiReport_2.GetComponentByName("ctmname") as StiText).Text = this.txt_Name.Text;
                    (this.stiReport_2.GetComponentByName("rprcost") as StiText).Text = this.txt_Cost.Text;
                    (this.stiReport_2.GetComponentByName("settype") as StiText).Text = this.txt_For.Text;
                    (this.stiReport_2.GetComponentByName("orderid") as StiText).Text = str5;
                    (this.stiReport_2.GetComponentByName("date1") as StiText).Text = this.txt_Date.GetText("yyyy/MM/dd");
                    (this.stiReport_2.GetComponentByName("time1") as StiText).Text = str4;
                    (this.stiReport_2.GetComponentByName("shopphone") as StiText).Text = str3;
                    (this.stiReport_2.GetComponentByName("shopname") as StiText).Text = str2;
                    this.stiReport_2.Print(false, printerSettings);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا");
            }
        }

        private void rdb_A4Rasmi_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_A4Rasmi.Checked)
            {
                int num = 0;
                int num2 = System.Convert.ToInt32(this.string_14);
                try
                {
                    num = System.Convert.ToInt32(this.class2_0.method_5("SELECT Text1 FROM Shop where ID = 1"));
                }
                catch
                {
                    num = 0;
                }
                if (num2 <= num)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show("فاکتور رسمی برای سفارشات شماره  " + num + "  به بعد قابل صدور و چاپ هستند");
                    this.rdb_A5.Checked = true;
                }
            }
        }

        private void rdb_forooshgah_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void rdb_Pozforooshgah_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_Pozforooshgah.Checked)
            {
                this.class2_0.method_3("SELECT Text1 FROM Cash1 where Number1=N'" + this.string_27 + "'", this.cmb_hesab);
                this.cmb_hesab.Visible = true;
            }
            else
            {
                this.cmb_hesab.Text = null;
                this.cmb_hesab.Visible = false;
            }
        }

        private void txt_Bedehkar_Enter(object sender, EventArgs e)
        {
            if (this.chkbox_takhfif.Checked)
            {
                if (this.txt_Takhfif.Text == "")
                {
                    this.txt_Takhfif.Text = "0";
                    this.string_26 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                    double num = System.Convert.ToDouble(this.string_26);
                    double num3 = System.Convert.ToDouble(this.string_24) - num;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                this.string_24 = (System.Convert.ToDouble(this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim())).ToString();
            }
            if (this.chk_Check.Checked)
            {
                if (this.txt_Checkamount.Text == "")
                {
                    this.txt_Checkamount.Text = "0";
                    this.string_25 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                    double num5 = System.Convert.ToDouble(this.string_25);
                    double num7 = System.Convert.ToDouble(this.string_24) - num5;
                    this.txt_Cost.Text = System.Convert.ToString(num7);
                }
                this.string_24 = (System.Convert.ToDouble(this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim())).ToString();
            }
        }

        private void txt_Bedehkar_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                this.string_23 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                if (this.txt_Bedehkar.Text != "")
                {
                    if (this.txt_Bedehkar.Text != "")
                    {
                        double num = System.Convert.ToDouble(this.string_23);
                        double num3 = System.Convert.ToDouble(this.string_24) - num;
                        this.txt_Cost.Text = System.Convert.ToString(num3);
                    }
                    if (System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) < 0.0)
                    {
                        MessageBox.Show("مبلغ بدهکاری وارد شده صحیح نیست.مبلغ بدهکاری باید کوچکتر یا مساوی کل مبلغ سفارش باشد");
                        this.txt_Bedehkar.Text = "0";
                        this.string_23 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                        if (this.txt_Bedehkar.Text != "")
                        {
                            double num5 = System.Convert.ToDouble(this.string_23);
                            double num7 = System.Convert.ToDouble(this.string_24) - num5;
                            this.txt_Cost.Text = System.Convert.ToString(num7);
                        }
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void txt_Bedehkar_MouseEnter(object sender, EventArgs e)
        {
            new ToolTip().SetToolTip(this.txt_Bedehkar, "مبلغ بدهکاری را وارد کنید");
        }

        private void txt_Bedehkar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!this.txt_Bedehkar.Text.Contains("-") && (this.txt_Bedehkar.Text != string.Empty))
                {
                    this.txt_Bedehkar.Text = string.Format("{0:N0}", double.Parse(this.txt_Bedehkar.Text.Replace(",", "")));
                    this.txt_Bedehkar.Select(this.txt_Bedehkar.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void txt_Checkamount_Enter(object sender, EventArgs e)
        {
            if (this.chkbox_Bedehkar.Checked)
            {
                if (this.txt_Bedehkar.Text == "")
                {
                    this.txt_Bedehkar.Text = "0";
                    this.string_23 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                    double num = System.Convert.ToDouble(this.string_23);
                    double num3 = System.Convert.ToDouble(this.string_24) - num;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                this.string_24 = (System.Convert.ToDouble(this.txt_Checkamount.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim())).ToString();
            }
            if (this.chkbox_takhfif.Checked)
            {
                if (this.txt_Takhfif.Text == "")
                {
                    this.txt_Takhfif.Text = "0";
                    this.string_26 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                    double num5 = System.Convert.ToDouble(this.string_26);
                    double num7 = System.Convert.ToDouble(this.string_24) - num5;
                    this.txt_Cost.Text = System.Convert.ToString(num7);
                }
                this.string_24 = (System.Convert.ToDouble(this.txt_Checkamount.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim())).ToString();
            }
        }

        private void txt_Checkamount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Checkamount_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                this.string_25 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                if (this.txt_Checkamount.Text != "")
                {
                    if (this.txt_Checkamount.Text != "")
                    {
                        double num = System.Convert.ToDouble(this.string_25);
                        double num3 = System.Convert.ToDouble(this.string_24) - num;
                        this.txt_Cost.Text = System.Convert.ToString(num3);
                    }
                    if (System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) < 0.0)
                    {
                        MessageBox.Show("مبلغ چک وارد شده صحیح نیست.مبلغ چک باید کوچکتر یا مساوی کل مبلغ سفارش باشد");
                        this.txt_Checkamount.Text = "0";
                        this.string_25 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                        if (this.txt_Checkamount.Text != "")
                        {
                            double num5 = System.Convert.ToDouble(this.string_25);
                            double num7 = System.Convert.ToDouble(this.string_24) - num5;
                            this.txt_Cost.Text = System.Convert.ToString(num7);
                        }
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void txt_Checkamount_MouseEnter(object sender, EventArgs e)
        {
            new ToolTip().SetToolTip(this.txt_Bedehkar, "مبلغ چک را وارد کنید");
        }

        private void txt_Checkamount_TextChanged(object sender, EventArgs e)
        {
            this.btn_Check.Enabled = true;
            if (!this.txt_Checkamount.Text.Contains("-") && (this.txt_Checkamount.Text != string.Empty))
            {
                this.txt_Checkamount.Text = string.Format("{0:N0}", double.Parse(this.txt_Checkamount.Text.Replace(",", "")));
                this.txt_Checkamount.Select(this.txt_Checkamount.TextLength, 0);
            }
        }

        private void txt_Cost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Cost_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_Cost.Text.Contains("-") && (this.txt_Cost.Text != string.Empty))
            {
                this.txt_Cost.Text = string.Format("{0:N0}", double.Parse(this.txt_Cost.Text.Replace(",", "")));
                this.txt_Cost.Select(this.txt_Cost.TextLength, 0);
            }
        }

        private void txt_MCash_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_MCash.Text.Contains("-") && (this.txt_MCash.Text != string.Empty))
            {
                this.txt_MCash.Text = string.Format("{0:N0}", double.Parse(this.txt_MCash.Text.Replace(",", "")));
                this.txt_MCash.Select(this.txt_MCash.TextLength, 0);
            }
        }

        private void txt_Takhfif_Enter(object sender, EventArgs e)
        {
            if (this.chkbox_Bedehkar.Checked)
            {
                if (this.txt_Bedehkar.Text == "")
                {
                    this.txt_Bedehkar.Text = "0";
                    this.string_23 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                    double num = System.Convert.ToDouble(this.string_23);
                    double num3 = System.Convert.ToDouble(this.string_24) - num;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                this.string_24 = (System.Convert.ToDouble(this.txt_Takhfif.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim())).ToString();
            }
            if (this.chk_Check.Checked)
            {
                if (this.txt_Checkamount.Text == "")
                {
                    this.txt_Checkamount.Text = "0";
                    this.string_25 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                    double num5 = System.Convert.ToDouble(this.string_25);
                    double num7 = System.Convert.ToDouble(this.string_24) - num5;
                    this.txt_Cost.Text = System.Convert.ToString(num7);
                }
                this.string_24 = (System.Convert.ToDouble(this.txt_Takhfif.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim())).ToString();
            }
        }

        private void txt_Takhfif_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Takhfif_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                this.string_26 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                if (this.txt_Takhfif.Text != "")
                {
                    if (this.txt_Takhfif.Text != "")
                    {
                        double num = System.Convert.ToDouble(this.string_26);
                        double num3 = System.Convert.ToDouble(this.string_24) - num;
                        this.txt_Cost.Text = System.Convert.ToString(num3);
                    }
                    if (System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) < 0.0)
                    {
                        MessageBox.Show("مبلغ تخفیف وارد شده صحیح نیست.مبلغ تخفیف باید کوچکتر یا مساوی کل مبلغ سفارش باشد");
                        this.txt_Takhfif.Text = "0";
                        this.string_26 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                        if (this.txt_Takhfif.Text != "")
                        {
                            double num5 = System.Convert.ToDouble(this.string_26);
                            double num7 = System.Convert.ToDouble(this.string_24) - num5;
                            this.txt_Cost.Text = System.Convert.ToString(num7);
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_Takhfif_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!this.txt_Takhfif.Text.Contains("-") && (this.txt_Takhfif.Text != string.Empty))
                {
                    this.txt_Takhfif.Text = string.Format("{0:N0}", double.Parse(this.txt_Takhfif.Text.Replace(",", "")));
                    this.txt_Takhfif.Select(this.txt_Takhfif.TextLength, 0);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        public string ADatahesabidkart
        {
            get
            {
                return this.mHiEbXnOtu;
            }
            set
            {
                this.mHiEbXnOtu = value;
            }
        }

        public string ADatahesabkartname
        {
            get
            {
                return this.string_20;
            }
            set
            {
                this.string_20 = value;
            }
        }

        public string ADatakartkhant
        {
            get
            {
                return this.string_19;
            }
            set
            {
                this.string_19 = value;
            }
        }

        public string ADatasandooght
        {
            get
            {
                return this.string_18;
            }
            set
            {
                this.string_18 = value;
            }
        }

        public double Databedealarm
        {
            get
            {
                return this.double_0;
            }
            set
            {
                this.double_0 = value;
            }
        }

        public double DataBestankar
        {
            get
            {
                return this.double_1;
            }
            set
            {
                this.double_1 = value;
            }
        }

        public string Datacashcode
        {
            get
            {
                return this.string_6;
            }
            set
            {
                this.string_6 = value;
            }
        }

        public string Datachecknes
        {
            get
            {
                return this.string_9;
            }
            set
            {
                this.string_9 = value;
            }
        }

        public string datacheckorder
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

        public string datachkbedeh
        {
            get
            {
                return this.string_5;
            }
            set
            {
                this.string_5 = value;
            }
        }

        public string datachkmotafaid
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

        public string DataCost
        {
            get
            {
                return this.txt_Cost.Text;
            }
            set
            {
                this.txt_Cost.Text = value;
            }
        }

        public string Datactmcheck
        {
            get
            {
                return this.string_12;
            }
            set
            {
                this.string_12 = value;
            }
        }

        public string Datafishprintfak
        {
            get
            {
                return this.string_4;
            }
            set
            {
                this.string_4 = value;
            }
        }

        public string DataFor
        {
            get
            {
                return this.txt_For.Text;
            }
            set
            {
                this.txt_For.Text = value;
            }
        }

        public string Datafrmcomsale
        {
            get
            {
                return this.string_13;
            }
            set
            {
                this.string_13 = value;
            }
        }

        public string Dataidessential2
        {
            get
            {
                return this.string_10;
            }
            set
            {
                this.string_10 = value;
            }
        }

        public string datamaxfakid1
        {
            get
            {
                return this.string_3;
            }
            set
            {
                this.string_3 = value;
            }
        }

        public string Datanaghdi
        {
            get
            {
                return this.string_11;
            }
            set
            {
                this.string_11 = value;
            }
        }

        public bool datanashod
        {
            get
            {
                return this.bool_0;
            }
            set
            {
                this.bool_0 = value;
            }
        }

        public string DataorderID
        {
            get
            {
                return this.string_14;
            }
            set
            {
                this.string_14 = value;
            }
        }

        public string DataorderIDbes
        {
            get
            {
                return this.string_15;
            }
            set
            {
                this.string_15 = value;
            }
        }

        public string DataorderIDcash
        {
            get
            {
                return this.string_16;
            }
            set
            {
                this.string_16 = value;
            }
        }

        public string Datarprname
        {
            get
            {
                return this.string_8;
            }
            set
            {
                this.string_8 = value;
            }
        }

        public string Datasbttahvil
        {
            get
            {
                return this.string_7;
            }
            set
            {
                this.string_7 = value;
            }
        }

        public string Datatyped
        {
            get
            {
                return this.string_17;
            }
            set
            {
                this.string_17 = value;
            }
        }

        public string enserafdisable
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

        public string String_0
        {
            get
            {
                return this.txt_CtmID.Text;
            }
            set
            {
                this.txt_CtmID.Text = value;
            }
        }

        public string String_1
        {
            get
            {
                return this.txt_Name.Text;
            }
            set
            {
                this.txt_Name.Text = value;
            }
        }
    }
}

