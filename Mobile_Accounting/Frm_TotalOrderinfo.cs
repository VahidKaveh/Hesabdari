namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_TotalOrderinfo : Form
    {
        private RadButton btn_Enseraf;
        private TextBox eAprIgqElqB;
        private GroupBox groupBox1;
        private GroupBox grp_OrderInfo;
        private IContainer icontainer_0;
        private Label label1;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label18;
        private Label label19;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label lbl_Delivery;
        private GroupBox qeyrIpvFsIV;
        private TextBox sePrIyKpxri;
        private TextBox txt_Access;
        private TextBox txt_ccost;
        private TextBox txt_Component;
        private TextBox txt_Cost;
        private TextBox txt_CtmName;
        private TextBox txt_Ctmphone;
        private TextBox txt_Date;
        private TextBox txt_DeliveryDate;
        private TextBox txt_Description;
        private TextBox txt_hazineh;
        private TextBox txt_MobSerial;
        private TextBox txt_OrderID;
        private TextBox txt_pishpar;
        private TextBox txt_RprDate;
        private TextBox txt_RprmanName;
        private TextBox txt_Services;
        private TextBox txt_Time;

        public Frm_TotalOrderinfo()
        {
            Class16.AhRyqQNzr6TmT();
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_TotalOrderinfo_Load(object sender, EventArgs e)
        {
            if (this.lbl_Delivery.Text == "این سفارش به مشتری تحویل داده شده است")
            {
                this.lbl_Delivery.ForeColor = Color.Blue;
            }
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_TotalOrderinfo));
            this.grp_OrderInfo = new GroupBox();
            this.txt_pishpar = new TextBox();
            this.label16 = new Label();
            this.txt_Ctmphone = new TextBox();
            this.label15 = new Label();
            this.txt_Time = new TextBox();
            this.txt_Date = new TextBox();
            this.txt_Services = new TextBox();
            this.txt_Access = new TextBox();
            this.eAprIgqElqB = new TextBox();
            this.txt_MobSerial = new TextBox();
            this.sePrIyKpxri = new TextBox();
            this.txt_CtmName = new TextBox();
            this.txt_OrderID = new TextBox();
            this.label9 = new Label();
            this.label8 = new Label();
            this.label7 = new Label();
            this.label6 = new Label();
            this.label5 = new Label();
            this.label4 = new Label();
            this.label3 = new Label();
            this.label2 = new Label();
            this.label1 = new Label();
            this.label10 = new Label();
            this.groupBox1 = new GroupBox();
            this.txt_hazineh = new TextBox();
            this.label18 = new Label();
            this.txt_ccost = new TextBox();
            this.label17 = new Label();
            this.txt_Component = new TextBox();
            this.txt_RprDate = new TextBox();
            this.txt_Description = new TextBox();
            this.txt_Cost = new TextBox();
            this.txt_RprmanName = new TextBox();
            this.label11 = new Label();
            this.label12 = new Label();
            this.label14 = new Label();
            this.label13 = new Label();
            this.qeyrIpvFsIV = new GroupBox();
            this.txt_DeliveryDate = new TextBox();
            this.lbl_Delivery = new Label();
            this.label19 = new Label();
            this.btn_Enseraf = new RadButton();
            this.grp_OrderInfo.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.qeyrIpvFsIV.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            base.SuspendLayout();
            this.grp_OrderInfo.Controls.Add(this.txt_pishpar);
            this.grp_OrderInfo.Controls.Add(this.label16);
            this.grp_OrderInfo.Controls.Add(this.txt_Ctmphone);
            this.grp_OrderInfo.Controls.Add(this.label15);
            this.grp_OrderInfo.Controls.Add(this.txt_Time);
            this.grp_OrderInfo.Controls.Add(this.txt_Date);
            this.grp_OrderInfo.Controls.Add(this.txt_Services);
            this.grp_OrderInfo.Controls.Add(this.txt_Access);
            this.grp_OrderInfo.Controls.Add(this.eAprIgqElqB);
            this.grp_OrderInfo.Controls.Add(this.txt_MobSerial);
            this.grp_OrderInfo.Controls.Add(this.sePrIyKpxri);
            this.grp_OrderInfo.Controls.Add(this.txt_CtmName);
            this.grp_OrderInfo.Controls.Add(this.txt_OrderID);
            this.grp_OrderInfo.Controls.Add(this.label9);
            this.grp_OrderInfo.Controls.Add(this.label8);
            this.grp_OrderInfo.Controls.Add(this.label7);
            this.grp_OrderInfo.Controls.Add(this.label6);
            this.grp_OrderInfo.Controls.Add(this.label5);
            this.grp_OrderInfo.Controls.Add(this.label4);
            this.grp_OrderInfo.Controls.Add(this.label3);
            this.grp_OrderInfo.Controls.Add(this.label2);
            this.grp_OrderInfo.Controls.Add(this.label1);
            this.grp_OrderInfo.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grp_OrderInfo.Location = new Point(4, 5);
            this.grp_OrderInfo.Name = "grp_OrderInfo";
            this.grp_OrderInfo.Size = new Size(820, 0xc4);
            this.grp_OrderInfo.TabIndex = 2;
            this.grp_OrderInfo.TabStop = false;
            this.grp_OrderInfo.Text = "مشخصات";
            this.txt_pishpar.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_pishpar.Location = new Point(0x10d, 0x9a);
            this.txt_pishpar.Name = "txt_pishpar";
            this.txt_pishpar.ReadOnly = true;
            this.txt_pishpar.Size = new Size(0xa6, 0x1d);
            this.txt_pishpar.TabIndex = 0x15;
            this.txt_pishpar.TabStop = false;
            this.txt_pishpar.TextAlign = HorizontalAlignment.Center;
            this.txt_pishpar.TextChanged += new EventHandler(this.txt_pishpar_TextChanged);
            this.label16.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label16.Location = new Point(0x1b4, 0x9d);
            this.label16.Name = "label16";
            this.label16.Size = new Size(0x4d, 0x15);
            this.label16.TabIndex = 20;
            this.label16.Text = "پیش پرداخت:";
            this.txt_Ctmphone.BackColor = Color.MistyRose;
            this.txt_Ctmphone.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Ctmphone.ForeColor = SystemColors.WindowText;
            this.txt_Ctmphone.Location = new Point(0x10d, 0x3b);
            this.txt_Ctmphone.Name = "txt_Ctmphone";
            this.txt_Ctmphone.ReadOnly = true;
            this.txt_Ctmphone.Size = new Size(0xa6, 0x1d);
            this.txt_Ctmphone.TabIndex = 0x13;
            this.txt_Ctmphone.TabStop = false;
            this.txt_Ctmphone.TextAlign = HorizontalAlignment.Center;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0x1b6, 0x3d);
            this.label15.Name = "label15";
            this.label15.Size = new Size(0x23, 0x15);
            this.label15.TabIndex = 0x12;
            this.label15.Text = "تلفن:";
            this.txt_Time.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Time.Location = new Point(3, 0x3b);
            this.txt_Time.Name = "txt_Time";
            this.txt_Time.ReadOnly = true;
            this.txt_Time.Size = new Size(0xa1, 0x1d);
            this.txt_Time.TabIndex = 0x11;
            this.txt_Time.TabStop = false;
            this.txt_Time.TextAlign = HorizontalAlignment.Center;
            this.txt_Date.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(3, 0x19);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.ReadOnly = true;
            this.txt_Date.Size = new Size(0xa1, 0x1d);
            this.txt_Date.TabIndex = 0x10;
            this.txt_Date.TabStop = false;
            this.txt_Date.TextAlign = HorizontalAlignment.Center;
            this.txt_Services.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Services.Location = new Point(3, 0x5f);
            this.txt_Services.Multiline = true;
            this.txt_Services.Name = "txt_Services";
            this.txt_Services.ReadOnly = true;
            this.txt_Services.Size = new Size(0xa1, 0x5f);
            this.txt_Services.TabIndex = 15;
            this.txt_Services.TabStop = false;
            this.txt_Access.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Access.Location = new Point(0x10d, 0x6a);
            this.txt_Access.Multiline = true;
            this.txt_Access.Name = "txt_Access";
            this.txt_Access.ReadOnly = true;
            this.txt_Access.Size = new Size(0xa6, 40);
            this.txt_Access.TabIndex = 14;
            this.txt_Access.TabStop = false;
            this.eAprIgqElqB.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.eAprIgqElqB.Location = new Point(0x210, 140);
            this.eAprIgqElqB.Multiline = true;
            this.eAprIgqElqB.Name = "txt_Problem";
            this.eAprIgqElqB.ReadOnly = true;
            this.eAprIgqElqB.Size = new Size(0xc2, 50);
            this.eAprIgqElqB.TabIndex = 13;
            this.eAprIgqElqB.TabStop = false;
            this.txt_MobSerial.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_MobSerial.Location = new Point(0x210, 0x6a);
            this.txt_MobSerial.Multiline = true;
            this.txt_MobSerial.Name = "txt_MobSerial";
            this.txt_MobSerial.ReadOnly = true;
            this.txt_MobSerial.Size = new Size(0xc2, 0x1d);
            this.txt_MobSerial.TabIndex = 12;
            this.txt_MobSerial.TabStop = false;
            this.txt_MobSerial.TextAlign = HorizontalAlignment.Right;
            this.sePrIyKpxri.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.sePrIyKpxri.Location = new Point(0x210, 0x3b);
            this.sePrIyKpxri.Multiline = true;
            this.sePrIyKpxri.Name = "txt_Mobtype";
            this.sePrIyKpxri.ReadOnly = true;
            this.sePrIyKpxri.Size = new Size(0xc2, 0x2a);
            this.sePrIyKpxri.TabIndex = 11;
            this.sePrIyKpxri.TabStop = false;
            this.sePrIyKpxri.TextAlign = HorizontalAlignment.Center;
            this.txt_CtmName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(0x10d, 0x19);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.ReadOnly = true;
            this.txt_CtmName.Size = new Size(0xa6, 0x1d);
            this.txt_CtmName.TabIndex = 10;
            this.txt_CtmName.TabStop = false;
            this.txt_CtmName.TextAlign = HorizontalAlignment.Center;
            this.txt_OrderID.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_OrderID.Location = new Point(0x210, 0x19);
            this.txt_OrderID.Name = "txt_OrderID";
            this.txt_OrderID.ReadOnly = true;
            this.txt_OrderID.Size = new Size(0xc2, 0x1d);
            this.txt_OrderID.TabIndex = 9;
            this.txt_OrderID.TabStop = false;
            this.txt_OrderID.TextAlign = HorizontalAlignment.Center;
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(170, 0x3d);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x2c, 0x15);
            this.label9.TabIndex = 8;
            this.label9.Text = "ساعت:";
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(170, 0x1b);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x3e, 0x15);
            this.label8.TabIndex = 7;
            this.label8.Text = "تاریخ ثبت:";
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(170, 0x61);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x49, 0x15);
            this.label7.TabIndex = 6;
            this.label7.Text = "سایر خدمات:";
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x1b6, 0x6d);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x33, 0x15);
            this.label6.TabIndex = 5;
            this.label6.Text = "متعلقات:";
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(730, 0x8d);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x22, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "ایراد:";
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(730, 0x6c);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x51, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "سریال دستگاه:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(730, 0x3d);
            this.label3.Name = "label3";
            this.label3.Size = new Size(70, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "مدل دستگاه:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x1b6, 0x1b);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x42, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "نام مشتری:";
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(730, 0x1b);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x42, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "کد سفارش:";
            this.label10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x2d6, 0x47);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x55, 0x15);
            this.label10.TabIndex = 9;
            this.label10.Text = "قطعات مصرفی:";
            this.groupBox1.Controls.Add(this.txt_hazineh);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Controls.Add(this.txt_ccost);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.txt_Component);
            this.groupBox1.Controls.Add(this.txt_RprDate);
            this.groupBox1.Controls.Add(this.txt_Description);
            this.groupBox1.Controls.Add(this.txt_Cost);
            this.groupBox1.Controls.Add(this.txt_RprmanName);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(4, 0xcd);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(820, 0x9c);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "وضعیت تعمیر";
            this.txt_hazineh.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_hazineh.Location = new Point(0xc9, 0x48);
            this.txt_hazineh.Name = "txt_hazineh";
            this.txt_hazineh.ReadOnly = true;
            this.txt_hazineh.Size = new Size(140, 0x1d);
            this.txt_hazineh.TabIndex = 0x19;
            this.txt_hazineh.TabStop = false;
            this.txt_hazineh.TextAlign = HorizontalAlignment.Center;
            this.txt_hazineh.TextChanged += new EventHandler(this.txt_hazineh_TextChanged);
            this.label18.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label18.Location = new Point(0x158, 0x4c);
            this.label18.Name = "label18";
            this.label18.Size = new Size(0x4c, 0x15);
            this.label18.TabIndex = 0x18;
            this.label18.Text = "هزینه خدمات:";
            this.txt_ccost.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ccost.Location = new Point(0xc9, 0x22);
            this.txt_ccost.Name = "txt_ccost";
            this.txt_ccost.ReadOnly = true;
            this.txt_ccost.Size = new Size(140, 0x1d);
            this.txt_ccost.TabIndex = 0x17;
            this.txt_ccost.TabStop = false;
            this.txt_ccost.TextAlign = HorizontalAlignment.Center;
            this.txt_ccost.TextChanged += new EventHandler(this.txt_ccost_TextChanged);
            this.label17.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label17.Location = new Point(0x158, 0x26);
            this.label17.Name = "label17";
            this.label17.Size = new Size(0x8b, 0x15);
            this.label17.TabIndex = 0x16;
            this.label17.Text = "اجرت تعمیر+هزینه قطعات:";
            this.label17.Click += new EventHandler(this.label17_Click);
            this.txt_Component.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Component.Location = new Point(0x1b6, 0x47);
            this.txt_Component.Multiline = true;
            this.txt_Component.Name = "txt_Component";
            this.txt_Component.ReadOnly = true;
            this.txt_Component.ScrollBars = ScrollBars.Both;
            this.txt_Component.Size = new Size(0x11c, 0x4f);
            this.txt_Component.TabIndex = 0x15;
            this.txt_Component.TabStop = false;
            this.txt_RprDate.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_RprDate.Location = new Point(3, 0x22);
            this.txt_RprDate.Name = "txt_RprDate";
            this.txt_RprDate.ReadOnly = true;
            this.txt_RprDate.Size = new Size(0x73, 0x1d);
            this.txt_RprDate.TabIndex = 0x12;
            this.txt_RprDate.TabStop = false;
            this.txt_RprDate.TextAlign = HorizontalAlignment.Center;
            this.txt_Description.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Description.Location = new Point(3, 0x44);
            this.txt_Description.Multiline = true;
            this.txt_Description.Name = "txt_Description";
            this.txt_Description.ReadOnly = true;
            this.txt_Description.Size = new Size(0x73, 0x52);
            this.txt_Description.TabIndex = 20;
            this.txt_Description.TabStop = false;
            this.txt_Cost.BackColor = Color.MistyRose;
            this.txt_Cost.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Cost.Location = new Point(0xc9, 110);
            this.txt_Cost.Name = "txt_Cost";
            this.txt_Cost.ReadOnly = true;
            this.txt_Cost.Size = new Size(140, 0x1d);
            this.txt_Cost.TabIndex = 0x13;
            this.txt_Cost.TabStop = false;
            this.txt_Cost.TextAlign = HorizontalAlignment.Center;
            this.txt_Cost.TextChanged += new EventHandler(this.txt_Cost_TextChanged);
            this.txt_RprmanName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_RprmanName.Location = new Point(0x210, 0x22);
            this.txt_RprmanName.Name = "txt_RprmanName";
            this.txt_RprmanName.ReadOnly = true;
            this.txt_RprmanName.Size = new Size(0xc2, 0x1d);
            this.txt_RprmanName.TabIndex = 0x13;
            this.txt_RprmanName.TabStop = false;
            this.txt_RprmanName.TextAlign = HorizontalAlignment.Center;
            this.label11.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(0x79, 70);
            this.label11.Name = "label11";
            this.label11.Size = new Size(60, 0x15);
            this.label11.TabIndex = 12;
            this.label11.Text = "توضیحات:";
            this.label12.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(0x79, 0x26);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0x44, 0x15);
            this.label12.TabIndex = 11;
            this.label12.Text = "تاریخ تعمیر:";
            this.label14.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label14.Location = new Point(0x2d5, 0x26);
            this.label14.Name = "label14";
            this.label14.Size = new Size(0x47, 0x15);
            this.label14.TabIndex = 9;
            this.label14.Text = "نام تعمیرکار:";
            this.label13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0x158, 0x72);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x54, 0x15);
            this.label13.TabIndex = 10;
            this.label13.Text = "هزینه کل تعمیر:";
            this.qeyrIpvFsIV.Controls.Add(this.txt_DeliveryDate);
            this.qeyrIpvFsIV.Controls.Add(this.lbl_Delivery);
            this.qeyrIpvFsIV.Controls.Add(this.label19);
            this.qeyrIpvFsIV.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.qeyrIpvFsIV.Location = new Point(4, 0x16f);
            this.qeyrIpvFsIV.Name = "groupBox2";
            this.qeyrIpvFsIV.Size = new Size(820, 0x47);
            this.qeyrIpvFsIV.TabIndex = 4;
            this.qeyrIpvFsIV.TabStop = false;
            this.qeyrIpvFsIV.Text = "وضعیت تحویل";
            this.txt_DeliveryDate.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_DeliveryDate.Location = new Point(3, 0x19);
            this.txt_DeliveryDate.Name = "txt_DeliveryDate";
            this.txt_DeliveryDate.ReadOnly = true;
            this.txt_DeliveryDate.Size = new Size(0x73, 0x1d);
            this.txt_DeliveryDate.TabIndex = 0x15;
            this.txt_DeliveryDate.TabStop = false;
            this.txt_DeliveryDate.TextAlign = HorizontalAlignment.Center;
            this.lbl_Delivery.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Delivery.ForeColor = Color.Red;
            this.lbl_Delivery.Location = new Point(0x10d, 0x1c);
            this.lbl_Delivery.Name = "lbl_Delivery";
            this.lbl_Delivery.Size = new Size(0x19b, 0x20);
            this.lbl_Delivery.TabIndex = 9;
            this.lbl_Delivery.Text = "وضعیت مشخص نیست";
            this.label19.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label19.Location = new Point(0x79, 0x1c);
            this.label19.Name = "label19";
            this.label19.Size = new Size(0x49, 0x15);
            this.label19.TabIndex = 10;
            this.label19.Text = "تاریخ تحویل:";
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x179, 0x1bc);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 0x16;
            this.btn_Enseraf.Text = "بازگشت";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            base.AcceptButton = this.btn_Enseraf;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x344, 0x1df);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.qeyrIpvFsIV);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.grp_OrderInfo);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.MaximizeBox = false;
            base.Name = "Frm_TotalOrderinfo";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "اطلاعات کامل سفارش";
            base.Load += new EventHandler(this.Frm_TotalOrderinfo_Load);
            this.grp_OrderInfo.ResumeLayout(false);
            this.grp_OrderInfo.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.qeyrIpvFsIV.ResumeLayout(false);
            this.qeyrIpvFsIV.PerformLayout();
            this.btn_Enseraf.EndInit();
            base.ResumeLayout(false);
        }

        private void label17_Click(object sender, EventArgs e)
        {
        }

        private void txt_ccost_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_ccost.Text != string.Empty)
            {
                this.txt_ccost.Text = string.Format("{0:N0}", double.Parse(this.txt_ccost.Text.Replace(",", "")));
                this.txt_ccost.Select(this.txt_ccost.TextLength, 0);
            }
        }

        private void txt_Cost_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_Cost.Text != string.Empty)
            {
                this.txt_Cost.Text = string.Format("{0:N0}", double.Parse(this.txt_Cost.Text.Replace(",", "")));
                this.txt_Cost.Select(this.txt_Cost.TextLength, 0);
            }
        }

        private void txt_hazineh_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_hazineh.Text != string.Empty)
            {
                this.txt_hazineh.Text = string.Format("{0:N0}", double.Parse(this.txt_hazineh.Text.Replace(",", "")));
                this.txt_hazineh.Select(this.txt_hazineh.TextLength, 0);
            }
        }

        private void txt_pishpar_TextChanged(object sender, EventArgs e)
        {
            if ((this.txt_pishpar.Text != string.Empty) & (this.txt_pishpar.Text != "== 0 =="))
            {
                this.txt_pishpar.Text = string.Format("{0:N0}", double.Parse(this.txt_pishpar.Text.Replace(",", "")));
                this.txt_pishpar.Select(this.txt_pishpar.TextLength, 0);
            }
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

        public string Dataccost
        {
            get
            {
                return this.txt_ccost.Text;
            }
            set
            {
                this.txt_ccost.Text = value;
            }
        }

        public string DataComponent
        {
            get
            {
                return this.txt_Component.Text;
            }
            set
            {
                this.txt_Component.Text = value;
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

        public string Datactmphone
        {
            get
            {
                return this.txt_Ctmphone.Text;
            }
            set
            {
                this.txt_Ctmphone.Text = value;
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

        public string DataDelivery
        {
            get
            {
                return this.lbl_Delivery.Text;
            }
            set
            {
                this.lbl_Delivery.Text = value;
            }
        }

        public string DataDeliveryDate
        {
            get
            {
                return this.txt_DeliveryDate.Text;
            }
            set
            {
                this.txt_DeliveryDate.Text = value;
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

        public string Datahazine
        {
            get
            {
                return this.txt_hazineh.Text;
            }
            set
            {
                this.txt_hazineh.Text = value;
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
                return this.txt_MobSerial.Text;
            }
            set
            {
                this.txt_MobSerial.Text = value;
            }
        }

        public string DataMobtype
        {
            get
            {
                return this.sePrIyKpxri.Text;
            }
            set
            {
                this.sePrIyKpxri.Text = value;
            }
        }

        public string Datapishpar
        {
            get
            {
                return this.txt_pishpar.Text;
            }
            set
            {
                this.txt_pishpar.Text = value;
            }
        }

        public string DataProblem
        {
            get
            {
                return this.eAprIgqElqB.Text;
            }
            set
            {
                this.eAprIgqElqB.Text = value;
            }
        }

        public string DataRprDate
        {
            get
            {
                return this.txt_RprDate.Text;
            }
            set
            {
                this.txt_RprDate.Text = value;
            }
        }

        public string DataRprmanName
        {
            get
            {
                return this.txt_RprmanName.Text;
            }
            set
            {
                this.txt_RprmanName.Text = value;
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

