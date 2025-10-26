namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_EditSefaresh : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_Sbt;
        private GroupBox grpbox_Specification;
        private IContainer icontainer_0;
        private Label label1;
        private Label label10;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label8;
        private Label label9;
        private Label moXrUjKtylN;
        private Label savelabel1;
        private Label savelabel2;
        private Label savelabel3;
        private TextBox txt_Access;
        private TextBox txt_CtmName;
        private TextBox txt_Date;
        private TextBox txt_Description;
        private TextBox txt_MobSrl;
        private TextBox txt_MobType;
        private TextBox txt_OrderID;
        private TextBox txt_Problem;
        private TextBox txt_Services;
        private TextBox txt_Time;

        public Frm_EditSefaresh()
        {
            Class16.AhRyqQNzr6TmT();
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            if ((this.txt_MobType.Text == "") | (this.txt_MobSrl.Text == ""))
            {
                MessageBox.Show("لطفا تمامی فیلدهای ستاره دار را کامل نمایید", "خطا", MessageBoxButtons.OK);
            }
            else
            {
                try
                {
                    new Class13.Class14().method_0(string.Concat(new object[] { "update Orders set Mob_Type='", this.txt_MobType.Text, "',Brd_Serial='", this.txt_MobSrl.Text, "',Accessories='", this.txt_Access.Text, "',Problems='", this.txt_Problem.Text, "',Services='", this.txt_Services.Text, "',Description='", this.txt_Description.Text, "' WHERE ID=", int.Parse(this.txt_OrderID.Text) }));
                    MessageBox.Show("عمليات ویرایش با موفقيت انجام گرديد");
                    base.Close();
                }
                catch
                {
                    MessageBox.Show("ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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

        private void Frm_EditSefaresh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_EditSefaresh_Load(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            this.grpbox_Specification = new GroupBox();
            this.label10 = new Label();
            this.label8 = new Label();
            this.txt_Description = new TextBox();
            this.txt_Services = new TextBox();
            this.moXrUjKtylN = new Label();
            this.txt_Problem = new TextBox();
            this.label6 = new Label();
            this.txt_Access = new TextBox();
            this.label5 = new Label();
            this.label4 = new Label();
            this.txt_MobSrl = new TextBox();
            this.txt_MobType = new TextBox();
            this.txt_Time = new TextBox();
            this.txt_Date = new TextBox();
            this.label3 = new Label();
            this.label2 = new Label();
            this.label1 = new Label();
            this.savelabel1 = new Label();
            this.savelabel2 = new Label();
            this.savelabel3 = new Label();
            this.txt_CtmName = new TextBox();
            this.txt_OrderID = new TextBox();
            this.label9 = new Label();
            this.btn_Enseraf = new RadButton();
            this.btn_Sbt = new RadButton();
            this.grpbox_Specification.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Sbt.BeginInit();
            base.SuspendLayout();
            this.grpbox_Specification.Controls.Add(this.label10);
            this.grpbox_Specification.Controls.Add(this.label8);
            this.grpbox_Specification.Controls.Add(this.txt_Description);
            this.grpbox_Specification.Controls.Add(this.txt_Services);
            this.grpbox_Specification.Controls.Add(this.moXrUjKtylN);
            this.grpbox_Specification.Controls.Add(this.txt_Problem);
            this.grpbox_Specification.Controls.Add(this.label6);
            this.grpbox_Specification.Controls.Add(this.txt_Access);
            this.grpbox_Specification.Controls.Add(this.label5);
            this.grpbox_Specification.Controls.Add(this.label4);
            this.grpbox_Specification.Controls.Add(this.txt_MobSrl);
            this.grpbox_Specification.Controls.Add(this.txt_MobType);
            this.grpbox_Specification.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Specification.Location = new Point(5, 0x35);
            this.grpbox_Specification.Name = "grpbox_Specification";
            this.grpbox_Specification.Size = new Size(0x26f, 0xae);
            this.grpbox_Specification.TabIndex = 0;
            this.grpbox_Specification.TabStop = false;
            this.grpbox_Specification.Text = "مشخصات دستگاه";
            this.label10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x76, 0x65);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x3d, 0x15);
            this.label10.TabIndex = 10;
            this.label10.Text = "توضیحات:";
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x132, 0x65);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x6a, 0x15);
            this.label8.TabIndex = 9;
            this.label8.Text = "خدمات نرم افزاری:";
            this.txt_Description.BackColor = SystemColors.Window;
            this.txt_Description.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Description.Location = new Point(7, 0x62);
            this.txt_Description.Multiline = true;
            this.txt_Description.Name = "txt_Description";
            this.txt_Description.Size = new Size(0x6d, 0x44);
            this.txt_Description.TabIndex = 6;
            this.txt_Description.Enter += new EventHandler(this.txt_Access_Enter);
            this.txt_Services.BackColor = SystemColors.Window;
            this.txt_Services.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Services.Location = new Point(0xbd, 0x62);
            this.txt_Services.Multiline = true;
            this.txt_Services.Name = "txt_Services";
            this.txt_Services.Size = new Size(0x72, 0x44);
            this.txt_Services.TabIndex = 5;
            this.txt_Services.Enter += new EventHandler(this.txt_Access_Enter);
            this.moXrUjKtylN.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.moXrUjKtylN.Location = new Point(0x22c, 0x65);
            this.moXrUjKtylN.Name = "label7";
            this.moXrUjKtylN.Size = new Size(0x22, 0x15);
            this.moXrUjKtylN.TabIndex = 8;
            this.moXrUjKtylN.Text = "ایراد:";
            this.txt_Problem.BackColor = SystemColors.Window;
            this.txt_Problem.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Problem.Location = new Point(0x1a5, 0x62);
            this.txt_Problem.Multiline = true;
            this.txt_Problem.Name = "txt_Problem";
            this.txt_Problem.Size = new Size(0x81, 0x44);
            this.txt_Problem.TabIndex = 4;
            this.txt_Problem.Enter += new EventHandler(this.txt_Access_Enter);
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0xd8, 0x1f);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x33, 0x15);
            this.label6.TabIndex = 7;
            this.label6.Text = "متعلقات:";
            this.txt_Access.BackColor = SystemColors.Window;
            this.txt_Access.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Access.Location = new Point(7, 0x1d);
            this.txt_Access.Multiline = true;
            this.txt_Access.Name = "txt_Access";
            this.txt_Access.Size = new Size(0xce, 0x2f);
            this.txt_Access.TabIndex = 3;
            this.txt_Access.Enter += new EventHandler(this.txt_Access_Enter);
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x22d, 0x3f);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x33, 0x15);
            this.label5.TabIndex = 5;
            this.label5.Text = "*سریال:";
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x22f, 30);
            this.label4.Name = "label4";
            this.label4.Size = new Size(40, 0x15);
            this.label4.TabIndex = 4;
            this.label4.Text = "*مدل:";
            this.txt_MobSrl.BackColor = SystemColors.Window;
            this.txt_MobSrl.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_MobSrl.Location = new Point(0x131, 0x3e);
            this.txt_MobSrl.Name = "txt_MobSrl";
            this.txt_MobSrl.RightToLeft = RightToLeft.No;
            this.txt_MobSrl.Size = new Size(0xf5, 0x1c);
            this.txt_MobSrl.TabIndex = 2;
            this.txt_MobSrl.Enter += new EventHandler(this.txt_MobType_Enter);
            this.txt_MobType.AutoCompleteCustomSource.AddRange(new string[] { 
                "Nokia ", "Nokia 100 ", "Nokia 101 ", "Nokia 103 ", "Nokia 105 ", "Nokia 106 ", "Nokia 107 Dual SIM ", "Nokia 108 Dual SIM ", "Nokia 109 ", "Nokia 110 ", "Nokia 1100 ", "Nokia 1101 ", "Nokia 111 ", "Nokia 1110 ", "Nokia 1110i ", "Nokia 1112 ",
                "Nokia 112 ", "Nokia 113 ", "Nokia 114 ", "Nokia 1200 ", "Nokia 1202 ", "Nokia 1208 ", "Nokia 1209 ", "Nokia 1280 ", "Nokia 1600 ", "Nokia 1616 ", "Nokia 1650 ", "Nokia 1661 ", "Nokia 1662 ", "Nokia 1680 classic ", "Nokia 1800 ", "Nokia 206 ",
                "Nokia 207 ", "Nokia 208 ", "Nokia 2100 ", "Nokia 2110 ", "Nokia 220 ", "Nokia 2220 slide ", "Nokia 225 ", "Nokia 225 Dual SIM ", "Nokia 2300 ", "Nokia 2310 ", "Nokia 2323 classic ", "Nokia 2330 classic ", "Nokia 2600 ", "Nokia 2600 classic ", "Nokia 2610 ", "Nokia 2626 ",
                "Nokia 2630 ", "Nokia 2650 ", "Nokia 2652 ", "Nokia 2660 ", "Nokia 2680 slide ", "Nokia 2690 ", "Nokia 2700 classic ", "Nokia 2710 Navigation Edition ", "Nokia 2720 fold ", "Nokia 2730 classic ", "Nokia 2760 ", "Nokia 301 ", "Nokia 3100 ", "Nokia 3108 ", "Nokia 3109 classic ", "Nokia 3110 ",
                "Nokia 3110 classic ", "Nokia 3110 Evolve ", "Nokia 3120 ", "Nokia 3120 classic ", "Nokia 3128 ", "Nokia 3200 ", "Nokia 3208c ", "Nokia 3210 ", "Nokia 3220 ", "Nokia 3230 ", "Nokia 3250 ", "Nokia 3300 ", "Nokia 3310 ", "Nokia 3330 ", "Nokia 3350 ", "Nokia 3410 ",
                "Nokia 3500 classic ", "Nokia 3510 ", "Nokia 3510i ", "Nokia 3530 ", "Nokia 3555 ", "Nokia 3600 slide ", "Nokia 3610 ", "Nokia 3610 fold ", "Nokia 3650 ", "Nokia 3660 ", "Nokia 3710 fold ", "Nokia 3720 classic ", "Nokia 500 ", "Nokia 5000 ", "Nokia 5030 XpressRadio ", "Nokia 5070 ",
                "Nokia 5100 ", "Nokia 5110 ", "Nokia 5130 XpressMusic ", "Nokia 5132 XpressMusic ", "Nokia 5140 ", "Nokia 5140i ", "Nokia 515 ", "Nokia 5200 ", "Nokia 5210 ", "Nokia 5220 XpressMusic ", "Nokia 5230 ", "Nokia 5233 ", "Nokia 5235 Comes With Music ", "Nokia 5250 ", "Nokia 5300 ", "Nokia 5310 XpressMusic ",
                "Nokia 5320 XpressMusic ", "Nokia 5330 Mobile TV Edition ", "Nokia 5330 XpressMusic ", "Nokia 5500 Sport ", "Nokia 5510 ", "Nokia 5530 XpressMusic ", "Nokia 5610 ", "Nokia 5610 XpressMusic ", "Nokia 5630 XpressMusic ", "Nokia 5700 ", "Nokia 5730 XpressMusic ", "Nokia 5800 Navigation Edition ", "Nokia 5800 XpressMusic ", "Nokia 600 ", "Nokia 6020 ", "Nokia 6021 ",
                "Nokia 603 ", "Nokia 6030 ", "Nokia 6060 ", "Nokia 6070 ", "Nokia 6080 ", "Nokia 6085 ", "Nokia 6086 ", "Nokia 6100 ", "Nokia 6101 ", "Nokia 6103 ", "Nokia 6108 ", "Nokia 6110 ", "Nokia 6110 Navigator ", "Nokia 6111 ", "Nokia 6120 classic ", "Nokia 6121 classic ",
                "Nokia 6124 classic ", "Nokia 6125 ", "Nokia 6126 ", "Nokia 6130 ", "Nokia 6131 ", "Nokia 6133 ", "Nokia 6136 ", "Nokia 6150 ", "Nokia 6151 ", "Nokia 6170 ", "Nokia 6208c ", "Nokia 6210 ", "Nokia 6210 Navigator ", "Nokia 6212 classic ", "Nokia 6216 classic ", "Nokia 6220 ",
                "Nokia 6220 classic ", "Nokia 6230 ", "Nokia 6230i ", "Nokia 6233 ", "Nokia 6234 ", "Nokia 6250 ", "Nokia 6260 ", "Nokia 6260 slide ", "Nokia 6263 ", "Nokia 6267 ", "Nokia 6270 ", "Nokia 6280 ", "Nokia 6282 ", "Nokia 6288 ", "Nokia 6290 ", "Nokia 6300 ",
                "Nokia 6300i ", "Nokia 6301 ", "Nokia 6303 classic ", "Nokia 6303i classic ", "Nokia 6310 ", "Nokia 6310i ", "Nokia 6350 ", "Nokia 6500 ", "Nokia 6500 classic ", "Nokia 6500 slide ", "Nokia 6510 ", "Nokia 6555 ", "Nokia 6600 ", "Nokia 6600 fold ", "Nokia 6600 slide ", "Nokia 6600i slide ",
                "Nokia 6610 ", "Nokia 6610i ", "Nokia 6620 ", "Nokia 6630 ", "Nokia 6650 ", "Nokia 6650 fold ", "Nokia 6650 T-Mobile ", "Nokia 6670 ", "Nokia 6680 ", "Nokia 6681 ", "Nokia 6700 classic ", "Nokia 6700 slide ", "Nokia 6708 ", "Nokia 6710 Navigator ", "Nokia 6720 classic ", "Nokia 6730 classic ",
                "Nokia 6760 slide ", "Nokia 6788 ", "Nokia 6790 Surge ", "Nokia 6800 ", "Nokia 6810 ", "Nokia 6820 ", "Nokia 6822 ", "Nokia 700 ", "Nokia 701 ", "Nokia 7020 ", "Nokia 702T ", "Nokia 7070 Prism ", "Nokia 7100 Supernova ", "Nokia 7110 ", "Nokia 7200 ", "Nokia 7210 ",
                "Nokia 7210 Supernova ", "Nokia 7230 ", "Nokia 7250 ", "Nokia 7250i ", "Nokia 7260 ", "Nokia 7270 ", "Nokia 7280 ", "Nokia 7310 Supernova ", "Nokia 7360 ", "Nokia 7370 ", "Nokia 7373 ", "Nokia 7380 ", "Nokia 7390 ", "Nokia 7500 Prism ", "Nokia 7510 Supernova ", "Nokia 7600 ",
                "Nokia 7610 ", "Nokia 7610 Supernova ", "Nokia 7650 ", "Nokia 7700 ", "Nokia 7710 ", "Nokia 7900 Crystal Prism", "Nokia 7900 Prism ", "Nokia 800c ", "Nokia 801T ", "Nokia 808 PureView ", "Nokia 8110 ", "Nokia 8210 ", "Nokia 8250 ", "Nokia 8310 ", "Nokia 8600 Luna ", "Nokia 8800 ",
                "Nokia 8800 Arte ", "Nokia 8800 Carbon Arte ", "Nokia 8800 Gold Arte ", "Nokia 8800 Sapphire Arte ", "Nokia 8800 Sirocco ", "Nokia 8810 ", "Nokia 8850 ", "Nokia 8855 ", "Nokia 8890 ", "Nokia 8910 ", "Nokia 8910i ", "Nokia 9000 Communicator ", "Nokia 9110i Communicator ", "Nokia 9210 Communicator ", "Nokia 9210i Communicator ", "Nokia 9300 ",
                "Nokia 9300i ", "Nokia 9500 ", "Nokia Asha 200 ", "Nokia Asha 201 ", "Nokia Asha 202 ", "Nokia Asha 203 ", "Nokia Asha 205 ", "Nokia Asha 210 ", "Nokia Asha 230 ", "Nokia Asha 300 ", "Nokia Asha 302 ", "Nokia Asha 303 ", "Nokia Asha 305 ", "Nokia Asha 306 ", "Nokia Asha 308 ", "Nokia Asha 309 ",
                "Nokia Asha 310 ", "Nokia Asha 311 ", "Nokia Asha 500 ", "Nokia Asha 500 Dual SIM", "Nokia Asha 501 ", "Nokia Asha 502 Dual SIM", "Nokia Asha 503 ", "Nokia Asha 503 Dual SIM", "Nokia Astound ", "Nokia C1-00 ", "Nokia C1-01 ", "Nokia C1-02 ", "Nokia C2-00 ", "Nokia C2-01 ", "Nokia C2-02 ", "Nokia C2-03 ",
                "Nokia C2-05 ", "Nokia C2-06 ", "Nokia C3 ", "Nokia C3-01 Gold Edition", "Nokia C3-01 Touch and Type ", "Nokia C5 ", "Nokia C5 5MP ", "Nokia C5 TD-SCDMA ", "Nokia C5-03 ", "Nokia C5-04 ", "Nokia C5-05 ", "Nokia C5-06 ", "Nokia C6 ", "Nokia C6-01 ", "Nokia C7 ", "Nokia E5 ",
                "Nokia E50 ", "Nokia E51 ", "Nokia E51 camera-free ", "Nokia E52 ", "Nokia E55 ", "Nokia E6 ", "Nokia E60 ", "Nokia E61 ", "Nokia E61i ", "Nokia E62 ", "Nokia E63 ", "Nokia E65 ", "Nokia E66 ", "Nokia E7 ", "Nokia E70 ", "Nokia E71 ",
                "Nokia E72 ", "Nokia E73 Mode ", "Nokia E75 ", "Nokia E90 ", "Nokia Lumia 1020 ", "Nokia Lumia 1320 ", "Nokia Lumia 1520 ", "Nokia Lumia 2520 ", "Nokia Lumia 505 ", "Nokia Lumia 510 ", "Nokia Lumia 520 ", "Nokia Lumia 525 ", "Nokia Lumia 610 ", "Nokia Lumia 610 NFC ", "Nokia Lumia 620 ", "Nokia Lumia 625 ",
                "Nokia Lumia 630 ", "Nokia Lumia 630 Dual SIM ", "Nokia Lumia 635 ", "Nokia Lumia 710 ", "Nokia Lumia 720 ", "Nokia Lumia 800 ", "Nokia Lumia 810 ", "Nokia Lumia 820 ", "Nokia Lumia 822 ", "Nokia Lumia 900 ", "Nokia Lumia 920 ", "Nokia Lumia 925 ", "Nokia Lumia 928 ", "Nokia Lumia 930 ", "Nokia Lumia Icon ", "Nokia Mural ",
                "Nokia N70 ", "Nokia N71 ", "Nokia N72 ", "Nokia N73 ", "Nokia N75 ", "Nokia N76 ", "Nokia N77 ", "Nokia N78 ", "Nokia N79 ", "Nokia N8 ", "Nokia N80 ", "Nokia N81 ", "Nokia N81 8GB ", "Nokia N82 ", "Nokia N85 ", "Nokia N86 8MP ",
                "Nokia N9 ", "Nokia N90 ", "Nokia N900 ", "Nokia N91 ", "Nokia N92 ", "Nokia N93 ", "Nokia N93i ", "Nokia N95 ", "Nokia N95 8GB ", "Nokia N96 ", "Nokia N97 ", "Nokia N97 mini ", "Nokia N-Gage ", "Nokia N-Gage QD ", "Nokia Oro ", "Nokia T7 ",
                "Nokia X ", "Nokia X+ ", "Nokia X1-00 ", "Nokia X1-01 ", "Nokia X2 ", "Nokia X2 Dual SIM ", "Nokia X2-01 ", "Nokia X2-02 ", "Nokia X2-05 ", "Nokia X3 ", "Nokia X3-02 Touch and Type ", "Nokia X5 TD-SCDMA ", "Nokia X5-01 ", "Nokia X6 ", "Nokia X6 16GB ", "Nokia X6 8GB ",
                "Nokia X7-00 ", "Nokia XL ", "Samsung ", "Samsung A100 ", "Samsung A110 ", "Samsung A117 ", "Samsung A127 ", "Samsung A167 ", "Samsung A177 ", "Samsung A200 ", "Samsung A200K Nori F ", "Samsung A220 F Nori ", "Samsung A237 ", "Samsung A257 Magnet ", "Samsung A300 ", "Samsung A400 ",
                "Samsung A411 ", "Samsung A437 ", "Samsung A500 ", "Samsung A517 ", "Samsung A637 ", "Samsung A657 ", "Samsung A667 Evergreen ", "Samsung A687 Strive ", "Samsung A697 Sunburst", "Samsung A711 ", "Samsung A717 ", "Samsung A727 ", "Samsung A737 ", "Samsung A746 ", "Samsung A767 Propel ", "Samsung A777 ",
                "Samsung A797 Flight ", "Samsung A800 ", "Samsung A817 Solstice II ", "Samsung A827 Access ", "Samsung A837 Rugby ", "Samsung A847 Rugby II ", "Samsung A867 Eternity ", "Samsung A877 Impression ", "Samsung A886 Forever ", "Samsung A887 Solstice ", "Samsung A897 Mythic ", "Samsung A927 Flight II ", "Samsung Armani ", "Samsung Ativ Odyssey I930 ", "Samsung ATIV S ", "Samsung ATIV S Neo ",
                "Samsung Ativ Tab ", "Samsung B100 ", "Samsung B110 ", "Samsung B130 ", "Samsung B200 ", "Samsung B210 ", "Samsung B2100 Xplorer ", "Samsung B2700 ", "Samsung B300 ", "Samsung B320 ", "Samsung B3210 CorbyTXT ", "Samsung B3310 ", "Samsung B3410 ", "Samsung B3410W Ch@t ", "Samsung B500 ", "Samsung B510 ",
                "Samsung B520 ", "Samsung B5310 CorbyPRO ", "Samsung B5702 ", "Samsung B5722 ", "Samsung B6520 Omnia PRO 5 ", "Samsung B7300 Omnia LITE ", "Samsung B7320 OmniaPRO ", "Samsung B7330 OmniaPRO ", "Samsung B7350 Omnia PRO 4 ", "Samsung B7610 OmniaPRO ", "Samsung B7620 Giorgio Armani ", "Samsung B7722 ", "Samsung C100 ", "Samsung C110 ", "Samsung C120 ", "Samsung C130 ",
                "Samsung C140 ", "Samsung C160 ", "Samsung C170 ", "Samsung C180 ", "Samsung C200 ", "Samsung C210 ", "Samsung C230 ", "Samsung C240 ", "Samsung C250 ", "Samsung C260 ", "Samsung C270 ", "Samsung C275 ", "Samsung C300 ", "Samsung C3010 ", "Samsung C3050 Stratus ", "Samsung C3060R ",
                "Samsung C3110 ", "Samsung C3200 Monte Bar ", "Samsung C3212 ", "Samsung C3300K Champ", "Samsung C3312 Duos ", "Samsung C3322 ", "Samsung C3330 Champ 2 ", "Samsung C3350 ", "Samsung C3510 Corby POP ", "Samsung C3520 ", "Samsung C3530 ", "Samsung C3560 ", "Samsung C3630 ", "Samsung C3752 ", "Samsung C3782 Evan ", "Samsung C400 ",
                "Samsung C414 ", "Samsung C450 ", "Samsung C500 ", "Samsung C5010 Squash ", "Samsung C510 ", "Samsung C5130 ", "Samsung C520 ", "Samsung C5212 ", "Samsung C5220 ", "Samsung C5510 ", "Samsung C6112 ", "Samsung C6620 ", "Samsung C6625 ", "Samsung C6712 Star II DUOS ", "Samsung Ch@t 222 ", "Samsung Ch@t 322 ",
                "Samsung Ch@t 322 Wi-Fi ", "Samsung Ch@t 335 ", "Samsung Ch@t 350 ", "Samsung Ch@t 357 ", "Samsung Ch@t 527 ", "Samsung Champ Neo Duos C3262 ", "Samsung Corby TV ", "Samsung D100 ", "Samsung D300 ", "Samsung D410 ", "Samsung D428 ", "Samsung D488 ", "Samsung D500 ", "Samsung D510 ", "Samsung D520 ", "Samsung D550 ",
                "Samsung D600 ", "Samsung D700 ", "Samsung D710 ", "Samsung D720 ", "Samsung D730 ", "Samsung D780 ", "Samsung D78O ", "Samsung D800 ", "Samsung D810 ", "Samsung D820 ", "Samsung D830 ", "Samsung D840 ", "Samsung D870 ", "Samsung D880 Duos ", "Samsung D900 ", "Samsung D900i ",
                "Samsung D980 ", "Samsung Dart ", "Samsung DoubleTime ", "Samsung DuosTV I6712 ", "Samsung E100 ", "Samsung E105 ", "Samsung E1070 ", "Samsung E1080T ", "Samsung E1085T ", "Samsung E1100 ", "Samsung E1107 Crest Solar ", "Samsung E1110 ", "Samsung E1117 ", "Samsung E1120 ", "Samsung E1125 ", "Samsung E1130B ",
                "Samsung E1150 ", "Samsung E1160 ", "Samsung E1170 ", "Samsung E1182 ", "Samsung E1190 ", "Samsung E1195 ", "Samsung E1200 Pusha ", "Samsung E1202 ", "Samsung E1205 ", "Samsung E1210 ", "Samsung E1225F ", "Samsung E1230 ", "Samsung E1232B ", "Samsung E1252 ", "Samsung E1282T ", "Samsung E1310 ",
                "Samsung E1360 ", "Samsung E1390 ", "Samsung E1410 ", "Samsung E200 ", "Samsung E200 ECO ", "Samsung E210 ", "Samsung E2100 ", "Samsung E2100B ", "Samsung E2120 ", "Samsung E2121B ", "Samsung E2130 ", "Samsung E215 ", "Samsung E2152 ", "Samsung E2210B ", "Samsung E2230 ", "Samsung E2232 ",
                "Samsung E2252 ", "Samsung E230 ", "Samsung E2330 ", "Samsung E2370 Xcover ", "Samsung E250 ", "Samsung E251 ", "Samsung E2510 ", "Samsung E2530 ", "Samsung E2550 Monte Slider ", "Samsung E2600 ", "Samsung E2652 Champ Duos ", "Samsung E2652W Champ Duos ", "Samsung E300 ", "Samsung E310 ", "Samsung E3210 ", "Samsung E3213 Hero ",
                "Samsung E330 ", "Samsung E340 ", "Samsung E350 ", "Samsung E360 ", "Samsung E370 ", "Samsung E380 ", "Samsung E390 ", "Samsung E400 ", "Samsung E410 ", "Samsung E420 ", "Samsung E480 ", "Samsung E490 ", "Samsung E500 ", "Samsung E530 ", "Samsung E570 ", "Samsung E590 ",
                "Samsung E600 ", "Samsung E610 ", "Samsung E620 ", "Samsung E630 ", "Samsung E640 ", "Samsung E690 ", "Samsung E700 ", "Samsung E715 ", "Samsung E720 ", "Samsung E730 ", "Samsung E740 ", "Samsung E750 ", "Samsung E760 ", "Samsung E770 ", "Samsung E780 ", "Samsung E790 ",
                "Samsung E800 ", "Samsung E810 ", "Samsung E830 ", "Samsung E840 ", "Samsung E850 ", "Samsung E860 ", "Samsung E870 ", "Samsung E880 ", "Samsung E890 ", "Samsung E898 ", "Samsung E900 ", "Samsung E950 ", "Samsung Exhibit 4G ", "Samsung Exhibit II 4G ", "Samsung Exhilarate ", "Samsung F110 ",
                "Samsung F200 ", "Samsung F210 ", "Samsung F250 ", "Samsung F268 ", "Samsung F270 Beat ", "Samsung F275 ", "Samsung F300 ", "Samsung F330 ", "Samsung F400 ", "Samsung F480 ", "Samsung F480i ", "Samsung F490 ", "Samsung F500 ", "Samsung F510 ", "Samsung F520 ", "Samsung F700 ",
                "Samsung Focus ", "Samsung Focus 2 I667 ", "Samsung Focus Flash I677 ", "Samsung Focus S I937 ", "Samsung G400 Soul ", "Samsung G600 ", "Samsung G800 ", "Samsung G810 ", "Samsung Galaxy 551 ", "Samsung Galaxy A ", "Samsung Galaxy Ace 2 I8160 ", "Samsung Galaxy Ace 3 ", "Samsung Galaxy Ace Duos ", "Samsung Galaxy Ace Duos I589 ", "Samsung Galaxy Ace Plus S7500 ", "Samsung Galaxy Ace S5830 ",
                "Samsung Galaxy Appeal I827 ", "Samsung Galaxy Beam ", "Samsung Galaxy Camera", "Samsung Galaxy Chat B5330 ", "Samsung Galaxy Core Advance ", "Samsung Galaxy Core I8260 ", "Samsung Galaxy Core Plus ", "Samsung Galaxy Discover ", "Samsung Galaxy Express 2 ", "Samsung Galaxy Express I437 ", "Samsung Galaxy Express I8730 ", "Samsung Galaxy Fame S6810 ", "Samsung Galaxy Fit S5670 ", "Samsung Galaxy Fresh S7390 ", "Samsung Galaxy Gio S5660 ", "Samsung Galaxy Grand 2 ",
                "Samsung Galaxy Grand I9080 ", "Samsung Galaxy Grand I9082 ", "Samsung Galaxy Grand Neo ", "Samsung Galaxy J ", "Samsung Galaxy K zoom ", "Samsung Galaxy M Pro B7800 ", "Samsung Galaxy M Style M340S ", "Samsung Galaxy Mega 5.8 I9150 ", "Samsung Galaxy Mega 6.3 I9200 ", "Samsung Galaxy mini 2 S6500 ", "Samsung Galaxy Mini S5570 ", "Samsung Galaxy Music Duos S6012 ", "Samsung Galaxy Music S6010 ", "Samsung Galaxy Nexus ", "Samsung Galaxy Note ", "Samsung Galaxy Note 10.1 2014 Edition ",
                "Samsung Galaxy Note 10.1 N8000 ", "Samsung Galaxy Note 10.1 N8010 ", "Samsung Galaxy Note 3 N9000 ", "Samsung Galaxy Note 3 N9002 ", "Samsung Galaxy Note 3 N9005 ", "Samsung Galaxy Note 3 Neo ", "Samsung Galaxy Note 3 Neo Duos ", "Samsung Galaxy Note 8.0 N5100 ", "Samsung Galaxy Note 8.0 N5110 ", "Samsung Galaxy Note I717 ", "Samsung Galaxy Note II N7100 ", "Samsung Galaxy Note LTE 10.1 N8020 ", "Samsung Galaxy NotePro 12.2 ", "Samsung Galaxy NotePRO 12.2 3G ", "Samsung Galaxy NotePro 12.2 LTE ", "Samsung Galaxy Pocket Duos S5302 ",
                "Samsung Galaxy Pocket Neo S5310 ", "Samsung Galaxy Pocket plus S5301 ", "Samsung Galaxy Pocket S5300 ", "Samsung Galaxy Pop Plus S5570i ", "Samsung Galaxy Premier I9260 ", "Samsung Galaxy Pro B7510 ", "Samsung Galaxy Q ", "Samsung Galaxy Round ", "Samsung Galaxy Rugby Pro I547 ", "Samsung Galaxy S 4G ", "Samsung Galaxy S Blaze 4G ", "Samsung Galaxy S Duos 2 S7582 ", "Samsung Galaxy S Duos S7562 ", "Samsung Galaxy S II 4G ", "Samsung Galaxy S II HD LTE ", "Samsung Galaxy S II LTE",
                "Samsung Galaxy S II Skyrocket HD ", "Samsung Galaxy S II Skyrocket i727 ", "Samsung Galaxy S Relay 4G T699 ", "Samsung Galaxy S WiFi 5.0 ", "Samsung Galaxy S4 zoom ", "Samsung Galaxy S5 ", "Samsung Galaxy S5 G9009D ", "Samsung Galaxy S5 octa core ", "Samsung Galaxy Star Pro S7260 ", "Samsung Galaxy Star S5280 ", "Samsung Galaxy Star Trios S5283 ", "Samsung Galaxy Stratosphere II I415 ", "Samsung Galaxy Tab 10.1 P7510 ", "Samsung Galaxy Tab 2 10.1 P5100 ", "Samsung Galaxy Tab 2 10.1 P5110 ", "Samsung Galaxy Tab 2 7.0 P3100 ",
                "Samsung Galaxy Tab 2 7.0 P3110 ", "Samsung Galaxy Tab 3 10.1 P5200 ", "Samsung Galaxy Tab 3 10.1 P5210 ", "Samsung Galaxy Tab 3 10.1 P5220 ", "Samsung Galaxy Tab 3 7.0 P3200 ", "Samsung Galaxy Tab 3 7.0 P3210 ", "Samsung Galaxy Tab 3 8.0 ", "Samsung Galaxy Tab 3 Lite 7.0 ", "Samsung Galaxy Tab 3 Lite 7.0 3G ", "Samsung Galaxy Tab 4 10.1 ", "Samsung Galaxy Tab 4 10.1 3G ", "Samsung Galaxy Tab 4 10.1 LTE ", "Samsung Galaxy Tab 4 7.0 ", "Samsung Galaxy Tab 4 7.0 3G ", "Samsung Galaxy Tab 4 7.0 LTE ", "Samsung Galaxy Tab 4 8.0 ",
                "Samsung Galaxy Tab 4 8.0 3G ", "Samsung Galaxy Tab 4 8.0 LTE ", "Samsung Galaxy Tab 8.9 LTE ", "Samsung Galaxy Tab 8.9 P7300 ", "Samsung Galaxy Tab 8.9 P7310 ", "Samsung Galaxy Tab S 10.5 ", "Samsung Galaxy Tab S 10.5 LTE ", "Samsung Galaxy Tab S 8.4 ", "Samsung Galaxy Tab S 8.4 LTE ", "Samsung Galaxy TabPRO 10.1 ", "Samsung Galaxy TabPro 10.1 LTE ", "Samsung Galaxy TabPro 12.2 ", "Samsung Galaxy TabPRO 12.2 3G ", "Samsung Galaxy TabPro 12.2 LTE ", "Samsung Galaxy TabPRO 8.4 ", "Samsung Galaxy TabPro 8.4 3G/LTE ",
                "Samsung Galaxy Trend II Duos S7572 ", "Samsung Galaxy Victory 4G LTE L300 ", "Samsung Galaxy W I8150 ", "Samsung Galaxy Win I8552 ", "Samsung Galaxy Win Pro G3812 ", "Samsung Galaxy Xcover ", "Samsung Galaxy Y Duos S6102 ", "Samsung Galaxy Y Plus S5303 ", "Samsung Galaxy Y Pro B5510 ", "Samsung Galaxy Y Pro Duos B5512 ", "Samsung Galaxy Y S5360 ", "Samsung Galaxy Young S6310 ", "Samsung Google Nexus 10 ", "Samsung Google Nexus S ", "Samsung Google Nexus S I9020A ", "Samsung Google Nexus S I9023 ",
                "Samsung Gravity SMART", "Samsung Gravity TXT T379 ", "Samsung Guru E1081T ", "Samsung i200 ", "Samsung i250 ", "Samsung i300 ", "Samsung i300x ", "Samsung i310 ", "Samsung i320 ", "Samsung i350 Intrepid ", "Samsung i400 ", "Samsung i450 ", "Samsung i500 ", "Samsung i505 ", "Samsung i520 ", "Samsung i530 ",
                "Samsung i550 ", "Samsung I5500 Galaxy 5", "Samsung i560 ", "Samsung I5700 Galaxy Spica ", "Samsung I5800 Galaxy 3", "Samsung I5801 Galaxy Apollo ", "Samsung i600 ", "Samsung i607 BlackJack ", "Samsung i617 BlackJack II ", "Samsung i620 ", "Samsung I6210 ", "Samsung I6220 Star TV ", "Samsung i637 Jack ", "Samsung i640 ", "Samsung I6500U Galaxy", "Samsung i700 ",
                "Samsung i710 ", "Samsung i7110 ", "Samsung i740 ", "Samsung i7410 ", "Samsung i750 ", "Samsung I7500 Galaxy ", "Samsung i770 Saga ", "Samsung i780 ", "Samsung I8000 Omnia II", "Samsung I8190 Galaxy S III mini ", "Samsung I8200 Galaxy S III mini VE ", "Samsung i8510 INNOV8 ", "Samsung I8520 Galaxy Beam ", "Samsung I8700 Omnia 7 ", "Samsung i8910 Omnia HD ", "Samsung i897 Captivate ",
                "Samsung i900 Omnia ", "Samsung I9000 Galaxy S", "Samsung I9001 Galaxy S Plus ", "Samsung I9003 Galaxy SL ", "Samsung I9010 Galaxy S Giorgio Armani ", "Samsung i907 Epix ", "Samsung I9070 Galaxy S Advance ", "Samsung I909 Galaxy S ", "Samsung I9100 Galaxy S II ", "Samsung I9100G Galaxy S II ", "Samsung I9103 Galaxy R ", "Samsung I9105 Galaxy S II Plus ", "Samsung I9190 Galaxy S4 mini ", "Samsung I9230 Galaxy Golden ", "Samsung i927 Captivate Glide ", "Samsung I929 Galaxy S II Duos ",
                "Samsung I9295 Galaxy S4 Active ", "Samsung I9300 Galaxy S III ", "Samsung I9300I Galaxy S3 Neo ", "Samsung I9301I Galaxy S3 Neo ", "Samsung I9305 Galaxy S III ", "Samsung I9500 Galaxy S4 ", "Samsung I9502 Galaxy S4 ", "Samsung I9505 Galaxy S4 ", "Samsung I9506 Galaxy S4 ", "Samsung i997 Infuse 4G ", "Samsung Impact ", "Samsung Impact b ", "Samsung Impact sf ", "Samsung J150 ", "Samsung J165 ", "Samsung J200 ",
                "Samsung J210 ", "Samsung J400 ", "Samsung J600 ", "Samsung J610 ", "Samsung J630 ", "Samsung J700 ", "Samsung J750 ", "Samsung J800 Luxe ", "Samsung L170 ", "Samsung L310 ", "Samsung L320 ", "Samsung L600 ", "Samsung L700 ", "Samsung L760 ", "Samsung L770 ", "Samsung L810v Steel ",
                "Samsung L870 ", "Samsung M100 ", "Samsung M110 ", "Samsung M110S Galaxy S ", "Samsung M130 ", "Samsung M130K Galaxy K ", "Samsung M140 ", "Samsung M150 ", "Samsung M190 Galaxy S Hoppin ", "Samsung M200 ", "Samsung M210S Wave2 ", "Samsung M2310 ", "Samsung M2510 ", "Samsung M2520 Beat Techno ", "Samsung M2710 Beat Twist ", "Samsung M300 ",
                "Samsung M310 ", "Samsung M3200 Beat s ", "Samsung M3310 ", "Samsung M3310L ", "Samsung M3510 Beat ", "Samsung M3510 Beat b ", "Samsung M3710 Corby Beat ", "Samsung M5650 Lindy ", "Samsung M600 ", "Samsung M610 ", "Samsung M620 ", "Samsung M6710 Beat DISC ", "Samsung M715 T*OMNIA II ", "Samsung M7500 Emporio Armani ", "Samsung M7600 Beat DJ", "Samsung M8800 Pixon ",
                "Samsung M8910 Pixon12", "Samsung Metro TV ", "Samsung N100 ", "Samsung N105 ", "Samsung N300 ", "Samsung N400 ", "Samsung N500 ", "Samsung N620 ", "Samsung Omnia M ", "Samsung Omnia W I8350 ", "Samsung P100 ", "Samsung P1000 Galaxy Tab ", "Samsung P1010 Galaxy Tab Wi-Fi ", "Samsung P110 ", "Samsung P180 ", "Samsung P200 ",
                "Samsung P220 ", "Samsung P250 ", "Samsung P260 ", "Samsung P270 ", "Samsung P300 ", "Samsung P310 ", "Samsung P400 ", "Samsung P500 ", "Samsung P510 ", "Samsung P6200 Galaxy Tab 7.0 Plus ", "Samsung P6800 Galaxy Tab 7.7 ", "Samsung P705 ", "Samsung P710 ", "Samsung P7100 Galaxy Tab 10.1 ", "Samsung P730 ", "Samsung P7500 Galaxy Tab 10.1 3G ",
                "Samsung P850 ", "Samsung P860 ", "Samsung P900 ", "Samsung P910 ", "Samsung P920 ", "Samsung P930 ", "Samsung P940 ", "Samsung P960 ", "Samsung Propel Pro ", "Samsung Q100 ", "Samsung Q105 ", "Samsung Q200 ", "Samsung Q300 ", "Samsung R200 ", "Samsung R210 ", "Samsung R220 ",
                "Samsung Rex 60 C3312 ", "Samsung Rex 70 S3802 ", "Samsung Rex 80 S5222 ", "Samsung Rex 90 S5292 ", "Samsung S100 ", "Samsung S200 ", "Samsung S300 ", "Samsung S3030 Tobi ", "Samsung S3100 ", "Samsung S3110 ", "Samsung S3310 ", "Samsung S3370 ", "Samsung S342i ", "Samsung S3500 ", "Samsung S3550 Shark 3 ", "Samsung S3600 ",
                "Samsung S3650 Corby ", "Samsung S3650W Corby", "Samsung S3770 ", "Samsung S3850 Corby II", "Samsung S400i ", "Samsung S401i ", "Samsung S410i ", "Samsung S500 ", "Samsung S500i ", "Samsung S501i ", "Samsung S5050 ", "Samsung S5150 Diva folder ", "Samsung S5200 ", "Samsung S5230 Star ", "Samsung S5230W Star WiFi ", "Samsung S5233T ",
                "Samsung S5250 Wave 525 ", "Samsung S5260 Star II ", "Samsung S5330 Wave 533 ", "Samsung S5350 Shark ", "Samsung S5500 Eco ", "Samsung S5510 ", "Samsung S5530 ", "Samsung S5550 Shark 2 ", "Samsung S5560 Marvel ", "Samsung S5600 ", "Samsung S5600 Preston ", "Samsung S5600v Blade ", "Samsung S5610 ", "Samsung S5620 Monte ", "Samsung S5630C ", "Samsung S5750 Wave575 ",
                "Samsung S5780 Wave 578 ", "Samsung S6700 ", "Samsung S7070 Diva ", "Samsung S720i ", "Samsung S7220 Ultra b ", "Samsung S7230E-S7233 Wave 723 ", "Samsung S730i ", "Samsung S7330 ", "Samsung S7350 Ultra s ", "Samsung S7550 Blue Earth ", "Samsung S7710 Galaxy Xcover 2 ", "Samsung S8000 Jet ", "Samsung S8300 UltraTOUCH ", "Samsung S8500 Wave ", "Samsung S8530 Wave II", "Samsung S8600 Wave 3 ",
                "Samsung S9110 ", "Samsung S9402 Ego ", "Samsung SCH-B100 ", "Samsung SCH-W699 ", "Samsung Serenata ", "Samsung Serene ", "Samsung SGH-2100 ", "Samsung SGH-2200 ", "Samsung SGH-2400 ", "Samsung SGH-250 ", "Samsung SGH-500 ", "Samsung SGH-600 ", "Samsung SGH-800 ", "Samsung SGH-810 ", "Samsung SPH-i325 Ace ", "Samsung Star 3 ",
                "Samsung Star 3 Duos S5222 ", "Samsung Star Deluxe Duos S5292 ", "Samsung Steel ", "Samsung T100 ", "Samsung T109 ", "Samsung T119 ", "Samsung T139 ", "Samsung T200 ", "Samsung T219 ", "Samsung T229 ", "Samsung T249 ", "Samsung T339 ", "Samsung T349 ", "Samsung T369 ", "Samsung T400 ", "Samsung T401G ",
                "Samsung T409 ", "Samsung T429 ", "Samsung T439 ", "Samsung T459 Gravity ", "Samsung T469 Gravity 2", "Samsung T479 Gravity 3", "Samsung T500 ", "Samsung T509 ", "Samsung T539 Beat ", "Samsung T559 Comeback ", "Samsung T629 ", "Samsung T639 ", "Samsung T659 Scarlet ", "Samsung T669 Gravity T", "Samsung T700 ", "Samsung T729 Blast ",
                "Samsung T739 Katalyst ", "Samsung T749 Highlight ", "Samsung T819 ", "Samsung T919 Behold ", "Samsung T929 Memoir ", "Samsung T939 Behold 2 ", "Samsung U100 ", "Samsung U300 ", "Samsung U600 ", "Samsung U700 ", "Samsung U800 Soul b ", "Samsung U810 Renown ", "Samsung U900 Soul ", "Samsung V100 ", "Samsung V200 ", "Samsung V820L ",
                "Samsung Vibrant ", "Samsung Vodafone 360 H1 ", "Samsung Vodafone 360 M1 ", "Samsung W169 Duos ", "Samsung W259 Duos ", "Samsung W299 Duos ", "Samsung W850 ", "Samsung W880 AMOLED 12M ", "Samsung W960 AMOLED 3D ", "Samsung W9705 ", "Samsung Watch Phone ", "Samsung Wave M S7250", "Samsung Wave Y S5380 ", "Samsung X100 ", "Samsung X120 ", "Samsung X140 ",
                "Samsung X150 ", "Samsung X160 ", "Samsung X200 ", "Samsung X210 ", "Samsung X300 ", "Samsung X400 ", "Samsung X410 ", "Samsung X430 ", "Samsung X450 ", "Samsung X460 ", "Samsung X480 ", "Samsung X490 ", "Samsung X500 ", "Samsung X510 ", "Samsung X520 ", "Samsung X530 ",
                "Samsung X540 ", "Samsung X550 ", "Samsung X600 ", "Samsung X610 ", "Samsung X620 ", "Samsung X630 ", "Samsung X640 ", "Samsung X650 ", "Samsung X660 ", "Samsung X670 ", "Samsung X680 ", "Samsung X700 ", "Samsung X800 ", "Samsung X810 ", "Samsung X820 ", "Samsung X830 ",
                "Samsung X900 ", "Samsung X910 ", "Samsung Xcover 271 ", "Samsung Z ", "Samsung Z100 ", "Samsung Z105 ", "Samsung Z107 ", "Samsung Z110 ", "Samsung Z130 ", "Samsung Z140 ", "Samsung Z150 ", "Samsung Z170 ", "Samsung Z230 ", "Samsung Z240 ", "Samsung Z300 ", "Samsung Z310 ",
                "Samsung Z320i ", "Samsung Z330 ", "Samsung Z350 ", "Samsung Z360 ", "Samsung Z370 ", "Samsung Z400 ", "Samsung Z500 ", "Samsung Z510 ", "Samsung Z520 ", "Samsung Z540 ", "Samsung Z550 ", "Samsung Z560 ", "Samsung Z600 ", "Samsung Z620 ", "Samsung Z630 ", "Samsung Z650i ",
                "Samsung Z700 ", "Samsung Z710 ", "Samsung Z720 ", "Samsung ZV10 ", "Samsung ZV30 ", "Samsung ZV40 ", "Samsung ZV50 ", "Samsung ZV60", "HTC ", "HTC 7 Mozart ", "HTC 7 Pro ", "HTC 7 Surround ", "HTC 8XT ", "HTC Advantage X7500 ", "HTC Advantage X7510 ", "HTC Amaze 4G ",
                "HTC Aria ", "HTC Butterfly ", "HTC Butterfly S ", "HTC ChaCha ", "HTC Desire ", "HTC Desire 200 ", "HTC Desire 210 dual sim ", "HTC Desire 300 ", "HTC Desire 310 ", "HTC Desire 400 dual sim ", "HTC Desire 500 ", "HTC Desire 501 ", "HTC Desire 501 dual sim ", "HTC Desire 516 ", "HTC Desire 600 dual sim ", "HTC Desire 601 ",
                "HTC Desire 601 dual sim ", "HTC Desire 610 ", "HTC Desire 616 ", "HTC Desire 700 dual sim ", "HTC Desire 816 ", "HTC Desire C ", "HTC Desire HD ", "HTC Desire S ", "HTC Desire SV ", "HTC Desire U ", "HTC Desire V ", "HTC Desire VC ", "HTC Desire VT ", "HTC Desire X ", "HTC Desire Z ", "HTC Dream ",
                "HTC DROID DNA ", "HTC DROID ERIS ", "HTC Droid Incredible ", "HTC EVO 3D ", "HTC Evo 4G ", "HTC EVO Design 4G ", "HTC Explorer ", "HTC Flyer ", "HTC Freestyle ", "HTC G1 ", "HTC Google Nexus One ", "HTC Gratia ", "HTC HD mini ", "HTC HD2 ", "HTC HD7 ", "HTC HD7S ",
                "HTC Hero ", "HTC Imagio ", "HTC Incredible S ", "HTC Inspire 4G ", "HTC J ", "HTC Jetstream ", "HTC Legend ", "HTC Magic ", "HTC MAX 4G ", "HTC Merge ", "HTC MTeoR ", "HTC One ", "HTC One Dual Sim ", "HTC One E8 ", "HTC One M8 ", "HTC One Max ",
                "HTC One Mini ", "HTC One mini 2 ", "HTC One S ", "HTC One SV ", "HTC One V ", "HTC One VX ", "HTC One X ", "HTC One X+ ", "HTC One XL ", "HTC Ozone ", "HTC P3300 ", "HTC P3350 ", "HTC P3400 ", "HTC P3470 ", "HTC P3600 ", "HTC P3600i ",
                "HTC P4350 ", "HTC P6300 ", "HTC P6500 ", "HTC Panache ", "HTC Pure ", "HTC Radar ", "HTC Rhyme ", "HTC S310 ", "HTC S620 ", "HTC S630 ", "HTC S710 ", "HTC S730 ", "HTC S740 ", "HTC Salsa ", "HTC Sensation ", "HTC Sensation 4G ",
                "HTC Sensation XE ", "HTC Sensation XL ", "HTC Shift ", "HTC Smart ", "HTC Snap ", "HTC Status ", "HTC Tattoo ", "HTC Tilt2 ", "HTC Titan ", "HTC Titan II ", "HTC Touch ", "HTC Touch 3G ", "HTC Touch Cruise ", "HTC Touch Cruise 09 ", "HTC Touch Diamond ", "HTC Touch Diamond2 ",
                "HTC Touch Dual ", "HTC Touch HD ", "HTC Touch HD T8285 ", "HTC Touch Pro ", "HTC Touch Pro2 ", "HTC Touch Viva ", "HTC Touch2 ", "HTC Trophy ", "HTC TyTN ", "HTC TyTN II ", "HTC Velocity 4G ", "HTC Vivid ", "HTC Wildfire ", "HTC Wildfire S ", "HTC Windows Phone 8S ", "HTC Windows Phone 8X ",
                "Sony ", "Sony CMD CD5 ", "Sony CMD J5 ", "Sony CMD J6 ", "Sony CMD J7 ", "Sony CMD J70 ", "Sony CMD MZ5 ", "Sony CMD Z1 ", "Sony CMD Z1 plus ", "Sony CMD Z5 ", "Sony CMD Z7 ", "Sony CM-DX 1000 ", "Sony CM-DX 2000 ", "Sony Tablet P ", "Sony Tablet P 3G ", "Sony Tablet S ",
                "Sony Tablet S 3G ", "Sony Xperia acro S ", "Sony Xperia C ", "Sony Xperia E ", "Sony Xperia E dual ", "Sony Xperia E1 ", "Sony Xperia E1 dual ", "Sony Xperia go ", "Sony Xperia ion HSPA ", "Sony Xperia ion LTE ", "Sony Xperia J ", "Sony Xperia L ", "Sony Xperia M ", "Sony Xperia M2 ", "Sony Xperia M2 dual ", "Sony Xperia miro ",
                "Sony Xperia neo L ", "Sony Xperia P ", "Sony Xperia S ", "Sony Xperia SL ", "Sony Xperia sola ", "Sony Xperia SP ", "Sony Xperia T ", "Sony Xperia T2 Ultra ", "Sony Xperia T2 Ultra dual ", "Sony Xperia T3 ", "Sony Xperia Tablet S ", "Sony Xperia Tablet S 3G ", "Sony Xperia Tablet Z LTE", "Sony Xperia Tablet Z Wi-Fi ", "Sony Xperia tipo ", "Sony Xperia tipo dual ",
                "Sony Xperia TX ", "Sony Xperia U ", "Sony Xperia V ", "Sony Xperia Z ", "Sony Xperia Z Ultra ", "Sony Xperia Z1 ", "Sony Xperia Z1 Compact", "Sony Xperia Z1s ", "Sony Xperia Z2 ", "Sony Xperia Z2 tablet ", "Sony Xperia ZL ", "Sony Xperia ZR ", "Sony Ericsson", "LG ", "LG G Flex ", "LG G Pad 10.1 ",
                "LG G Pad 7.0 ", "LG G Pad 8.0 ", "LG G Pad 8.3 ", "LG G Pro 2 ", "LG G Pro Lite ", "LG G Pro Lite Dual ", "LG G1500 ", "LG G1600 ", "LG G1610 ", "LG G1700 ", "LG G1800 ", "LG G2 ", "LG G2 mini ", "LG G2 mini LTE ", "LG G2 mini LTE Tegra ", "LG G2x ",
                "LG G3 ", "LG G3000 ", "LG G3100 ", "LG G5200 ", "LG G5300 ", "LG G5310 ", "LG G5400 ", "LG G5500 ", "LG G7000 ", "LG G7020 ", "LG G7030 ", "LG G7050 ", "LG G7070 ", "LG G7100 ", "LG G7120 ", "LG G7200 ",
                "LG G8000 ", "LG GB102 ", "LG GB106 ", "LG GB109 ", "LG GB110 ", "LG GB125 ", "LG GB130 ", "LG GB160 ", "LG GB170 ", "LG GB190 ", "LG GB210 ", "LG GB220 ", "LG GB230 Julia ", "LG GB250 ", "LG GB270 ", "LG GB280 ",
                "LG GC900 Viewty Smart ", "LG GD310 ", "LG GD330 ", "LG GD350 ", "LG GD510 Pop ", "LG GD550 Pure ", "LG GD580 Lollipop ", "LG GD710 Shine II ", "LG GD880 Mini ", "LG GD900 Crystal ", "LG GD910 ", "LG GM200 Brio ", "LG GM210 ", "LG GM310 ", "LG GM360 Viewty Snap ", "LG GM650s ",
                "LG GM730 Eigen ", "LG GM750 ", "LG GS106 ", "LG GS107 ", "LG GS155 ", "LG GS190 ", "LG GS200 ", "LG GS290 Cookie Fresh ", "LG GS390 Prime ", "LG GS500 Cookie Plus ", "LG GT365 Neon ", "LG GT400 Viewty Smile ", "LG GT405 ", "LG GT500 Puccini ", "LG GT505 ", "LG GT540 Optimus ",
                "LG GT550 Encore ", "LG GT950 Arena ", "LG GU200 ", "LG GU230 Dimsun ", "LG GU280 Popcorn ", "LG GU292 ", "LG GW300 ", "LG GW305 ", "LG GW370 Rumour Plus ", "LG GW520 ", "LG GW550 ", "LG GW620 ", "LG GW820 eXpo ", "LG GW880 ", "LG GW910 ", "LG GW990 ",
                "LG GX200 ", "LG GX300 ", "LG GX500 ", "LG L40 ", "LG L5100 ", "LG L600v ", "LG L65 Dual D285 ", "LG L70 ", "LG L80 Dual ", "LG L90 ", "LG L90 Dual ", "LG LG 510w ", "LG Nexus 4 E960 ", "LG Nexus 5 ", "LG Nitro HD ", "LG Optimus 2X ",
                "LG Optimus 3D Max P720 ", "LG Optimus 3D P920 ", "LG Optimus 4G LTE ", "LG Optimus 4X HD P880 ", "LG Optimus Big LU6800 ", "LG Optimus Black P970 ", "LG Optimus Chat C550 ", "LG Optimus Chic E720 ", "LG Optimus F5 P875 ", "LG Optimus F7 ", "LG Optimus G E970 ", "LG Optimus G E975 ", "LG Optimus G LS970 ", "LG Optimus G Pro E985 ", "LG Optimus Hub ", "LG Optimus L1 II Dual E420 ",
                "LG Optimus L1 II E410 ", "LG Optimus L1 II Tri E475 ", "LG Optimus L3 E400 ", "LG Optimus L3 E405 ", "LG Optimus L3 II Dual E435 ", "LG Optimus L3 II E430 ", "LG Optimus L4 II Dual E445 ", "LG Optimus L4 II E440 ", "LG Optimus L5 Dual E615", "LG Optimus L5 E610 ", "LG Optimus L5 II Dual E455 ", "LG Optimus L5 II E460 ", "LG Optimus L7 II Dual P715 ", "LG Optimus L7 II P710 ", "LG Optimus L7 P700 ", "LG Optimus L9 II ",
                "LG Optimus L9 P760 ", "LG Optimus L9 P769 ", "LG Optimus Mach LU3000 ", "LG Optimus Me P350 ", "LG Optimus Net ", "LG Optimus Net Dual ", "LG Optimus One P500 ", "LG Optimus Pad ", "LG Optimus Pad LTE ", "LG Optimus Pro C660 ", "LG Optimus Q ", "LG Optimus Sol E730 ", "LG Optimus T ", "LG Optimus TrueHD LTE P936 ", "LG Optimus Vu ", "LG Optimus Vu II ",
                "LG Optimus White ", "LG Optimus Z ", "LG P520 ", "LG P525 ", "LG P7200 ", "LG Phoenix ", "LG Prada 3.0 ", "LG Quantum ", "LG S310 ", "LG S365 ", "LG S367 ", "LG S5000 ", "LG S5100 ", "LG S5200 ", "LG S5300 ", "LG Scarlet II TV ",
                "LG SU420 Cafe ", "LG SU920 ", "LG T315 ", "LG T370 Cookie Smart ", "LG T375 Cookie Smart ", "LG T385 ", "LG T505 ", "LG T5100 ", "LG T515 Cookie Duo ", "LG Thrill 4G ", "LG Thrive ", "LG Town C300 ", "LG Town GT350 ", "LG Trax CU575 ", "LG Tri Chip C333 ", "LG U300 ",
                "LG U310 ", "LG U370 ", "LG U400 ", "LG U8100 ", "LG U8110 ", "LG U8120 ", "LG U8138 ", "LG U8150 ", "LG U8180 ", "LG U8200 ", "LG U8210 ", "LG U8290 ", "LG U830 ", "LG U8330 ", "LG U8360 ", "LG U8380 ",
                "LG U8550 ", "LG U880 ", "LG U890 ", "LG U900 ", "LG U960 ", "LG V9000 ", "LG Vu 3 ", "LG Vu Plus ", "LG W3000 ", "LG W5200 ", "LG W7000 ", "LG W7020 ", "LG Wink 3G T320 ", "LG Wink Plus GT350i ", "LG Wink Style T310 ", "LG X335 ",
                "LG X350 ", "LG Xenon GR500 ", "LG Xpression C395 ", "Motorola ", "Huawei ", "Huawei Ascend D quad ", "Huawei Ascend D quad XL ", "Huawei Ascend D1 ", "Huawei Ascend D1 XL U9500E ", "Huawei Ascend D2 ", "Huawei Ascend G300 ", "Huawei Ascend G302D ", "Huawei Ascend G312 ", "Huawei Ascend G330 ", "Huawei Ascend G330D U8825D ", "Huawei Ascend G500 ",
                "Huawei Ascend G510 U8951 ", "Huawei Ascend G525 ", "Huawei Ascend G526 ", "Huawei Ascend G6 ", "Huawei Ascend G6 4G ", "Huawei Ascend G600 ", "Huawei Ascend G615 ", "Huawei Ascend G700 ", "Huawei Ascend G730 ", "Huawei Ascend G740 ", "Huawei Ascend Mate ", "Huawei Ascend Mate 2 4G ", "Huawei Ascend P1 ", "Huawei Ascend P1 S ", "Huawei Ascend P1 XL U9200E ", "Huawei Ascend P2 ",
                "Huawei Ascend P6 ", "Huawei Ascend P6 S ", "Huawei Ascend P7 ", "Huawei Ascend W1 ", "Huawei Ascend W2 ", "Huawei Ascend Y100 ", "Huawei Ascend Y200 ", "Huawei Ascend Y201 Pro", "Huawei Ascend Y210D ", "Huawei Ascend Y220 ", "Huawei Ascend Y300 ", "Huawei Ascend Y300D ", "Huawei Ascend Y320 ", "Huawei Ascend Y511 ", "Huawei Ascend Y530 ", "Huawei Ascend Y600 ",
                "Huawei G5000 ", "Huawei G5500 ", "Huawei G5510 ", "Huawei G5520 ", "Huawei G610 ", "Huawei G6150 ", "Huawei G6310 ", "Huawei G6600 Passport ", "Huawei G6608 ", "Huawei G6609 ", "Huawei G6620 ", "Huawei G6800 ", "Huawei G7002 ", "Huawei G7005 ", "Huawei G7010 ", "Huawei G7206 ",
                "Huawei G7300 ", "Huawei Honor ", "Huawei Honor 2 ", "Huawei Honor 3 ", "Huawei Honor 3C ", "Huawei Honor 3X ", "Huawei Honor 3X Pro ", "Huawei Honor 6 ", "Huawei IDEOS S7 ", "Huawei IDEOS S7 Slim ", "GLX ", "GLX G1   ", "GLX G2 ", "GLX G3 ", "GLX G4 ", "GLX G5 ",
                "GLX Jet Tablet ", "GLX K4 ", "GLX Luster ", "GLX M3 ", "GLX M5 ", "GLX mini ", "GLX Mira ", "GLX PC700 ", "GLX Sky ", "GLX Sky Dual-core ", "GLX Snowy ", "GLX Snowy Dual-core ", "GLX Spider ", "GLX X1 ", "GLX X2 ", "Alcatel ",
                "Alcatel One Touch Fire ", "Alcatel One Touch Hero ", "Alcatel One Touch Idol ", "Alcatel One Touch Idol Alpha ", "Alcatel One Touch Idol Mini ", "Alcatel One Touch Idol S", "Alcatel One Touch Idol Ultra ", "Alcatel One Touch Idol X", "Alcatel One Touch M Pop", "Alcatel One Touch Net ", "Alcatel One Touch Pixi ", "Alcatel One Touch S Pop", "Alcatel One Touch Scribe HD ", "Alcatel One Touch Scribe X ", "Alcatel One Touch Snap ", "Alcatel One Touch Snap LTE ",
                "Alcatel One Touch Star ", "Alcatel One Touch T Pop", "Alcatel One Touch X Pop", "Apple ", "Apple iPad 2 Wi-Fi + 3G ", "Apple iPad 3 Wi-Fi ", "Apple iPad 3 Wi-Fi + 4G ", "Apple iPad 4 Wi-Fi ", "Apple iPad 4 Wi-Fi + Cellular ", "Apple iPad Air ", "Apple iPad mini 2 ", "Apple iPad mini Wi-Fi ", "Apple iPad mini Wi-Fi + Cellular ", "Apple iPad Wi-Fi ", "Apple iPad Wi-Fi + 3G ", "Apple iPhone ",
                "Apple iPhone 3G ", "Apple iPhone 3GS ", "Apple iPhone 4 ", "Apple iPhone 4 CDMA ", "Apple iPhone 4S ", "Apple iPhone 5 ", "Apple iPhone 5c ", "Apple iPhone 5s", "BlackBerry ", "Asus ", "DIMO "
            });
            this.txt_MobType.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_MobType.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_MobType.BackColor = SystemColors.Window;
            this.txt_MobType.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_MobType.Location = new Point(0x131, 0x1d);
            this.txt_MobType.Name = "txt_MobType";
            this.txt_MobType.RightToLeft = RightToLeft.No;
            this.txt_MobType.Size = new Size(0xf5, 0x1c);
            this.txt_MobType.TabIndex = 1;
            this.txt_MobType.Enter += new EventHandler(this.txt_MobType_Enter);
            this.txt_Time.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Time.Location = new Point(10, 13);
            this.txt_Time.Name = "txt_Time";
            this.txt_Time.ReadOnly = true;
            this.txt_Time.Size = new Size(0x5e, 0x1c);
            this.txt_Time.TabIndex = 5;
            this.txt_Time.TabStop = false;
            this.txt_Time.TextAlign = HorizontalAlignment.Center;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(0xa1, 13);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.ReadOnly = true;
            this.txt_Date.Size = new Size(0x5d, 0x1c);
            this.txt_Date.TabIndex = 4;
            this.txt_Date.TabStop = false;
            this.txt_Date.TextAlign = HorizontalAlignment.Center;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x68, 0x11);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x2d, 0x15);
            this.label3.TabIndex = 4;
            this.label3.Text = "ساعت:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xfd, 0x11);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x27, 0x15);
            this.label2.TabIndex = 3;
            this.label2.Text = "تاریخ:";
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x1a7, 0x10);
            this.label1.Name = "label1";
            this.label1.Size = new Size(50, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "مشتری:";
            this.savelabel1.AutoSize = true;
            this.savelabel1.Location = new Point(0xb6, 0x16d);
            this.savelabel1.Name = "savelabel1";
            this.savelabel1.Size = new Size(0, 13);
            this.savelabel1.TabIndex = 3;
            this.savelabel2.AutoSize = true;
            this.savelabel2.Location = new Point(0x165, 0x16d);
            this.savelabel2.Name = "savelabel2";
            this.savelabel2.Size = new Size(0, 13);
            this.savelabel2.TabIndex = 4;
            this.savelabel3.AutoSize = true;
            this.savelabel3.Location = new Point(0x214, 0x16d);
            this.savelabel3.Name = "savelabel3";
            this.savelabel3.Size = new Size(0, 13);
            this.savelabel3.TabIndex = 5;
            this.txt_CtmName.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(0x12a, 13);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.ReadOnly = true;
            this.txt_CtmName.Size = new Size(0x7d, 0x1c);
            this.txt_CtmName.TabIndex = 8;
            this.txt_CtmName.TabStop = false;
            this.txt_CtmName.TextAlign = HorizontalAlignment.Center;
            this.txt_OrderID.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_OrderID.Location = new Point(0x1e2, 13);
            this.txt_OrderID.Name = "txt_OrderID";
            this.txt_OrderID.ReadOnly = true;
            this.txt_OrderID.Size = new Size(0x4b, 0x1c);
            this.txt_OrderID.TabIndex = 10;
            this.txt_OrderID.TabStop = false;
            this.txt_OrderID.TextAlign = HorizontalAlignment.Center;
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0x22f, 0x10);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x43, 0x15);
            this.label9.TabIndex = 9;
            this.label9.Text = "کد سفارش:";
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0xe1, 0xf2);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 8;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sbt.Location = new Point(0x13c, 0xf2);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x53, 0x1f);
            this.btn_Sbt.TabIndex = 7;
            this.btn_Sbt.Text = "ذخیره";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            base.AcceptButton = this.btn_Sbt;
            base.AutoScaleDimensions = new SizeF(7f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(640, 0x116);
            base.ControlBox = false;
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sbt);
            base.Controls.Add(this.txt_OrderID);
            base.Controls.Add(this.label9);
            base.Controls.Add(this.txt_CtmName);
            base.Controls.Add(this.savelabel3);
            base.Controls.Add(this.grpbox_Specification);
            base.Controls.Add(this.txt_Time);
            base.Controls.Add(this.savelabel2);
            base.Controls.Add(this.txt_Date);
            base.Controls.Add(this.savelabel1);
            base.Controls.Add(this.label3);
            base.Controls.Add(this.label2);
            base.Controls.Add(this.label1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_EditSefaresh";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ویرایش سفارش";
            base.Load += new EventHandler(this.Frm_EditSefaresh_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_EditSefaresh_KeyDown);
            this.grpbox_Specification.ResumeLayout(false);
            this.grpbox_Specification.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Sbt.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void txt_Access_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_MobType_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("en-us");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        public string DataAccessories
        {
            get
            {
                return this.txt_Access.Text;
            }
            set
            {
                this.txt_Access.Text = value;
            }
        }

        public string DataCtmName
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

        public string DataDate
        {
            get
            {
                return this.txt_Date.Text;
            }
            set
            {
                this.txt_Date.Text = value;
            }
        }

        public string DataDescription
        {
            get
            {
                return this.txt_Description.Text;
            }
            set
            {
                this.txt_Description.Text = value;
            }
        }

        public string DataId
        {
            get
            {
                return this.txt_OrderID.Text;
            }
            set
            {
                this.txt_OrderID.Text = value;
            }
        }

        public string DataMobSerial
        {
            get
            {
                return this.txt_MobSrl.Text;
            }
            set
            {
                this.txt_MobSrl.Text = value;
            }
        }

        public string DataMobtype
        {
            get
            {
                return this.txt_MobType.Text;
            }
            set
            {
                this.txt_MobType.Text = value;
            }
        }

        public string DataProblem
        {
            get
            {
                return this.txt_Problem.Text;
            }
            set
            {
                this.txt_Problem.Text = value;
            }
        }

        public string DataServices
        {
            get
            {
                return this.txt_Services.Text;
            }
            set
            {
                this.txt_Services.Text = value;
            }
        }

        public string DataTime
        {
            get
            {
                return this.txt_Time.Text;
            }
            set
            {
                this.txt_Time.Text = value;
            }
        }
    }
}

