namespace TakHesab
{
    using AMS.Profile;
    using Microsoft.Win32;
    using Mobile_Accounting;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using System.Diagnostics;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Security.AccessControl;
    using System.Security.Cryptography;
    using System.Security.Principal;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using TakHesab.DatabaseDataSetTableAdapters;
    using TakHesab.Properties;
    using Telerik.WinControls.UI;
    using TINYLib;

    public class Splashscreen : Form
    {
        private DataGridViewTextBoxColumn Amount;
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn Bestankar;
        private DataGridViewTextBoxColumn bestankarDataGridViewTextBoxColumn;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private BindingSource bindingSource_3;
        private BindingSource bindingSource_4;
        private Cash1TableAdapter cash1TableAdapter_0;
        private CashAccountTableAdapter cashAccountTableAdapter_0;
        private DataGridViewTextBoxColumn cFprDfjfoVi;
        private DataGridViewTextBoxColumn Ctm_FullName;
        private DataGridViewTextBoxColumn Ctm_ID;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn ctmIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmIDDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn darsadDataGridViewTextBoxColumn;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dataGridView1;
        private DataGridView dataGridView2;
        private DataGridView dataGridView3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn Date_1;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn;
        private DataGridView dgv_Ctm;
        private DataGridView dgv_TotalOrder;
        private DataGridViewTextBoxColumn ForB;
        private DataGridViewTextBoxColumn forBDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn forDataGridViewTextBoxColumn;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn4;
        private LiabilityCreditTableAdapter liabilityCreditTableAdapter_0;
        private DataGridViewTextBoxColumn Mandeh_Final;
        private DataGridViewTextBoxColumn mandehFinalDataGridViewTextBoxColumn;
        private MonitorTableAdapter monitorTableAdapter_0;
        private DataGridViewTextBoxColumn namemodelDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn paymentDateDataGridViewTextBoxColumn;
        private PictureBox pictureBox1;
        private RadButton radButton1;
        private DataGridViewTextBoxColumn Receipt_Date;
        private DataGridViewCheckBoxColumn receiptDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn receiptDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn receptionDateDataGridViewTextBoxColumn;
        private RepairmanTableAdapter repairmanTableAdapter_0;
        private DataGridViewTextBoxColumn rprmanidDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Text1;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn Tick1;
        private DataGridViewCheckBoxColumn tick1DataGridViewCheckBoxColumn;
        private DataGridViewCheckBoxColumn tick1DataGridViewCheckBoxColumn1;
        private Timer timer_0;
        private TinyPlusCtrl tinyPlusCtrl_0;
        private DataGridViewTextBoxColumn tMoneyDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Type;
        private DataGridViewTextBoxColumn typeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn typeDataGridViewTextBoxColumn1;

        public Splashscreen()
        {
            Class16.AhRyqQNzr6TmT();
            this.tinyPlusCtrl_0 = new TinyPlusCtrlClass();
            this.InitializeComponent();
            base.TransparencyKey = System.Drawing.Color.DarkSlateBlue;
            this.BackColor = System.Drawing.Color.DarkSlateBlue;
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
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            DataGridViewCellStyle style5 = new DataGridViewCellStyle();
            DataGridViewCellStyle style6 = new DataGridViewCellStyle();
            DataGridViewCellStyle style7 = new DataGridViewCellStyle();
            DataGridViewCellStyle style8 = new DataGridViewCellStyle();
            DataGridViewCellStyle style9 = new DataGridViewCellStyle();
            this.radButton1 = new RadButton();
            this.timer_0 = new Timer(this.icontainer_0);
            this.pictureBox1 = new PictureBox();
            this.dgv_TotalOrder = new DataGridView();
            this.dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            this.cFprDfjfoVi = new DataGridViewTextBoxColumn();
            this.Receipt_Date = new DataGridViewTextBoxColumn();
            this.Ctm_FullName = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            this.Ctm_ID = new DataGridViewTextBoxColumn();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.ctmIDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.receptionDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.paymentDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.receiptDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.receiptDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.typeDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.forDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.dgv_Ctm = new DataGridView();
            this.ID = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.Amount = new DataGridViewTextBoxColumn();
            this.Bestankar = new DataGridViewTextBoxColumn();
            this.Date_1 = new DataGridViewTextBoxColumn();
            this.ForB = new DataGridViewTextBoxColumn();
            this.Tick1 = new DataGridViewCheckBoxColumn();
            this.Type = new DataGridViewTextBoxColumn();
            this.Mandeh_Final = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            this.iDDataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            this.ctmIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.date1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.typeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.forBDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.tick1DataGridViewCheckBoxColumn1 = new DataGridViewCheckBoxColumn();
            this.text1DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.bestankarDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.mandehFinalDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.dataGridView1 = new DataGridView();
            this.iDDataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.darsadDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Text1 = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.dataGridView2 = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.tMoneyDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.rprmanidDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.tick1DataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.text1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_3 = new BindingSource(this.icontainer_0);
            this.dataGridView3 = new DataGridView();
            this.iDDataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            this.namemodelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_4 = new BindingSource(this.icontainer_0);
            this.liabilityCreditTableAdapter_0 = new LiabilityCreditTableAdapter();
            this.cashAccountTableAdapter_0 = new CashAccountTableAdapter();
            this.repairmanTableAdapter_0 = new RepairmanTableAdapter();
            this.cash1TableAdapter_0 = new Cash1TableAdapter();
            this.monitorTableAdapter_0 = new MonitorTableAdapter();
            this.radButton1.BeginInit();
            ((ISupportInitialize) this.pictureBox1).BeginInit();
            ((ISupportInitialize) this.dgv_TotalOrder).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.dgv_Ctm).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            ((ISupportInitialize) this.dataGridView1).BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            ((ISupportInitialize) this.dataGridView2).BeginInit();
            ((ISupportInitialize) this.bindingSource_3).BeginInit();
            ((ISupportInitialize) this.dataGridView3).BeginInit();
            ((ISupportInitialize) this.bindingSource_4).BeginInit();
            base.SuspendLayout();
            this.radButton1.Font = new Font("B Mitra", 12f, FontStyle.Bold);
            this.radButton1.Location = new Point(0x2a7, 0x17d);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x31, 0x1d);
            this.radButton1.TabIndex = 2;
            this.radButton1.Text = "خروج";
            this.timer_0.Interval = 0x3e8;
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.pictureBox1.Image = Resources.smethod_3();
            this.pictureBox1.Location = new Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(0x1ca, 0x88);
            this.pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new EventHandler(this.pictureBox1_Click);
            this.dgv_TotalOrder.AllowUserToAddRows = false;
            this.dgv_TotalOrder.AllowUserToDeleteRows = false;
            this.dgv_TotalOrder.AllowUserToResizeRows = false;
            this.dgv_TotalOrder.AutoGenerateColumns = false;
            this.dgv_TotalOrder.BackgroundColor = System.Drawing.Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = System.Drawing.Color.LightYellow;
            style.Font = new Font("Tahoma", 8.25f);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.MenuHighlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_TotalOrder.ColumnHeadersDefaultCellStyle = style;
            this.dgv_TotalOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_TotalOrder.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn3, this.cFprDfjfoVi, this.Receipt_Date, this.Ctm_FullName, this.dataGridViewTextBoxColumn4, this.Ctm_ID, this.iDDataGridViewTextBoxColumn1, this.ctmIDDataGridViewTextBoxColumn1, this.ctmFullNameDataGridViewTextBoxColumn1, this.receptionDateDataGridViewTextBoxColumn, this.paymentDateDataGridViewTextBoxColumn, this.receiptDateDataGridViewTextBoxColumn, this.receiptDataGridViewCheckBoxColumn, this.typeDataGridViewTextBoxColumn1, this.forDataGridViewTextBoxColumn, this.amountDataGridViewTextBoxColumn1 });
            this.dgv_TotalOrder.Cursor = Cursors.Default;
            this.dgv_TotalOrder.DataSource = this.bindingSource_0;
            this.dgv_TotalOrder.EnableHeadersVisualStyles = false;
            this.dgv_TotalOrder.Location = new Point(12, 0xe8);
            this.dgv_TotalOrder.MultiSelect = false;
            this.dgv_TotalOrder.Name = "dgv_TotalOrder";
            this.dgv_TotalOrder.ReadOnly = true;
            this.dgv_TotalOrder.RightToLeft = RightToLeft.Yes;
            style2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style2.BackColor = SystemColors.Control;
            style2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style2.ForeColor = SystemColors.WindowText;
            style2.SelectionBackColor = System.Drawing.Color.FromArgb(0xcc, 0x99, 0xff);
            style2.SelectionForeColor = SystemColors.HighlightText;
            style2.WrapMode = DataGridViewTriState.True;
            this.dgv_TotalOrder.RowHeadersDefaultCellStyle = style2;
            style3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style3.BackColor = System.Drawing.Color.Lavender;
            style3.Font = new Font("Tahoma", 9.25f);
            style3.ForeColor = System.Drawing.Color.FromArgb(30, 30, 30);
            style3.SelectionBackColor = System.Drawing.Color.FromArgb(0xe5, 0xcc, 0xff);
            style3.SelectionForeColor = System.Drawing.Color.Black;
            this.dgv_TotalOrder.RowsDefaultCellStyle = style3;
            this.dgv_TotalOrder.RowTemplate.Height = 0x20;
            this.dgv_TotalOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_TotalOrder.Size = new Size(650, 0x9a);
            this.dgv_TotalOrder.TabIndex = 14;
            this.dataGridViewTextBoxColumn3.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn3.HeaderText = "ID";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.cFprDfjfoVi.DataPropertyName = "Payment_Date";
            this.cFprDfjfoVi.HeaderText = "Payment_Date";
            this.cFprDfjfoVi.Name = "Payment_Date";
            this.cFprDfjfoVi.ReadOnly = true;
            this.Receipt_Date.DataPropertyName = "Receipt_Date";
            this.Receipt_Date.HeaderText = "Receipt_Date";
            this.Receipt_Date.Name = "Receipt_Date";
            this.Receipt_Date.ReadOnly = true;
            this.Ctm_FullName.DataPropertyName = "Ctm_FullName";
            this.Ctm_FullName.HeaderText = "Ctm_FullName";
            this.Ctm_FullName.Name = "Ctm_FullName";
            this.Ctm_FullName.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Amount";
            this.dataGridViewTextBoxColumn4.HeaderText = "Amount";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.Ctm_ID.DataPropertyName = "Ctm_ID";
            this.Ctm_ID.HeaderText = "Ctm_ID";
            this.Ctm_ID.Name = "Ctm_ID";
            this.Ctm_ID.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn1.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.ctmIDDataGridViewTextBoxColumn1.DataPropertyName = "Ctm_ID";
            this.ctmIDDataGridViewTextBoxColumn1.HeaderText = "Ctm_ID";
            this.ctmIDDataGridViewTextBoxColumn1.Name = "ctmIDDataGridViewTextBoxColumn1";
            this.ctmIDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.ctmFullNameDataGridViewTextBoxColumn1.DataPropertyName = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn1.HeaderText = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn1.Name = "ctmFullNameDataGridViewTextBoxColumn1";
            this.ctmFullNameDataGridViewTextBoxColumn1.ReadOnly = true;
            this.receptionDateDataGridViewTextBoxColumn.DataPropertyName = "Reception_Date";
            this.receptionDateDataGridViewTextBoxColumn.HeaderText = "Reception_Date";
            this.receptionDateDataGridViewTextBoxColumn.Name = "receptionDateDataGridViewTextBoxColumn";
            this.receptionDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.paymentDateDataGridViewTextBoxColumn.DataPropertyName = "Payment_Date";
            this.paymentDateDataGridViewTextBoxColumn.HeaderText = "Payment_Date";
            this.paymentDateDataGridViewTextBoxColumn.Name = "paymentDateDataGridViewTextBoxColumn";
            this.paymentDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.receiptDateDataGridViewTextBoxColumn.DataPropertyName = "Receipt_Date";
            this.receiptDateDataGridViewTextBoxColumn.HeaderText = "Receipt_Date";
            this.receiptDateDataGridViewTextBoxColumn.Name = "receiptDateDataGridViewTextBoxColumn";
            this.receiptDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.receiptDataGridViewCheckBoxColumn.DataPropertyName = "Receipt";
            this.receiptDataGridViewCheckBoxColumn.HeaderText = "Receipt";
            this.receiptDataGridViewCheckBoxColumn.Name = "receiptDataGridViewCheckBoxColumn";
            this.receiptDataGridViewCheckBoxColumn.ReadOnly = true;
            this.typeDataGridViewTextBoxColumn1.DataPropertyName = "Type";
            this.typeDataGridViewTextBoxColumn1.HeaderText = "Type";
            this.typeDataGridViewTextBoxColumn1.Name = "typeDataGridViewTextBoxColumn1";
            this.typeDataGridViewTextBoxColumn1.ReadOnly = true;
            this.forDataGridViewTextBoxColumn.DataPropertyName = "For";
            this.forDataGridViewTextBoxColumn.HeaderText = "For";
            this.forDataGridViewTextBoxColumn.Name = "forDataGridViewTextBoxColumn";
            this.forDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn1.DataPropertyName = "Amount";
            this.amountDataGridViewTextBoxColumn1.HeaderText = "Amount";
            this.amountDataGridViewTextBoxColumn1.Name = "amountDataGridViewTextBoxColumn1";
            this.amountDataGridViewTextBoxColumn1.ReadOnly = true;
            this.bindingSource_0.DataMember = "LiabilityCredit";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.dgv_Ctm.AllowUserToAddRows = false;
            this.dgv_Ctm.AllowUserToDeleteRows = false;
            this.dgv_Ctm.AllowUserToResizeColumns = false;
            this.dgv_Ctm.AllowUserToResizeRows = false;
            this.dgv_Ctm.AutoGenerateColumns = false;
            this.dgv_Ctm.BackgroundColor = System.Drawing.Color.Lavender;
            style4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style4.BackColor = System.Drawing.Color.PapayaWhip;
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            style4.ForeColor = SystemColors.WindowText;
            style4.Padding = new Padding(0, 4, 0, 4);
            style4.SelectionBackColor = SystemColors.Highlight;
            style4.SelectionForeColor = SystemColors.HighlightText;
            style4.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.ColumnHeadersDefaultCellStyle = style4;
            this.dgv_Ctm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Ctm.Columns.AddRange(new DataGridViewColumn[] { 
                this.ID, this.dataGridViewTextBoxColumn1, this.dataGridViewTextBoxColumn2, this.Amount, this.Bestankar, this.Date_1, this.ForB, this.Tick1, this.Type, this.Mandeh_Final, this.dataGridViewTextBoxColumn5, this.iDDataGridViewTextBoxColumn3, this.ctmIDDataGridViewTextBoxColumn, this.ctmFullNameDataGridViewTextBoxColumn, this.amountDataGridViewTextBoxColumn, this.date1DataGridViewTextBoxColumn,
                this.typeDataGridViewTextBoxColumn, this.forBDataGridViewTextBoxColumn, this.number1DataGridViewTextBoxColumn1, this.tick1DataGridViewCheckBoxColumn1, this.text1DataGridViewTextBoxColumn1, this.bestankarDataGridViewTextBoxColumn, this.mandehFinalDataGridViewTextBoxColumn
            });
            this.dgv_Ctm.Cursor = Cursors.Default;
            this.dgv_Ctm.DataSource = this.bindingSource_1;
            this.dgv_Ctm.EnableHeadersVisualStyles = false;
            this.dgv_Ctm.Location = new Point(12, 0x9c);
            this.dgv_Ctm.MultiSelect = false;
            this.dgv_Ctm.Name = "dgv_Ctm";
            this.dgv_Ctm.ReadOnly = true;
            this.dgv_Ctm.RightToLeft = RightToLeft.Yes;
            style5.BackColor = System.Drawing.Color.Lavender;
            style5.Font = new Font("Tahoma", 8.25f);
            style5.SelectionBackColor = System.Drawing.Color.Thistle;
            style5.SelectionForeColor = System.Drawing.Color.Black;
            this.dgv_Ctm.RowsDefaultCellStyle = style5;
            this.dgv_Ctm.RowTemplate.Height = 0x20;
            this.dgv_Ctm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Ctm.Size = new Size(0x1b2, 70);
            this.dgv_Ctm.TabIndex = 15;
            this.ID.DataPropertyName = "ID";
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Ctm_ID";
            this.dataGridViewTextBoxColumn1.HeaderText = "Ctm_ID";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Ctm_FullName";
            this.dataGridViewTextBoxColumn2.HeaderText = "Ctm_FullName";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.Amount.DataPropertyName = "Amount";
            this.Amount.HeaderText = "Amount";
            this.Amount.Name = "Amount";
            this.Amount.ReadOnly = true;
            this.Bestankar.DataPropertyName = "Bestankar";
            this.Bestankar.HeaderText = "Bestankar";
            this.Bestankar.Name = "Bestankar";
            this.Bestankar.ReadOnly = true;
            this.Date_1.DataPropertyName = "Date_1";
            this.Date_1.HeaderText = "Date_1";
            this.Date_1.Name = "Date_1";
            this.Date_1.ReadOnly = true;
            this.ForB.DataPropertyName = "ForB";
            this.ForB.HeaderText = "ForB";
            this.ForB.Name = "ForB";
            this.ForB.ReadOnly = true;
            this.Tick1.DataPropertyName = "Tick1";
            this.Tick1.HeaderText = "Tick1";
            this.Tick1.Name = "Tick1";
            this.Tick1.ReadOnly = true;
            this.Type.DataPropertyName = "Type";
            this.Type.HeaderText = "Type";
            this.Type.Name = "Type";
            this.Type.ReadOnly = true;
            this.Mandeh_Final.DataPropertyName = "Mandeh_Final";
            this.Mandeh_Final.HeaderText = "Mandeh_Final";
            this.Mandeh_Final.Name = "Mandeh_Final";
            this.Mandeh_Final.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Text1";
            this.dataGridViewTextBoxColumn5.HeaderText = "Text1";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn3.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn3.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn3.Name = "iDDataGridViewTextBoxColumn3";
            this.iDDataGridViewTextBoxColumn3.ReadOnly = true;
            this.ctmIDDataGridViewTextBoxColumn.DataPropertyName = "Ctm_ID";
            this.ctmIDDataGridViewTextBoxColumn.HeaderText = "Ctm_ID";
            this.ctmIDDataGridViewTextBoxColumn.Name = "ctmIDDataGridViewTextBoxColumn";
            this.ctmIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmFullNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn.HeaderText = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn.Name = "ctmFullNameDataGridViewTextBoxColumn";
            this.ctmFullNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            this.amountDataGridViewTextBoxColumn.HeaderText = "Amount";
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            this.amountDataGridViewTextBoxColumn.ReadOnly = true;
            this.date1DataGridViewTextBoxColumn.DataPropertyName = "Date_1";
            this.date1DataGridViewTextBoxColumn.HeaderText = "Date_1";
            this.date1DataGridViewTextBoxColumn.Name = "date1DataGridViewTextBoxColumn";
            this.date1DataGridViewTextBoxColumn.ReadOnly = true;
            this.typeDataGridViewTextBoxColumn.DataPropertyName = "Type";
            this.typeDataGridViewTextBoxColumn.HeaderText = "Type";
            this.typeDataGridViewTextBoxColumn.Name = "typeDataGridViewTextBoxColumn";
            this.typeDataGridViewTextBoxColumn.ReadOnly = true;
            this.forBDataGridViewTextBoxColumn.DataPropertyName = "ForB";
            this.forBDataGridViewTextBoxColumn.HeaderText = "ForB";
            this.forBDataGridViewTextBoxColumn.Name = "forBDataGridViewTextBoxColumn";
            this.forBDataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn1.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn1.HeaderText = "Number1";
            this.number1DataGridViewTextBoxColumn1.Name = "number1DataGridViewTextBoxColumn1";
            this.number1DataGridViewTextBoxColumn1.ReadOnly = true;
            this.tick1DataGridViewCheckBoxColumn1.DataPropertyName = "Tick1";
            this.tick1DataGridViewCheckBoxColumn1.HeaderText = "Tick1";
            this.tick1DataGridViewCheckBoxColumn1.Name = "tick1DataGridViewCheckBoxColumn1";
            this.tick1DataGridViewCheckBoxColumn1.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn1.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn1.HeaderText = "Text1";
            this.text1DataGridViewTextBoxColumn1.Name = "text1DataGridViewTextBoxColumn1";
            this.text1DataGridViewTextBoxColumn1.ReadOnly = true;
            this.bestankarDataGridViewTextBoxColumn.DataPropertyName = "Bestankar";
            this.bestankarDataGridViewTextBoxColumn.HeaderText = "Bestankar";
            this.bestankarDataGridViewTextBoxColumn.Name = "bestankarDataGridViewTextBoxColumn";
            this.bestankarDataGridViewTextBoxColumn.ReadOnly = true;
            this.mandehFinalDataGridViewTextBoxColumn.DataPropertyName = "Mandeh_Final";
            this.mandehFinalDataGridViewTextBoxColumn.HeaderText = "Mandeh_Final";
            this.mandehFinalDataGridViewTextBoxColumn.Name = "mandehFinalDataGridViewTextBoxColumn";
            this.mandehFinalDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_1.DataMember = "CashAccount";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn2, this.darsadDataGridViewTextBoxColumn, this.Text1, this.text2DataGridViewTextBoxColumn });
            this.dataGridView1.DataSource = this.bindingSource_2;
            this.dataGridView1.Location = new Point(0xb5, 0x192);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RightToLeft = RightToLeft.Yes;
            this.dataGridView1.Size = new Size(0x10b, 0x54);
            this.dataGridView1.TabIndex = 0x10;
            this.iDDataGridViewTextBoxColumn2.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn2.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn2.Name = "iDDataGridViewTextBoxColumn2";
            this.iDDataGridViewTextBoxColumn2.ReadOnly = true;
            this.darsadDataGridViewTextBoxColumn.DataPropertyName = "Darsad";
            this.darsadDataGridViewTextBoxColumn.HeaderText = "Darsad";
            this.darsadDataGridViewTextBoxColumn.Name = "darsadDataGridViewTextBoxColumn";
            this.darsadDataGridViewTextBoxColumn.ReadOnly = true;
            this.Text1.DataPropertyName = "Text1";
            this.Text1.HeaderText = "Text1";
            this.Text1.Name = "Text1";
            this.Text1.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn.HeaderText = "Text2";
            this.text2DataGridViewTextBoxColumn.Name = "text2DataGridViewTextBoxColumn";
            this.text2DataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_2.DataMember = "Repairman";
            this.bindingSource_2.DataSource = this.databaseDataSet_0;
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.AllowUserToResizeColumns = false;
            this.dataGridView2.AllowUserToResizeRows = false;
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.BackgroundColor = System.Drawing.Color.Lavender;
            style6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style6.BackColor = System.Drawing.Color.PapayaWhip;
            style6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style6.ForeColor = SystemColors.WindowText;
            style6.Padding = new Padding(0, 4, 0, 4);
            style6.SelectionBackColor = SystemColors.Highlight;
            style6.SelectionForeColor = SystemColors.HighlightText;
            style6.WrapMode = DataGridViewTriState.True;
            this.dataGridView2.ColumnHeadersDefaultCellStyle = style6;
            this.dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.tMoneyDataGridViewTextBoxColumn, this.rprmanidDataGridViewTextBoxColumn, this.number1DataGridViewTextBoxColumn, this.tick1DataGridViewCheckBoxColumn, this.text1DataGridViewTextBoxColumn });
            this.dataGridView2.Cursor = Cursors.Default;
            this.dataGridView2.DataSource = this.bindingSource_3;
            this.dataGridView2.EnableHeadersVisualStyles = false;
            this.dataGridView2.Location = new Point(12, 0x1b4);
            this.dataGridView2.MultiSelect = false;
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.RightToLeft = RightToLeft.Yes;
            style7.BackColor = System.Drawing.Color.Lavender;
            style7.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style7.SelectionBackColor = System.Drawing.Color.Thistle;
            style7.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridView2.RowsDefaultCellStyle = style7;
            this.dataGridView2.RowTemplate.Height = 0x20;
            this.dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView2.Size = new Size(0x158, 0x60);
            this.dataGridView2.TabIndex = 0x11;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.tMoneyDataGridViewTextBoxColumn.DataPropertyName = "TMoney";
            this.tMoneyDataGridViewTextBoxColumn.HeaderText = "TMoney";
            this.tMoneyDataGridViewTextBoxColumn.Name = "tMoneyDataGridViewTextBoxColumn";
            this.tMoneyDataGridViewTextBoxColumn.ReadOnly = true;
            this.rprmanidDataGridViewTextBoxColumn.DataPropertyName = "Rprmanid";
            this.rprmanidDataGridViewTextBoxColumn.HeaderText = "Rprmanid";
            this.rprmanidDataGridViewTextBoxColumn.Name = "rprmanidDataGridViewTextBoxColumn";
            this.rprmanidDataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn.HeaderText = "Number1";
            this.number1DataGridViewTextBoxColumn.Name = "number1DataGridViewTextBoxColumn";
            this.number1DataGridViewTextBoxColumn.ReadOnly = true;
            this.tick1DataGridViewCheckBoxColumn.DataPropertyName = "Tick1";
            this.tick1DataGridViewCheckBoxColumn.HeaderText = "Tick1";
            this.tick1DataGridViewCheckBoxColumn.Name = "tick1DataGridViewCheckBoxColumn";
            this.tick1DataGridViewCheckBoxColumn.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn.HeaderText = "Text1";
            this.text1DataGridViewTextBoxColumn.Name = "text1DataGridViewTextBoxColumn";
            this.text1DataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_3.DataMember = "Cash1";
            this.bindingSource_3.DataSource = this.databaseDataSet_0;
            this.dataGridView3.AllowUserToAddRows = false;
            this.dataGridView3.AllowUserToDeleteRows = false;
            this.dataGridView3.AllowUserToResizeColumns = false;
            this.dataGridView3.AllowUserToResizeRows = false;
            this.dataGridView3.AutoGenerateColumns = false;
            this.dataGridView3.BackgroundColor = System.Drawing.Color.Lavender;
            style8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style8.BackColor = System.Drawing.Color.PapayaWhip;
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            style8.ForeColor = SystemColors.WindowText;
            style8.Padding = new Padding(0, 4, 0, 4);
            style8.SelectionBackColor = SystemColors.Highlight;
            style8.SelectionForeColor = SystemColors.HighlightText;
            style8.WrapMode = DataGridViewTriState.True;
            this.dataGridView3.ColumnHeadersDefaultCellStyle = style8;
            this.dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn4, this.namemodelDataGridViewTextBoxColumn });
            this.dataGridView3.Cursor = Cursors.Default;
            this.dataGridView3.DataSource = this.bindingSource_4;
            this.dataGridView3.EnableHeadersVisualStyles = false;
            this.dataGridView3.Location = new Point(12, 0xf5);
            this.dataGridView3.MultiSelect = false;
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.ReadOnly = true;
            this.dataGridView3.RightToLeft = RightToLeft.Yes;
            style9.BackColor = System.Drawing.Color.Lavender;
            style9.Font = new Font("Tahoma", 8.25f);
            style9.SelectionBackColor = System.Drawing.Color.Thistle;
            style9.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridView3.RowsDefaultCellStyle = style9;
            this.dataGridView3.RowTemplate.Height = 0x20;
            this.dataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView3.Size = new Size(0x1b2, 70);
            this.dataGridView3.TabIndex = 0x12;
            this.iDDataGridViewTextBoxColumn4.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn4.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn4.Name = "iDDataGridViewTextBoxColumn4";
            this.iDDataGridViewTextBoxColumn4.ReadOnly = true;
            this.namemodelDataGridViewTextBoxColumn.DataPropertyName = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.HeaderText = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.Name = "namemodelDataGridViewTextBoxColumn";
            this.namemodelDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_4.DataMember = "Monitor";
            this.bindingSource_4.DataSource = this.databaseDataSet_0;
            this.liabilityCreditTableAdapter_0.ClearBeforeFill = true;
            this.cashAccountTableAdapter_0.ClearBeforeFill = true;
            this.repairmanTableAdapter_0.ClearBeforeFill = true;
            this.cash1TableAdapter_0.ClearBeforeFill = true;
            this.monitorTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            base.ClientSize = new Size(0x1cb, 0x89);
            base.Controls.Add(this.dataGridView3);
            base.Controls.Add(this.dataGridView2);
            base.Controls.Add(this.dataGridView1);
            base.Controls.Add(this.dgv_Ctm);
            base.Controls.Add(this.dgv_TotalOrder);
            base.Controls.Add(this.pictureBox1);
            base.Controls.Add(this.radButton1);
            base.FormBorderStyle = FormBorderStyle.None;
            base.KeyPreview = true;
            base.Name = "Splashscreen";
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Splashscreen";
            base.Load += new EventHandler(this.Splashscreen_Load);
            base.KeyDown += new KeyEventHandler(this.Splashscreen_KeyDown);
            this.radButton1.EndInit();
            ((ISupportInitialize) this.pictureBox1).EndInit();
            ((ISupportInitialize) this.dgv_TotalOrder).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.dgv_Ctm).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            ((ISupportInitialize) this.dataGridView1).EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            ((ISupportInitialize) this.dataGridView2).EndInit();
            ((ISupportInitialize) this.bindingSource_3).EndInit();
            ((ISupportInitialize) this.dataGridView3).EndInit();
            ((ISupportInitialize) this.bindingSource_4).EndInit();
            base.ResumeLayout(false);
        }

        private string method_0(string string_0)
        {
            byte[] bytes = new UTF8Encoding().GetBytes(string_0);
            MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider();
            return Regex.Replace(BitConverter.ToString(provider.ComputeHash(bytes)), "-", "").ToLower();
        }

        private void method_1(string string_0)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo {
                Verb = "runas",
                FileName = string_0
            };
            try
            {
                Process.Start(startInfo);
            }
            catch (Win32Exception)
            {
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private static bool smethod_0()
        {
            string str = (string) Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion").GetValue("ProductName");
            return (str.Contains("Windows 10") && CultureInfo.CurrentCulture.TextInfo.IsRightToLeft);
        }

        private void Splashscreen_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Splashscreen_Load(object sender, EventArgs e)
        {
            this.timer_0.Enabled = true;
            this.timer_0.Start();
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            string str13;
            Class2 class2 = new Class2();
            this.Refresh();
            this.timer_0.Stop();
            this.timer_0.Enabled = false;
            string str = "";
            try
            {
                RegistryKey key = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
                RegistryKey key2 = key.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL");
                foreach (string str2 in key2.GetValueNames())
                {
                    if (((str2 == "NHWMSI") | (str2 == "nhwmsi")) | (str2 == "Nhwmsi"))
                    {
                        str = str + "1";
                    }
                }
                key2.Close();
                key.Close();
                if (!str.Contains("1"))
                {
                    RegistryKey key3 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
                    RegistryKey key4 = key3.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL");
                    foreach (string str3 in key4.GetValueNames())
                    {
                        if (((str3 == "NHWMSI") | (str3 == "nhwmsi")) | (str3 == "Nhwmsi"))
                        {
                            str = str + "1";
                        }
                    }
                    key4.Close();
                    key3.Close();
                    if (!str.Contains("1"))
                    {
                        MessageBox.Show("خطا در برقراری ارتباط با پایگاه داده-لطفا نرم افزار \r\nSQL Server Express R2\r\n را حتما طبق آموزش نصب نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        this.timer_0.Stop();
                        this.timer_0.Enabled = false;
                        Application.Exit();
                    }
                }
            }
            catch
            {
            }
            try
            {
                bool flag = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
                SqlConnection selectConnection = new SqlConnection(@"Data Source =.\NHWMSI; Initial Catalog = master ; Integrated Security=True");
                DataTable table = new DataTable();
                new SqlDataAdapter("SELECT * FROM master.dbo.sysdatabases where name = 'n_hesabdata'", selectConnection).Fill(table);
                if (table.Rows.Count == 0)
                {
                    if (!flag)
                    {
                        this.method_1(Application.ExecutablePath);
                        base.Close();
                        goto Label_068E;
                    }
                    try
                    {
                        SqlConnection connection2 = new SqlConnection(@"Data Source =.\NHWMSI; Initial Catalog = master ; Integrated Security=True");
                        DataTable table2 = new DataTable();
                        new SqlDataAdapter("SELECT * FROM master.dbo.sysdatabases", connection2).Fill(table2);
                        if (table2.Rows.Count > 0)
                        {
                            foreach (DataRow row in table2.Rows)
                            {
                                try
                                {
                                    if (((row[0].ToString() == "master") || (row[0].ToString() == "tempdb")) || (((row[0].ToString() == "model") || (row[0].ToString() == "msdb")) || (row[0].ToString() == "Resource")))
                                    {
                                        row.Delete();
                                    }
                                }
                                catch
                                {
                                }
                            }
                            SqlConnection connection = new SqlConnection(@"Data Source =.\NHWMSI; Initial Catalog = master ; Integrated Security=SSPI");
                            string str4 = "";
                            for (int i = 0; i < table2.Rows.Count; i++)
                            {
                                try
                                {
                                    str4 = table2.Rows[i]["name"].ToString();
                                    if (str4.Contains("n_hesabdata") | str4.Contains("N_HESABDATA"))
                                    {
                                        string cmdText = "EXECUTE sp_detach_db @dbname = N'" + str4 + "' ";
                                        connection.Open();
                                        new SqlCommand(cmdText, connection).ExecuteNonQuery();
                                        connection.Close();
                                    }
                                }
                                catch
                                {
                                }
                            }
                        }
                    }
                    catch
                    {
                    }
                    try
                    {
                        string str6 = "use master;EXECUTE sp_attach_db @dbname = N'n_hesabdata' ,  @filename1 = N'" + Environment.CurrentDirectory + @"\n_hesabdata.mdf',@filename2 = N'" + Environment.CurrentDirectory + @"\n_hesabdata_log.ldf'";
                        selectConnection.Open();
                        new SqlCommand(str6, selectConnection).ExecuteNonQuery();
                        selectConnection.Close();
                        goto Label_068E;
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message);
                        goto Label_068E;
                    }
                }
                try
                {
                    Convert.ToString(class2.method_5("SELECT 1 "));
                }
                catch (Exception exception2)
                {
                    if (exception2.Message.Contains("system cannot find the file specified") & exception2.Message.Contains("may be incorrect"))
                    {
                        if ((MessageBox.Show("!!!فایل دیتابیس یافت نشد!!!\r\nدر صورت تایید این پیام تمامی ردپای دیتابیس قبلی از بین خواهد رفت.\r\nقبل از تایید این پیام از داشتن فایل پشتیبان مطمئن شوید.\r\nآیا عملیات پاک سازی دیتابیس قبلی انجام شود؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes) && (MessageBox.Show(@"شما در حال پاک سازی دیتابیس قبلی هستید آیا مطمئنید که میخواهید این کار را انجام دهید؟\لطفا قبل از تایید این پیام از داشتن پشتیبان مطمئن شوید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes))
                        {
                            SqlConnection connection4 = new SqlConnection(@"Data Source =.\NHWMSI; Initial Catalog = master ; Integrated Security=SSPI");
                            string str7 = "";
                            try
                            {
                                str7 = "n_hesabdata";
                                string str8 = "EXECUTE sp_detach_db @dbname = N'" + str7 + "' ";
                                connection4.Open();
                                new SqlCommand(str8, connection4).ExecuteNonQuery();
                                connection4.Close();
                                try
                                {
                                    string str9 = "use master;EXECUTE sp_attach_db @dbname = N'n_hesabdata' ,  @filename1 = N'" + Environment.CurrentDirectory + @"\n_hesabdata.mdf',@filename2 = N'" + Environment.CurrentDirectory + @"\n_hesabdata_log.ldf'";
                                    selectConnection.Open();
                                    new SqlCommand(str9, selectConnection).ExecuteNonQuery();
                                    selectConnection.Close();
                                }
                                catch (Exception exception3)
                                {
                                    MessageBox.Show(exception3.Message + "خطا در اتصال دیتابیس بعد از پاک سازی");
                                    Application.Exit();
                                    return;
                                }
                            }
                            catch
                            {
                                try
                                {
                                    string connectionString = @"Data Source=.\NHWMSI;Integrated Security=True;Initial Catalog=master;";
                                    using (SqlConnection connection5 = new SqlConnection(connectionString))
                                    {
                                        connection5.Open();
                                        string str11 = "ALTER DATABASE n_hesabdata SET SINGLE_USER WITH ROLLBACK IMMEDIATE;DROP DATABASE [n_hesabdata]";
                                        new SqlCommand(str11, connection5).ExecuteNonQuery();
                                    }
                                }
                                catch
                                {
                                }
                                try
                                {
                                    string str12 = "use master;EXECUTE sp_attach_db @dbname = N'n_hesabdata' ,  @filename1 = N'" + Environment.CurrentDirectory + @"\n_hesabdata.mdf',@filename2 = N'" + Environment.CurrentDirectory + @"\n_hesabdata_log.ldf'";
                                    selectConnection.Open();
                                    new SqlCommand(str12, selectConnection).ExecuteNonQuery();
                                    selectConnection.Close();
                                }
                                catch (Exception exception4)
                                {
                                    MessageBox.Show(exception4.Message + "خطا در اتصال دیتابیس بعد از پاک سازی");
                                    Application.Exit();
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show(exception2.Message + "خطا در دیتابیس-عملیات انجام نشد");
                        Application.Exit();
                        return;
                    }
                }
            }
            catch (Exception exception5)
            {
                MessageBox.Show(exception5.Message + "خطا در دیتابیس");
                Application.Exit();
                return;
            }
        Label_068E:
            str13 = "";
            try
            {
                str13 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Activation", "Userpermision").ToString();
            }
            catch (Exception exception6)
            {
                this.timer_0.Stop();
                this.timer_0.Enabled = false;
                MessageBox.Show(exception6.Message + "Error in First Settings");
                Application.Exit();
            }
            if (str13 == "0")
            {
                try
                {
                    string identity = "Everyone";
                    FileSystemAccessRule rule = new FileSystemAccessRule(identity, FileSystemRights.FullControl, InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit, PropagationFlags.None, AccessControlType.Allow);
                    DirectoryInfo info = new DirectoryInfo(Application.StartupPath);
                    DirectorySecurity accessControl = info.GetAccessControl();
                    accessControl.AddAccessRule(rule);
                    info.SetAccessControl(accessControl);
                }
                catch (Exception exception7)
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show(exception7.Message + "Cannot Get Readonly Folders");
                    Application.Exit();
                }
            }
            try
            {
                new Class13.Class14().method_0("update ResidText set Richtext1= N'Write-OK' WHERE ID= 1");
                Class1.string_10 = "14";
            }
            catch (Exception exception8)
            {
                this.timer_0.Stop();
                this.timer_0.Enabled = false;
                MessageBox.Show(exception8.Message + "خطا در ارتباط با پایگاه داده");
                Application.Exit();
                return;
            }
            if (Class1.string_7 == "1")
            {
                this.timer_0.Stop();
                this.timer_0.Enabled = false;
                MessageBox.Show(@"Check Write Error\خطا در ارتباط با پایگاه داده");
                Application.Exit();
                return;
            }
            this.Refresh();
            try
            {
                this.tinyPlusCtrl_0.FindFirstTPlus("82B3DCC8F31A1C226788B332EEA46775", "F45CA2416C044E34D3FEA8C2586B164252701F3AABA35904236A6218C7E28F17BD5807D648E8979850C40E2DC80D433BCAE9", "5EDAAC91F6CA08E89FC62ECE701BD66D13BB465B2D3D2FF4D52929CB96C16B890B42CDB6CEF8193EB3630D786B804EA0C9F6");
                string str15 = "";
                str15 = this.tinyPlusCtrl_0.GetTPlusErrorCode().ToString();
                if (str15 == "1")
                {
                    string[] strArray3 = new string[] { 
                        "124634C7E2F030BA5904", "7E762CCBF63121E18CAB", "59CB1732D188AC466500", "2557D3FE9DC252F09FBA", "245838E7E83343D5F083", "C74FF590BF55C7032ECD", "D828969944024A32D1FC", "244CD2F19C274FD5F09F", "DA5288B7527E762CCBF6", "1C54CAE994092BC7E281", "7EE62C3FCE143CC2E18C", "8F17BD5807082CC6E580", "BAF26A7D1866CE1433DE", "E64696B550C64EF493BE", "4CD47A19C4EC6CB65564", "B49C62012C786C36D5F0",
                        "C61ED88796244CD2F19C", "ADA75B06253A32E897B2", "401C0A29381A02E483AE", "48AC0625C0371FE580AF"
                    };
                    string[] strArray4 = new string[] { 
                        "7246A0D502A2EA7C21CE", "0707C5B49FBEB67E7158", "A11B776449E7D3B19C7F", "D70D99B65F36CE7899BE", "DF03EBB6CBDA1288B36A", "8606A8536E077DC9E68F", "174FE1F0C39D6D7DE8DB", "8373DDC83BE60688B34E", "79F95B66110707C5B49F", "C6068CB15E513B2714F9", "0777C5E0B79383EDD84B", "2ECE701BD66753311CFF", "6CAC2C3DEA5ECE80A9D6", "01A9E1CCAFBE4EE00936", "F6863CE18E0B93C1ACA3", "F3234DB8AB7793412C0F",
                        "7DBD8B564D8373DDC83B", "6A6C08DB02D9D9BB4671", "F2CECCF10A7A8AF01946", "A7D3715C3FD6B6B8637E"
                    };
                    int index = new Random().Next(20);
                    if (this.tinyPlusCtrl_0.GetTPlusQuery(strArray3[index]) != strArray4[index])
                    {
                        if (this.tinyPlusCtrl_0.GetTPlusData(EnumTPlusData.TPLUS_SPECIALID).ToString() == "F8m0j3L9d1Z7R2p8")
                        {
                            this.timer_0.Stop();
                            this.timer_0.Enabled = false;
                            MessageBox.Show("Hardware Lock is invalid.");
                            Application.Exit();
                            return;
                        }
                        string str17 = "";
                        try
                        {
                            try
                            {
                                str17 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Activation", "Userpermision").ToString();
                            }
                            catch (Exception exception9)
                            {
                                this.timer_0.Stop();
                                this.timer_0.Enabled = false;
                                MessageBox.Show(exception9.Message + "Error in First Settings");
                                Application.Exit();
                            }
                            if (str17 == "0")
                            {
                                new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Activation", "Userpermision", "1");
                                if (new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Backup", "Backuppath").ToString() == "")
                                {
                                    this.timer_0.Stop();
                                    this.timer_0.Enabled = false;
                                    new Backuppath().ShowDialog();
                                }
                                try
                                {
                                    string str19 = "Everyone";
                                    FileSystemAccessRule rule2 = new FileSystemAccessRule(str19, FileSystemRights.FullControl, InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit, PropagationFlags.None, AccessControlType.Allow);
                                    DirectoryInfo info2 = new DirectoryInfo(Application.StartupPath);
                                    DirectorySecurity directorySecurity = info2.GetAccessControl();
                                    directorySecurity.AddAccessRule(rule2);
                                    info2.SetAccessControl(directorySecurity);
                                }
                                catch
                                {
                                }
                                string str20 = "";
                                string str21 = "";
                                string str22 = "";
                                string str23 = "";
                                try
                                {
                                    str20 = class2.method_5("SELECT Password_1 FROM Shop where ID = 1 ");
                                }
                                catch
                                {
                                }
                                try
                                {
                                    str21 = class2.method_5("SELECT Namemodel FROM Laptop2 where ID = 1 ");
                                }
                                catch
                                {
                                }
                                try
                                {
                                    str22 = class2.method_5("SELECT Shop_Name FROM Shop where ID = 1 ");
                                }
                                catch
                                {
                                }
                                try
                                {
                                    str23 = class2.method_5("SELECT Text2 FROM Shop where ID = 1 ");
                                }
                                catch
                                {
                                }
                                CultureInfo culture = new CultureInfo("fa-ir");
                                InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
                                if (str23 == "")
                                {
                                    PersianCalendar calendar = new PersianCalendar();
                                    string str24 = "";
                                    string str25 = "";
                                    int month = calendar.GetMonth(DateTime.Now);
                                    int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                                    if (month < 10)
                                    {
                                        str24 = "0";
                                    }
                                    if (dayOfMonth < 10)
                                    {
                                        str25 = "0";
                                    }
                                    string str26 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "-", str24, calendar.GetMonth(DateTime.Now), "-", str25, calendar.GetDayOfMonth(DateTime.Now) });
                                    str23 = "F&و !R^z" + str26 + "_" + DateTime.Now.ToString("HHmmss") + ".bak";
                                    new Class13.Class14().method_0("update Shop set Text2='" + str23 + "' WHERE ID= 1 ");
                                }
                                if (str21 != "Admin")
                                {
                                    if (str20 == "")
                                    {
                                        string str27 = "";
                                        str27 = this.method_0("1" + str23);
                                        str27 = this.method_0(str27);
                                        class2.method_1(string.Concat(new object[] { "insert into Laptop2 (Namemodel, Text1, Tick1) VALUES (N'Admin', N'", str27, "', N'", 1, "')" }));
                                    }
                                    else
                                    {
                                        class2.method_1(string.Concat(new object[] { "insert into Laptop2 (Namemodel, Text1, Tick1) VALUES (N'Admin', N'", str20, "', N'", 1, "')" }));
                                    }
                                }
                                if (str22 == "")
                                {
                                    this.timer_0.Stop();
                                    this.timer_0.Enabled = false;
                                    new Frm_Shop().ShowDialog();
                                }
                            }
                        }
                        catch
                        {
                            this.timer_0.Stop();
                            this.timer_0.Enabled = false;
                            MessageBox.Show("Can not load backuppath");
                        }
                        goto Label_120D;
                    }
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show("Hardware lock was destroyed");
                    Application.Exit();
                }
                else if (str15 == "0")
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show(str15 + "-   قفل سخت افزاری یافت نشد-لطفا قفل را به سیستم متصل و مجددا نرم افزار را اجرا نمایید");
                    Application.Exit();
                }
                else if (str15 == "2")
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show(str15 + "-   missing key user");
                    Application.Exit();
                }
                else if (str15 == "3")
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show(str15 + "-   lock change");
                    Application.Exit();
                }
                else if (str15 == "4")
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show(str15 + "-   writing data");
                    Application.Exit();
                }
                else if (str15 == "5")
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show(str15 + "-   network Init");
                    Application.Exit();
                }
                else if (str15 == "6")
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show(str15 + "-   send & receive");
                    Application.Exit();
                }
                else if (str15 == "7")
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show(str15 + "-   login in permission");
                    Application.Exit();
                }
                else if (str15 == "8")
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show(str15 + "-   activX  listening");
                    Application.Exit();
                }
                else if (str15 == "9")
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show(str15 + "-   invalid");
                    Application.Exit();
                }
                else if (str15 == "10")
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show(str15 + "-   invalid  lock");
                    Application.Exit();
                }
                else if (str15 == "11")
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show(str15 + "-   shared dongle");
                    Application.Exit();
                }
                else if (str15 == "12")
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    MessageBox.Show(str15 + "-   query");
                    Application.Exit();
                }
                else
                {
                    this.timer_0.Stop();
                    this.timer_0.Enabled = false;
                    Application.Exit();
                }
                return;
            }
            catch (Exception)
            {
                this.timer_0.Stop();
                this.timer_0.Enabled = false;
                Application.Exit();
                return;
            }
        Label_120D:
            try
            {
                using (DbConnection connection6 = new SqlConnection(Class2.string_1))
                {
                    connection6.Open();
                    using (DbCommand command7 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'Monitor' and column_name = 'id_com') alter table [Monitor] add [id_com] int"))
                    {
                        command7.Connection = connection6;
                        command7.ExecuteNonQuery();
                    }
                    using (DbCommand command8 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'Monitor' and column_name = 'id_order') alter table [Monitor] add [id_order] int"))
                    {
                        command8.Connection = connection6;
                        command8.ExecuteNonQuery();
                    }
                    using (DbCommand command9 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'Monitor' and column_name = 'quantity1') alter table [Monitor] add [quantity1] int"))
                    {
                        command9.Connection = connection6;
                        command9.ExecuteNonQuery();
                    }
                    using (DbCommand command10 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'Monitor' and column_name = 'price') alter table [Monitor] add [price] float"))
                    {
                        command10.Connection = connection6;
                        command10.ExecuteNonQuery();
                    }
                    using (DbCommand command11 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'Monitor' and column_name = 'sumprice') alter table [Monitor] add [sumprice] float"))
                    {
                        command11.Connection = connection6;
                        command11.ExecuteNonQuery();
                    }
                    using (DbCommand command12 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'Orders' and column_name = 'txt_ramz') alter table [Orders] add [txt_ramz] nvarchar(MAX)"))
                    {
                        command12.Connection = connection6;
                        command12.ExecuteNonQuery();
                    }
                    using (DbCommand command13 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'Orders' and column_name = 'guarantycom') alter table [Orders] add [guarantycom] nvarchar(MAX)"))
                    {
                        command13.Connection = connection6;
                        command13.ExecuteNonQuery();
                    }
                    using (DbCommand command14 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'Cash1' and column_name = 'Tick_manfi') alter table [Cash1] add [Tick_manfi] bit"))
                    {
                        command14.Connection = connection6;
                        command14.ExecuteNonQuery();
                    }
                    using (DbCommand command15 = new SqlCommand("select column_name from INFORMATION_SCHEMA.columns where table_name = 'IDFaktor' and column_name = 'Text1' alter table [IDFaktor] alter column [Text1] float"))
                    {
                        command15.Connection = connection6;
                        command15.ExecuteNonQuery();
                    }
                    using (DbCommand command16 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'Shop' and column_name = 'Odateset') alter table [Shop] add [Odateset] int"))
                    {
                        command16.Connection = connection6;
                        command16.ExecuteNonQuery();
                    }
                    using (DbCommand command17 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'Telephone' and column_name = 'id_settype') alter table [Telephone] add [id_settype] int"))
                    {
                        command17.Connection = connection6;
                        command17.ExecuteNonQuery();
                    }
                    using (DbCommand command18 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'CashAccount' and column_name = 'Bestankar') alter table [CashAccount] add [Bestankar] float"))
                    {
                        command18.Connection = connection6;
                        command18.ExecuteNonQuery();
                    }
                    using (DbCommand command19 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'CashAccount' and column_name = 'Mandeh_Final') alter table [CashAccount] add [Mandeh_Final] float"))
                    {
                        command19.Connection = connection6;
                        command19.ExecuteNonQuery();
                    }
                    using (DbCommand command20 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'Monitor' and column_name = 'id_rprman') alter table [Monitor] add [id_rprman] int"))
                    {
                        command20.Connection = connection6;
                        command20.ExecuteNonQuery();
                    }
                    using (DbCommand command21 = new SqlCommand("select column_name from INFORMATION_SCHEMA.columns where table_name = 'Orders' and column_name = 'Accessories' alter table [Orders] alter column [Accessories] nvarchar(MAX)"))
                    {
                        command21.Connection = connection6;
                        command21.ExecuteNonQuery();
                    }
                    using (DbCommand command22 = new SqlCommand("select column_name from INFORMATION_SCHEMA.columns where table_name = 'Orders' and column_name = 'Problems' alter table [Orders] alter column [Problems] nvarchar(MAX)"))
                    {
                        command22.Connection = connection6;
                        command22.ExecuteNonQuery();
                    }
                    using (DbCommand command23 = new SqlCommand("select column_name from INFORMATION_SCHEMA.columns where table_name = 'Orders' and column_name = 'Services' alter table [Orders] alter column [Services] nvarchar(MAX)"))
                    {
                        command23.Connection = connection6;
                        command23.ExecuteNonQuery();
                    }
                    using (DbCommand command24 = new SqlCommand("select column_name from INFORMATION_SCHEMA.columns where table_name = 'Orders' and column_name = 'Description' alter table [Orders] alter column [Description] nvarchar(MAX)"))
                    {
                        command24.Connection = connection6;
                        command24.ExecuteNonQuery();
                    }
                    using (DbCommand command25 = new SqlCommand("select column_name from INFORMATION_SCHEMA.columns where table_name = 'ResidText' and column_name = 'Text1' alter table [ResidText] alter column [Text1] nvarchar(MAX)"))
                    {
                        command25.Connection = connection6;
                        command25.ExecuteNonQuery();
                    }
                    using (DbCommand command26 = new SqlCommand("select column_name from INFORMATION_SCHEMA.columns where table_name = 'ResidText' and column_name = 'Text3' alter table [ResidText] alter column [Text3] nvarchar(MAX)"))
                    {
                        command26.Connection = connection6;
                        command26.ExecuteNonQuery();
                    }
                    using (DbCommand command27 = new SqlCommand("select column_name from INFORMATION_SCHEMA.columns where table_name = 'ResidText' and column_name = 'Text4' alter table [ResidText] alter column [Text4] nvarchar(MAX)"))
                    {
                        command27.Connection = connection6;
                        command27.ExecuteNonQuery();
                    }
                    using (DbCommand command28 = new SqlCommand("select column_name from INFORMATION_SCHEMA.columns where table_name = 'ResidText' and column_name = 'Text7' alter table [ResidText] alter column [Text7] nvarchar(MAX)"))
                    {
                        command28.Connection = connection6;
                        command28.ExecuteNonQuery();
                    }
                    connection6.Close();
                    Class13.Class14 class5 = new Class13.Class14();
                    try
                    {
                        string str29 = "";
                        string str30 = "";
                        string str31 = "";
                        string str32 = "";
                        string str33 = "";
                        string str34 = "";
                        string str35 = "";
                        str30 = class2.method_5("SELECT Text2 FROM ResidText where ID = 1");
                        if (str30 != "OK")
                        {
                            str29 = class2.method_5("SELECT Text1 FROM ResidText where ID = 1");
                            str35 = class2.method_5("SELECT Text7 FROM ResidText where ID = 1");
                            str31 = class2.method_5("SELECT Text3 FROM ResidText where ID = 1");
                            str32 = class2.method_5("SELECT Text4 FROM ResidText where ID = 1");
                            str33 = class2.method_5("SELECT Text5 FROM ResidText where ID = 1");
                            str34 = class2.method_5("SELECT Text6 FROM ResidText where ID = 1");
                            class5.method_0("update ResidText set Text1= N'" + Regex.Replace(str29 + "\r\n" + str30 + "\r\n" + str31 + "\r\n" + str32 + "\r\n" + str33 + "\r\n" + str34 + "\r\n" + str35, @"^\s+$[\r\n]*", "", RegexOptions.Multiline) + "',Text2= N'OK',Text3= N'',Text4= N'',Text5= N'',Text6= N'',Text7= N'' WHERE ID= 1 ");
                        }
                    }
                    catch
                    {
                    }
                }
            }
            catch (Exception exception10)
            {
                if (exception10.Message != "Column names in each table must be unique. Column name 'txt_ramz' in table 'Orders' is specified more than once.")
                {
                    MessageBox.Show(exception10.Message + "جداول مورد نظر ساخته نشد1");
                }
                if (exception10.Message != "Column names in each table must be unique. Column name 'guarantycom' in table 'Orders' is specified more than once.")
                {
                    MessageBox.Show(exception10.Message + "2جداول مورد نظر ساخته نشد");
                }
                if (exception10.Message != "Column names in each table must be unique. Column name 'Tick_manfi' in table 'Cash1' is specified more than once.")
                {
                    MessageBox.Show(exception10.Message + "3جداول مورد نظر ساخته نشد");
                }
                MessageBox.Show(exception10.Message + "خطا در ایجاد جداول دیتابیس");
            }
            string str37 = "tovzihpish";
            try
            {
                using (SqlCommand command29 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'tovzihpish' and column_name = 'sharh') BEGIN CREATE TABLE [dbo].[" + str37 + "]([ID] [int] IDENTITY(1,1) NOT NULL,[sharh] [nvarchar](max) ,[ess_id] [int] DEFAULT '0' ,[number1] [int] DEFAULT '0' ,[text1] [nvarchar](255) ,[nfloat1] [float] DEFAULT '0',[nfloat2] [float] DEFAULT '0',[Richtext2] [nvarchar](max),CONSTRAINT [pk_" + str37 + "] PRIMARY KEY CLUSTERED ([id] ASC)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]) ON [PRIMARY] END", new SqlConnection(Class2.string_1)))
                {
                    command29.Connection.Open();
                    command29.ExecuteNonQuery();
                    command29.Connection.Close();
                }
            }
            catch
            {
            }
            string str38 = "faktorkharid";
            try
            {
                using (SqlCommand command30 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'faktorkharid' and column_name = 'Com_Name') BEGIN CREATE TABLE [dbo].[" + str38 + "]([ID] [int] IDENTITY(1,1) NOT NULL,[Com_Name] [nvarchar](255) ,[Com_Count] [int] DEFAULT '0' ,[Com_Shop] [nvarchar](255) ,[Com_PDate] [nvarchar](255) ,[Com_PPrice] [float] DEFAULT '0',[Com_SPrice] [float] DEFAULT '0',[ComPPrice_Sum] [float] DEFAULT '0',[ComSPrice_Sum] [float] DEFAULT '0' ,[Barcode] [nvarchar](255),[Number1] [int] DEFAULT '0',[Tick1] [bit] DEFAULT '0',[Text1] [nvarchar](255) ,[Richtext1] [nvarchar](max),[Text2] [nvarchar](255) ,[Number2] [int] DEFAULT '0',[Number3] [int] DEFAULT '0',[Richtext2] [nvarchar](max),CONSTRAINT [pk_" + str38 + "] PRIMARY KEY CLUSTERED ([id] ASC)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]) ON [PRIMARY] END", new SqlConnection(Class2.string_1)))
                {
                    command30.Connection.Open();
                    command30.ExecuteNonQuery();
                    command30.Connection.Close();
                }
            }
            catch
            {
            }
            string str39 = "shfaktor";
            try
            {
                using (SqlCommand command31 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'faktorkharid' and column_name = 'id_faktor') BEGIN CREATE TABLE [dbo].[" + str39 + "]([ID] [int] IDENTITY(1,1) NOT NULL,[id_faktor] [int] DEFAULT '0' ,[sh_faktor] [nvarchar](255) ,[ctm_name] [nvarchar](255) ,[ctmid] [int] DEFAULT '0',[Com_PDate] [nvarchar](255) ,[Com_JPrice] [float] DEFAULT '0',[Number1] [int] DEFAULT '0',[Tick1] [bit] DEFAULT '0',[Tick2] [bit] DEFAULT '0',[Text1] [nvarchar](255) ,[Richtext1] [nvarchar](max),[Text2] [nvarchar](255) ,[Number3] [int] DEFAULT '0',[Richtext2] [nvarchar](max),CONSTRAINT [pk_" + str39 + "] PRIMARY KEY CLUSTERED ([id] ASC)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]) ON [PRIMARY] END", new SqlConnection(Class2.string_1)))
                {
                    command31.Connection.Open();
                    command31.ExecuteNonQuery();
                    command31.Connection.Close();
                }
            }
            catch
            {
            }
            string str40 = "khadamat";
            try
            {
                using (SqlCommand command32 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'khadamat' and column_name = 'id_khadamat') BEGIN CREATE TABLE [dbo].[" + str40 + "]([ID] [int] IDENTITY(1,1) NOT NULL,[id_khadamat] [int] DEFAULT '0',[khadamatname] [nvarchar](max) ,[id_order] [int] DEFAULT '0',[quantity1] [int] DEFAULT '0',[price] [float] DEFAULT '0',[sumprice] [float] DEFAULT '0',[chk_1] [bit] DEFAULT '0',[Txtname2] [nvarchar](255) ,[Number4] [int] DEFAULT '0',[Number5] [int] DEFAULT '0',[Number6] [float] DEFAULT '0',[Number7] [float] DEFAULT '0',CONSTRAINT [pk_" + str40 + "] PRIMARY KEY CLUSTERED ([id] ASC)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]) ON [PRIMARY] END", new SqlConnection(Class2.string_1)))
                {
                    command32.Connection.Open();
                    command32.ExecuteNonQuery();
                    command32.Connection.Close();
                }
            }
            catch
            {
            }
            string str41 = "Comgroup";
            try
            {
                using (SqlCommand command33 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'Comgroup' and column_name = 'Groupname') BEGIN CREATE TABLE [dbo].[" + str41 + "]([ID] [int] IDENTITY(1,1) NOT NULL,[Firstid] [int] DEFAULT '0',[Groupname] [nvarchar](255) ,[Idfar] [int] DEFAULT '0',[Number1] [int] DEFAULT '0',[Txtname1] [nvarchar](255) ,[Number2] [int] DEFAULT '0',[Number3] [int] DEFAULT '0',[Txtname2] [nvarchar](255) ,[Number4] [int] DEFAULT '0',[Number5] [int] DEFAULT '0',[Number6] [int] DEFAULT '0',[Number7] [int] DEFAULT '0',CONSTRAINT [pk_" + str41 + "] PRIMARY KEY CLUSTERED ([Groupname] ASC)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]) ON [PRIMARY] END", new SqlConnection(Class2.string_1)))
                {
                    command33.Connection.Open();
                    command33.ExecuteNonQuery();
                    command33.Connection.Close();
                }
            }
            catch
            {
            }
            string str42 = "usersetting";
            try
            {
                using (SqlCommand command34 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'usersetting' and column_name = 'OrderIndex') BEGIN CREATE TABLE [dbo].[" + str42 + "]([ID] [int] IDENTITY(1,1) NOT NULL,[OrderIndex] [int] NOT NULL DEFAULT '0',[OrderName] [nvarchar](255) NOT NULL,[Orderidasli] [int] NOT NULL DEFAULT '0',[TahvilIndex] [int] NOT NULL DEFAULT '0',[TahvilName] [nvarchar](255) NOT NULL,[Tahvilidasli] [int] NOT NULL DEFAULT '0',[TamirIndex] [int] NOT NULL DEFAULT '0',[TamirName] [nvarchar](255) NOT NULL,[Tamiridasli] [int] NOT NULL DEFAULT '0',[UserIndex1] [int] NOT NULL DEFAULT '0',[UserIndex2] [int] NOT NULL DEFAULT '0',[UserIndex3] [int] NOT NULL DEFAULT '0',[UserIndex4] [int] NOT NULL DEFAULT '0',[UserIndex5] [int] NOT NULL DEFAULT '0',[UserIndex6] [int] NOT NULL DEFAULT '0',[UserIndex7] [int] NOT NULL DEFAULT '0',[UserIndex8] [int] NOT NULL DEFAULT '0',[UserIndex9] [int] NOT NULL DEFAULT '0',CONSTRAINT [pk_" + str42 + "] PRIMARY KEY CLUSTERED ([ID] ASC)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]) ON [PRIMARY] END", new SqlConnection(Class2.string_1)))
                {
                    command34.Connection.Open();
                    command34.ExecuteNonQuery();
                    command34.Connection.Close();
                }
                int num7 = 0;
                try
                {
                    num7 = Convert.ToInt32(class2.method_5("SELECT COUNT(*) FROM usersetting"));
                }
                catch
                {
                    num7 = 0;
                }
                if (num7 == 0)
                {
                    string str43 = "";
                    string str44 = "";
                    string str45 = "";
                    for (int j = 0; j < 30; j++)
                    {
                        switch (j)
                        {
                            case 0:
                                str43 = "کد سفارش";
                                break;

                            case 7:
                                str43 = "سایر خدمات";
                                break;

                            case 13:
                                str43 = "تاریخ تعمیر";
                                break;

                            case 0x13:
                                str43 = "بارکد";
                                break;

                            case 1:
                                str43 = "کد مشتری";
                                break;

                            case 8:
                                str43 = "کد تعمیرکار";
                                break;

                            case 14:
                                str43 = "تاریخ تحویل";
                                break;

                            case 20:
                                str43 = "هزینه خدمات";
                                break;

                            case 2:
                                str43 = "نام مشتری";
                                break;

                            case 9:
                                str43 = "قطعات مصرفی";
                                break;

                            case 15:
                                str43 = "توضیحات";
                                break;

                            case 0x15:
                                str43 = "اجرت تعمیر و هزینه قطعات";
                                break;

                            case 3:
                                str43 = "مدل دستگاه";
                                break;

                            case 10:
                                str43 = "هزینه تعمیر";
                                break;

                            case 0x10:
                                str43 = "وضعیت تحویل";
                                break;

                            case 0x16:
                                str43 = "موعد تحویل";
                                break;

                            case 4:
                                str43 = "ایراد";
                                break;

                            case 11:
                                str43 = "ساعت ثبت";
                                break;

                            case 0x11:
                                str43 = "قفسه نگهداری";
                                break;

                            case 0x17:
                                str43 = "غیرقابل تعمیر";
                                break;

                            case 5:
                                str43 = "سریال دستگاه";
                                break;

                            case 12:
                                str43 = "تاریخ ثبت";
                                break;

                            case 0x12:
                                str43 = "پیش پرداخت";
                                break;

                            case 0x18:
                                str43 = "گروه دستگاه";
                                break;

                            case 0x19:
                                str43 = "اعلام هزینه";
                                break;

                            case 6:
                                str43 = "متعلقات";
                                break;
                        }
                        if (j == 0)
                        {
                            str44 = "کد سفارش";
                        }
                        if (j == 6)
                        {
                            str44 = "سایر خدمات";
                        }
                        if (j == 14)
                        {
                            str44 = "کد مشتری";
                        }
                        if (j == 7)
                        {
                            str44 = "ساعت ثبت";
                        }
                        if (j == 1)
                        {
                            str44 = "نام مشتری";
                        }
                        if (j == 8)
                        {
                            str44 = "تاریخ ثبت";
                        }
                        if (j == 2)
                        {
                            str44 = "مدل دستگاه";
                        }
                        if (j == 9)
                        {
                            str44 = "بارکد";
                        }
                        if (j == 3)
                        {
                            str44 = "ایراد";
                        }
                        if (j == 10)
                        {
                            str44 = "هزینه خدمات";
                        }
                        if (j == 4)
                        {
                            str44 = "سریال دستگاه";
                        }
                        if (j == 11)
                        {
                            str44 = "سفارش برگشت خورده";
                        }
                        if (j == 5)
                        {
                            str44 = "متعلقات";
                        }
                        if (j == 12)
                        {
                            str44 = "نوع دستگاه";
                        }
                        if (j == 13)
                        {
                            str44 = "موعد تحویل";
                        }
                        if (j == 0)
                        {
                            str45 = "کد سفارش";
                        }
                        if (j == 7)
                        {
                            str45 = "سریال دستگاه";
                        }
                        if (j == 13)
                        {
                            str45 = "بارکد";
                        }
                        if (j == 1)
                        {
                            str45 = "کد مشتری";
                        }
                        if (j == 8)
                        {
                            str45 = "تاریخ تعمیر";
                        }
                        if (j == 14)
                        {
                            str45 = "گروه دستگاه";
                        }
                        if (j == 2)
                        {
                            str45 = "نام مشتری";
                        }
                        if (j == 9)
                        {
                            str45 = "کد تعمیرکار";
                        }
                        if (j == 3)
                        {
                            str45 = "مدل دستگاه";
                        }
                        if (j == 10)
                        {
                            str45 = "توضیحات";
                        }
                        if (j == 4)
                        {
                            str45 = "ایراد";
                        }
                        if (j == 11)
                        {
                            str45 = "قفسه نگهداری";
                        }
                        if (j == 5)
                        {
                            str45 = "سایر خدمات";
                        }
                        if (j == 12)
                        {
                            str45 = "موعد تحویل";
                        }
                        if (j == 6)
                        {
                            str45 = "هزینه تعمیر";
                        }
                        class2.method_1(string.Concat(new object[] { 
                            "insert into usersetting ( OrderIndex, OrderName, Orderidasli, TahvilIndex, TahvilName, Tahvilidasli, TamirIndex, TamirName, Tamiridasli, UserIndex1, UserIndex2, UserIndex3, UserIndex4, UserIndex5, UserIndex6, UserIndex7, UserIndex8, UserIndex9) VALUES (", j, ", '", str43, "' , '", j, "', '", j, "','", str45, "' , '", j, "', '", j, "','", str44,
                            "' , '", j, "', '", j, "', '", j, "', '", j, "', '", j, "', '", j, "', '", j, "', '", j,
                            "', '", j, "', '", j, "')"
                        }));
                    }
                }
                Class4.int_0 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=1 "));
                Class4.int_1 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=2 "));
                Class4.int_2 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=3 "));
                Class4.int_3 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=4 "));
                Class4.int_4 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=5 "));
                Class4.int_5 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=6 "));
                Class4.int_6 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=7 "));
                Class4.int_7 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=8 "));
                Class4.int_8 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=9 "));
                Class4.int_9 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=10 "));
                Class4.int_10 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=11 "));
                Class4.int_11 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=12 "));
                Class4.int_12 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=13 "));
                Class4.int_13 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=14 "));
                Class4.int_14 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=15 "));
                Class4.int_15 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=16 "));
                Class4.qihrhGdcHn = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=17 "));
                Class4.int_16 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=18 "));
                Class4.int_17 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=19 "));
                Class4.int_18 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=20 "));
                Class4.int_19 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=21 "));
                Class4.VqQrwaIlAP = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=22 "));
                Class4.int_20 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=23 "));
                Class4.int_21 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=24 "));
                Class4.int_22 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=25 "));
                Class4.int_23 = Convert.ToInt32(class2.method_5("SELECT OrderIndex FROM usersetting where Id=26 "));
                Class4.int_25 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=1 "));
                Class4.int_26 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=2 "));
                Class4.int_27 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=3 "));
                Class4.int_28 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=4 "));
                Class4.int_29 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=5 "));
                Class4.int_30 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=6 "));
                Class4.int_31 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=7 "));
                Class4.int_32 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=8 "));
                Class4.int_33 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=9 "));
                Class4.int_34 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=10 "));
                Class4.int_35 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=11 "));
                Class4.int_36 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=12 "));
                Class4.int_37 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=13 "));
                Class4.int_38 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=14 "));
                Class4.int_39 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=15 "));
                Class4.int_40 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=16 "));
                Class4.int_41 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=17 "));
                Class4.int_42 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=18 "));
                Class4.int_43 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=19 "));
                Class4.int_44 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=20 "));
                Class4.int_45 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=21 "));
                Class4.ymMrDoScHr = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=22 "));
                Class4.int_46 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=23 "));
                Class4.int_47 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=24 "));
                Class4.PkErKlUeCf = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=25 "));
                Class4.int_48 = Convert.ToInt32(class2.method_5("SELECT Orderidasli FROM usersetting where ID=26 "));
                Class5.string_0 = class2.method_5("SELECT OrderName FROM usersetting where ID=1 ");
                Class5.string_1 = class2.method_5("SELECT OrderName FROM usersetting where ID=2 ");
                Class5.string_2 = class2.method_5("SELECT OrderName FROM usersetting where ID=3 ");
                Class5.string_3 = class2.method_5("SELECT OrderName FROM usersetting where ID=4 ");
                Class5.string_4 = class2.method_5("SELECT OrderName FROM usersetting where ID=5 ");
                Class5.string_5 = class2.method_5("SELECT OrderName FROM usersetting where ID=6 ");
                Class5.string_6 = class2.method_5("SELECT OrderName FROM usersetting where ID=7 ");
                Class5.string_7 = class2.method_5("SELECT OrderName FROM usersetting where ID=8 ");
                Class5.string_8 = class2.method_5("SELECT OrderName FROM usersetting where ID=9 ");
                Class5.string_9 = class2.method_5("SELECT OrderName FROM usersetting where ID=10 ");
                Class5.string_10 = class2.method_5("SELECT OrderName FROM usersetting where ID=11 ");
                Class5.string_11 = class2.method_5("SELECT OrderName FROM usersetting where ID=12 ");
                Class5.string_12 = class2.method_5("SELECT OrderName FROM usersetting where ID=13 ");
                Class5.string_13 = class2.method_5("SELECT OrderName FROM usersetting where ID=14 ");
                Class5.string_14 = class2.method_5("SELECT OrderName FROM usersetting where ID=15 ");
                Class5.string_15 = class2.method_5("SELECT OrderName FROM usersetting where ID=16 ");
                Class5.string_16 = class2.method_5("SELECT OrderName FROM usersetting where ID=17 ");
                Class5.string_17 = class2.method_5("SELECT OrderName FROM usersetting where ID=18 ");
                Class5.string_18 = class2.method_5("SELECT OrderName FROM usersetting where ID=19 ");
                Class5.string_19 = class2.method_5("SELECT OrderName FROM usersetting where ID=20 ");
                Class5.string_20 = class2.method_5("SELECT OrderName FROM usersetting where ID=21 ");
                Class5.string_21 = class2.method_5("SELECT OrderName FROM usersetting where ID=22 ");
                Class5.string_22 = class2.method_5("SELECT OrderName FROM usersetting where ID=23 ");
                Class5.string_23 = class2.method_5("SELECT OrderName FROM usersetting where ID=24 ");
                Class5.string_24 = class2.method_5("SELECT OrderName FROM usersetting where ID=25 ");
                Class5.string_25 = class2.method_5("SELECT OrderName FROM usersetting where ID=26 ");
                Class6.int_0 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=1 "));
                Class6.int_1 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=2 "));
                Class6.int_2 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=3 "));
                Class6.int_3 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=4 "));
                Class6.int_4 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=5 "));
                Class6.int_5 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=6 "));
                Class6.pfhTnkOliy = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=7 "));
                Class6.int_6 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=8 "));
                Class6.int_7 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=9 "));
                Class6.int_8 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=10 "));
                Class6.int_9 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=11 "));
                Class6.int_10 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=12 "));
                Class6.int_11 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=13 "));
                Class6.int_12 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=14 "));
                Class6.int_13 = Convert.ToInt32(class2.method_5("SELECT TamirIndex FROM usersetting where Id=15 "));
                Class6.int_26 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=1 "));
                Class6.int_27 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=2 "));
                Class6.int_28 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=3 "));
                Class6.int_29 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=4 "));
                Class6.int_30 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=5 "));
                Class6.int_31 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=6 "));
                Class6.int_32 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=7 "));
                Class6.rEwTdigKbc = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=8 "));
                Class6.int_33 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=9 "));
                Class6.int_34 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=10 "));
                Class6.int_35 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=11 "));
                Class6.int_36 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=12 "));
                Class6.int_37 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=13 "));
                Class6.int_38 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=14 "));
                Class6.int_39 = Convert.ToInt32(class2.method_5("SELECT Tamiridasli FROM usersetting where ID=15 "));
                Class7.string_0 = class2.method_5("SELECT TamirName FROM usersetting where ID=1 ");
                Class7.string_1 = class2.method_5("SELECT TamirName FROM usersetting where ID=2 ");
                Class7.string_2 = class2.method_5("SELECT TamirName FROM usersetting where ID=3 ");
                Class7.string_3 = class2.method_5("SELECT TamirName FROM usersetting where ID=4 ");
                Class7.string_4 = class2.method_5("SELECT TamirName FROM usersetting where ID=5 ");
                Class7.string_5 = class2.method_5("SELECT TamirName FROM usersetting where ID=6 ");
                Class7.string_6 = class2.method_5("SELECT TamirName FROM usersetting where ID=7 ");
                Class7.string_7 = class2.method_5("SELECT TamirName FROM usersetting where ID=8 ");
                Class7.string_8 = class2.method_5("SELECT TamirName FROM usersetting where ID=9 ");
                Class7.string_9 = class2.method_5("SELECT TamirName FROM usersetting where ID=10 ");
                Class7.string_10 = class2.method_5("SELECT TamirName FROM usersetting where ID=11 ");
                Class7.string_11 = class2.method_5("SELECT TamirName FROM usersetting where ID=12 ");
                Class7.string_12 = class2.method_5("SELECT TamirName FROM usersetting where ID=13 ");
                Class7.meqhCkhXa2 = class2.method_5("SELECT TamirName FROM usersetting where ID=14 ");
                Class7.string_13 = class2.method_5("SELECT TamirName FROM usersetting where ID=15 ");
                Class8.int_0 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=1 "));
                Class8.int_1 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=2 "));
                Class8.int_2 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=3 "));
                Class8.int_3 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=4 "));
                Class8.int_4 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=5 "));
                Class8.int_5 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=6 "));
                Class8.int_6 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=7 "));
                Class8.int_7 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=8 "));
                Class8.int_8 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=9 "));
                Class8.int_9 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=10 "));
                Class8.int_10 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=11 "));
                Class8.int_11 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=12 "));
                Class8.int_12 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=13 "));
                Class8.int_13 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=14 "));
                Class8.int_14 = Convert.ToInt32(class2.method_5("SELECT TahvilIndex FROM usersetting where Id=15 "));
                Class8.int_25 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=1 "));
                Class8.int_26 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=2 "));
                Class8.int_27 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=3 "));
                Class8.int_28 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=4 "));
                Class8.int_29 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=5 "));
                Class8.int_30 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=6 "));
                Class8.int_31 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=7 "));
                Class8.int_32 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=8 "));
                Class8.int_33 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=9 "));
                Class8.int_34 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=10 "));
                Class8.int_35 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=11 "));
                Class8.int_36 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=12 "));
                Class8.int_37 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=13 "));
                Class8.int_38 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=14 "));
                Class8.int_39 = Convert.ToInt32(class2.method_5("SELECT Tahvilidasli FROM usersetting where ID=15 "));
                Class9.string_0 = class2.method_5("SELECT TahvilName FROM usersetting where ID=1 ");
                Class9.string_1 = class2.method_5("SELECT TahvilName FROM usersetting where ID=2 ");
                Class9.string_2 = class2.method_5("SELECT TahvilName FROM usersetting where ID=3 ");
                Class9.string_3 = class2.method_5("SELECT TahvilName FROM usersetting where ID=4 ");
                Class9.string_4 = class2.method_5("SELECT TahvilName FROM usersetting where ID=5 ");
                Class9.string_5 = class2.method_5("SELECT TahvilName FROM usersetting where ID=6 ");
                Class9.string_6 = class2.method_5("SELECT TahvilName FROM usersetting where ID=7 ");
                Class9.string_7 = class2.method_5("SELECT TahvilName FROM usersetting where ID=8 ");
                Class9.string_8 = class2.method_5("SELECT TahvilName FROM usersetting where ID=9 ");
                Class9.string_9 = class2.method_5("SELECT TahvilName FROM usersetting where ID=10 ");
                Class9.string_10 = class2.method_5("SELECT TahvilName FROM usersetting where ID=11 ");
                Class9.string_11 = class2.method_5("SELECT TahvilName FROM usersetting where ID=12 ");
                Class9.string_12 = class2.method_5("SELECT TahvilName FROM usersetting where ID=13 ");
                Class9.string_13 = class2.method_5("SELECT TahvilName FROM usersetting where ID=14 ");
                Class9.string_14 = class2.method_5("SELECT TahvilName FROM usersetting where ID=15 ");
            }
            catch (Exception exception11)
            {
                MessageBox.Show(exception11.Message);
            }
            SqlTransaction transaction = null;
            SqlConnection connection7 = new SqlConnection {
                ConnectionString = Class2.string_1
            };
            SqlCommand command35 = new SqlCommand {
                Connection = connection7
            };
            connection7.Open();
            transaction = connection7.BeginTransaction(IsolationLevel.RepeatableRead);
            SqlDataReader reader = null;
            int num9 = 0;
            try
            {
                num9 = Convert.ToInt32(class2.method_5("SELECT COUNT(*) FROM ZTabel1 "));
            }
            catch
            {
                num9 = 0;
            }
            if (num9 <= 0)
            {
                try
                {
                    class2.method_1(string.Concat(new object[] { "insert into ZTabel1 (Tick1, Tick2, Tick3, Tick4,Tick5) VALUES (N'", 0, "', N'", 0, "', '", 0, "', N'", 0, "', '", 0, "')" }));
                }
                catch
                {
                }
            }
            bool flag2 = false;
            try
            {
                flag2 = Convert.ToBoolean(class2.method_5("SELECT Tick6 FROM Shop where ID = 1 "));
            }
            catch
            {
                flag2 = false;
            }
            if (!flag2)
            {
                string path = Application.StartupPath + @"\databack.bak";
                try
                {
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                    this.Cursor = Cursors.WaitCursor;
                    this.Refresh();
                    SqlCommand command36 = new SqlCommand {
                        Connection = new SqlConnection(Class2.string_1)
                    };
                    command36.Connection.Open();
                    string database = command36.Connection.Database;
                    command36.Connection.Close();
                    SqlConnection.ClearAllPools();
                    string str47 = "BACKUP DATABASE n_hesabdata TO DISK='" + path + "'";
                    command36.Connection = new SqlConnection(Class2.string_1);
                    command36.Connection.Open();
                    command36.CommandText = str47;
                    command36.ExecuteNonQuery();
                    command36.Connection.Close();
                    this.Refresh();
                    this.Cursor = Cursors.Arrow;
                }
                catch (Exception exception12)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception12.Message + "خطا در پشتیبان گیری", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    Application.Exit();
                    return;
                }
                this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
                this.liabilityCreditTableAdapter_0.Fill(this.databaseDataSet_0.LiabilityCredit);
                this.repairmanTableAdapter_0.Fill(this.databaseDataSet_0.Repairman);
                this.monitorTableAdapter_0.Fill(this.databaseDataSet_0.Monitor);
                this.cash1TableAdapter_0.Fill(this.databaseDataSet_0.Cash1);
                try
                {
                    this.bindingSource_3.Filter = string.Format("Convert(Number1, 'System.String') LIKE '99999' ", new object[0]);
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                }
                catch
                {
                }
                if (this.dataGridView1.RowCount > 0)
                {
                    Class13.Class14 class6 = new Class13.Class14();
                    for (int k = 0; k < this.dataGridView1.Rows.Count; k++)
                    {
                        int num11 = Convert.ToInt32(this.dataGridView1.Rows[k].Cells[0].Value);
                        string str48 = this.dataGridView1.Rows[k].Cells[1].Value.ToString();
                        string str49 = this.dataGridView1.Rows[k].Cells[3].Value.ToString();
                        string str50 = this.dataGridView1.Rows[k].Cells[2].Value.ToString();
                        if ((str49 == "") | (str49 == null))
                        {
                            class6.method_0(string.Concat(new object[] { "update Repairman set Text2= N'", str48, "' WHERE ID=", num11 }));
                        }
                        if ((str50 == "") | (str50 == null))
                        {
                            class6.method_0(string.Concat(new object[] { "update Repairman set Text1= N'", str48, "' WHERE ID=", num11 }));
                        }
                    }
                }
                int num12 = 0;
                try
                {
                    string str51 = "";
                    string str52 = "";
                    PersianCalendar calendar2 = new PersianCalendar();
                    string str53 = "";
                    string str54 = "";
                    int num13 = calendar2.GetMonth(DateTime.Now);
                    int num14 = calendar2.GetDayOfMonth(DateTime.Now);
                    if (num13 < 10)
                    {
                        str53 = "0";
                    }
                    if (num14 < 10)
                    {
                        str54 = "0";
                    }
                    str51 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str53, calendar2.GetMonth(DateTime.Now), "/", str54, calendar2.GetDayOfMonth(DateTime.Now) });
                    str52 = DateTime.Now.ToString("T");
                    string str56 = "0";
                    string str57 = "0";
                    double num15 = 0.0;
                    double num17 = 0.0;
                    try
                    {
                        if (Convert.ToInt32(class2.method_5("SELECT COUNT(*) FROM LiabilityCredit ")) == 0)
                        {
                            str56 = class2.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 2, "' Or Type = '", 13, "' Or Type = '", 4, "' Or Type = '", 20, "' " }));
                            str57 = class2.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 1, "' Or Type = '", 3, "' Or Type = '", 9, "' Or Type = '", 0x63, "' Or Type = '", 10, "'  " }));
                            if ((str56 == "") | (str56 == null))
                            {
                                str56 = "0";
                            }
                            if ((str57 == "") | (str57 == null))
                            {
                                str57 = "0";
                            }
                            num15 = Convert.ToDouble(str56);
                            num17 = Convert.ToDouble(str57) - num15;
                            string str58 = "99999";
                            double num19 = 0.0;
                            double num20 = Convert.ToDouble(class2.method_5("SELECT TMoney FROM Cash1 where ID = 1 "));
                            try
                            {
                                num19 = Convert.ToDouble(class2.method_5("SELECT Sum(TMoney) FROM Cash1 where Number1=N'" + str58 + "'"));
                            }
                            catch (Exception)
                            {
                                num19 = 0.0;
                            }
                            double num21 = (num17 - num20) - num19;
                            if (num21 > 0.0)
                            {
                                class2.method_1(string.Concat(new object[] { "insert into LiabilityCredit (Payment_Date, Receipt_Date, Ctm_fullname, Amount,Ctm_ID) VALUES (N'", str51, "', N'", str52, "', 'جمع کل برداشت ها قبل از آپدیت به نسخه 8.0.0 ', '", num21, "', '2' )" }));
                            }
                            if (num21 < 0.0)
                            {
                                num21 *= -1.0;
                                class2.method_1(string.Concat(new object[] { "insert into LiabilityCredit (Payment_Date, Receipt_Date, Ctm_fullname, Amount,Ctm_ID) VALUES (N'", str51, "', N'", str52, "', 'جمع کل واریزها قبل از آپدیت به نسخه 8.0.0 ', '", num21, "', '1' )" }));
                            }
                            if (num21 == 0.0)
                            {
                                class2.method_1(string.Concat(new object[] { "insert into LiabilityCredit (Payment_Date, Receipt_Date, Ctm_fullname, Amount,Ctm_ID) VALUES (N'", str51, "', N'", str52, "', 'جمع کل واریزها قبل از آپدیت به نسخه 8.0.0 ', '", num21, "', '1' )" }));
                            }
                        }
                    }
                    catch (Exception exception13)
                    {
                        num12 = 11;
                        MessageBox.Show(exception13.Message + "     خطا در محاسبه واریزی های قبلی");
                    }
                    this.liabilityCreditTableAdapter_0.Fill(this.databaseDataSet_0.LiabilityCredit);
                    try
                    {
                        SqlConnection connection8 = new SqlConnection(Class2.string_1);
                        try
                        {
                            using (connection8 = new SqlConnection(Class2.string_1))
                            {
                                SqlCommand command37 = new SqlCommand("UPDATE CashAccount SET Tick1 = N'" + 0 + "',Text1= N''  WHERE Tick1 is null   ; ", connection8);
                                connection8.Open();
                                command37.ExecuteNonQuery();
                                connection8.Close();
                            }
                        }
                        catch
                        {
                            connection8.Close();
                        }
                        this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
                        this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    }
                    catch
                    {
                    }
                    try
                    {
                        int num39;
                        double num40;
                        double num41;
                        double num42;
                        try
                        {
                            this.bindingSource_1.Filter = string.Format(string.Concat(new object[] { " Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' Or Type = '", 20, "' " }), new object[0]);
                        }
                        catch
                        {
                            num12 = 11;
                            MessageBox.Show("خطای فیلتر تراکنش های صندوق");
                        }
                        int num22 = Convert.ToInt32(class2.method_5("SELECT COUNT(*) FROM cashaccount"));
                        if (this.dgv_Ctm.RowCount > 0)
                        {
                            reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection7) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                reader[0].ToString();
                            }
                            reader.Close();
                            if (Convert.ToInt32(this.dgv_Ctm.Rows[0].Cells[3].Value) != 0)
                            {
                                command35.CommandText = "update CashAccount set Bestankar= N'" + 0 + "' ";
                                command35.Transaction = transaction;
                                command35.ExecuteNonQuery();
                                for (int m = 0; m < this.dgv_Ctm.Rows.Count; m++)
                                {
                                    int num24 = Convert.ToInt32(this.dgv_Ctm.Rows[m].Cells[0].Value);
                                    string str59 = this.dgv_Ctm.Rows[m].Cells[3].Value.ToString();
                                    command35.CommandText = string.Concat(new object[] { "update CashAccount set Bestankar= N'", str59, "',Amount= '0' WHERE ID=", num24 });
                                    command35.Transaction = transaction;
                                    command35.ExecuteNonQuery();
                                }
                                transaction.Commit();
                                connection7.Close();
                            }
                        }
                        else if (num22 > 0)
                        {
                            command35.CommandText = "update CashAccount set Bestankar= N'" + 0 + "' ";
                            command35.Transaction = transaction;
                            command35.ExecuteNonQuery();
                            transaction.Commit();
                            connection7.Close();
                        }
                        try
                        {
                            connection7.Close();
                        }
                        catch
                        {
                        }
                        this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
                        this.bindingSource_1.Filter = string.Format(" Tick1 = 0 or Tick1 = 1 or Tick1 is null ", new object[0]);
                        this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                        connection7.Open();
                        transaction = connection7.BeginTransaction(IsolationLevel.RepeatableRead);
                        if (this.dgv_Ctm.RowCount <= 0)
                        {
                            goto Label_3DF3;
                        }
                        double num25 = 0.0;
                        try
                        {
                            num25 = Convert.ToDouble(this.dgv_Ctm.Rows[0].Cells[9].Value);
                        }
                        catch
                        {
                            num25 = 0.0;
                        }
                        if (num25 != 0.0)
                        {
                            goto Label_3DF3;
                        }
                        command35.CommandText = "update CashAccount set Mandeh_Final= N'" + 0 + "' ";
                        command35.Transaction = transaction;
                        command35.ExecuteNonQuery();
                        double num26 = 0.0;
                        double num27 = 0.0;
                        double num28 = 0.0;
                        double num29 = 0.0;
                        double num30 = 0.0;
                        double num31 = 0.0;
                        double num32 = 0.0;
                        double num33 = 0.0;
                        double num34 = 0.0;
                        double num35 = 0.0;
                        double num36 = 0.0;
                        string str60 = "";
                        string str61 = "";
                        string str62 = "";
                        string str63 = "";
                        string str64 = "";
                        string str65 = "";
                        string str66 = "";
                        string str67 = "";
                        string str68 = "";
                        string str69 = "";
                        if (this.dataGridView2.RowCount > 0)
                        {
                            for (int n = 0; n < this.dataGridView2.Rows.Count; n++)
                            {
                                string str70 = this.dataGridView2.Rows[n].Cells[5].Value.ToString();
                                switch (n)
                                {
                                    case 0:
                                        str60 = str70;
                                        break;

                                    case 1:
                                        str61 = str70;
                                        break;

                                    case 2:
                                        str62 = str70;
                                        break;

                                    case 3:
                                        str63 = str70;
                                        break;

                                    case 4:
                                        str64 = str70;
                                        break;

                                    case 5:
                                        str65 = str70;
                                        break;

                                    case 6:
                                        str66 = str70;
                                        break;

                                    case 7:
                                        str67 = str70;
                                        break;

                                    case 8:
                                        str68 = str70;
                                        break;

                                    case 9:
                                        str69 = str70;
                                        break;
                                }
                            }
                        }
                        int num38 = 0;
                    Label_3A33:
                        if (num38 >= this.dgv_Ctm.Rows.Count)
                        {
                            goto Label_3DF3;
                        }
                        if (this.dgv_Ctm.RowCount > 0)
                        {
                            num39 = Convert.ToInt32(this.dgv_Ctm.Rows[num38].Cells[0].Value);
                            if (!Convert.ToBoolean(this.dgv_Ctm.Rows[num38].Cells[7].Value))
                            {
                                string str71 = this.dgv_Ctm.Rows[num38].Cells[3].Value.ToString();
                                string str72 = this.dgv_Ctm.Rows[num38].Cells[4].Value.ToString();
                                num40 = 0.0;
                                num41 = 0.0;
                                try
                                {
                                    num40 = Convert.ToDouble(str71);
                                }
                                catch
                                {
                                    num40 = 0.0;
                                }
                                try
                                {
                                    num41 = Convert.ToDouble(str72);
                                    goto Label_3D73;
                                }
                                catch
                                {
                                    num41 = 0.0;
                                    goto Label_3D73;
                                }
                            }
                            string str73 = this.dgv_Ctm.Rows[num38].Cells[10].Value.ToString();
                            string str74 = this.dgv_Ctm.Rows[num38].Cells[3].Value.ToString();
                            string str75 = this.dgv_Ctm.Rows[num38].Cells[4].Value.ToString();
                            double num43 = 0.0;
                            double num44 = 0.0;
                            try
                            {
                                num43 = Convert.ToDouble(str74);
                            }
                            catch
                            {
                                num43 = 0.0;
                            }
                            try
                            {
                                num44 = Convert.ToDouble(str75);
                            }
                            catch
                            {
                                num44 = 0.0;
                            }
                            double num45 = 0.0;
                            if (str73 == str60)
                            {
                                num45 = (num43 - num44) + num27;
                                num27 = num45;
                            }
                            if (str73 == str61)
                            {
                                num45 = (num43 - num44) + num28;
                                num28 = num45;
                            }
                            if (str73 == str62)
                            {
                                num45 = (num43 - num44) + num29;
                                num29 = num45;
                            }
                            if (str73 == str63)
                            {
                                num45 = (num43 - num44) + num30;
                                num30 = num45;
                            }
                            if (str73 == str64)
                            {
                                num45 = (num43 - num44) + num31;
                                num31 = num45;
                            }
                            if (str73 == str65)
                            {
                                num45 = (num43 - num44) + num32;
                                num32 = num45;
                            }
                            if (str73 == str66)
                            {
                                num45 = (num43 - num44) + num33;
                                num33 = num45;
                            }
                            if (str73 == str67)
                            {
                                num45 = (num43 - num44) + num34;
                                num34 = num45;
                            }
                            if (str73 == str68)
                            {
                                num45 = (num43 - num44) + num35;
                                num35 = num45;
                            }
                            if (str73 == str69)
                            {
                                num45 = (num43 - num44) + num36;
                                num36 = num45;
                            }
                            command35.CommandText = string.Concat(new object[] { "update CashAccount set Mandeh_Final= N'", num45, "' WHERE ID=", num39 });
                            command35.Transaction = transaction;
                            command35.ExecuteNonQuery();
                        }
                    Label_3D68:
                        num38++;
                        goto Label_3A33;
                    Label_3D73:
                        num42 = (num40 - num41) + num26;
                        num26 = num42;
                        command35.CommandText = string.Concat(new object[] { "update CashAccount set Mandeh_Final= N'", num42, "' WHERE ID=", num39 });
                        command35.Transaction = transaction;
                        command35.ExecuteNonQuery();
                        goto Label_3D68;
                    }
                    catch (Exception exception14)
                    {
                        num12 = 11;
                        MessageBox.Show(exception14.Message + "خطا در آپدیت مانده صندوق");
                    }
                Label_3DF3:
                    if (Convert.ToInt32(class2.method_5("SELECT COUNT(*) FROM LiabilityCredit")) > 0)
                    {
                        string str76 = class2.method_5("SELECT MAX(ID) FROM LiabilityCredit");
                        if (class2.method_5("SELECT Payment_Date FROM LiabilityCredit where id= N'" + str76 + "'") != "closed")
                        {
                            double num47 = 0.0;
                            int num48 = 0;
                            reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection7) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num48 = Convert.ToInt32(reader[0]);
                            }
                            reader.Close();
                            if (num48 > 0)
                            {
                                string str78 = "";
                                double num49 = 0.0;
                                try
                                {
                                    reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection7) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        str78 = reader[0].ToString();
                                    }
                                    reader.Close();
                                    reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str78 + " ", connection7) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        num49 = Convert.ToDouble(reader["Mandeh_Final"]);
                                    }
                                    reader.Close();
                                }
                                catch
                                {
                                    reader.Close();
                                    num49 = 0.0;
                                }
                                num47 = Convert.ToDouble(num49);
                            }
                            try
                            {
                                for (int num50 = 0; num50 < this.dgv_TotalOrder.Rows.Count; num50++)
                                {
                                    if (this.dgv_TotalOrder.RowCount > 0)
                                    {
                                        string str79 = this.dgv_TotalOrder.Rows[num50].Cells[4].Value.ToString();
                                        string str80 = this.dgv_TotalOrder.Rows[num50].Cells[3].Value.ToString();
                                        string str81 = this.dgv_TotalOrder.Rows[num50].Cells[1].Value.ToString();
                                        string str82 = this.dgv_TotalOrder.Rows[num50].Cells[5].Value.ToString();
                                        string str83 = "0";
                                        string str84 = "0";
                                        string str85 = "0";
                                        if ((str82 == "0") | (str82 == "1"))
                                        {
                                            str83 = str79;
                                            str85 = "10";
                                        }
                                        else
                                        {
                                            str84 = str79;
                                            str85 = "20";
                                        }
                                        int num51 = (Convert.ToInt32(str82) + 2) * -1;
                                        num47 = (Convert.ToDouble(str83) - Convert.ToDouble(str84)) + num47;
                                        command35.CommandText = string.Concat(new object[] { 
                                            "insert into CashAccount (Date_1, Ctm_ID, ForB, Amount,Ctm_FullName, Bestankar,Mandeh_Final, Type, Tick1) VALUES (N'", str81, "', N'", num51, "', '", str80, "', '", str83, "', 'تراکنش صندوق', '", str84, "', '", num47, "', '", str85, "', '", 0,
                                            "' )"
                                        });
                                        command35.Transaction = transaction;
                                        command35.ExecuteNonQuery();
                                    }
                                }
                                transaction.Commit();
                                connection7.Close();
                                class2.method_1("insert into LiabilityCredit (Payment_Date, Receipt_Date, Ctm_fullname, Amount,Ctm_ID) VALUES (N'closed', N'closed', 'closed', '123', '123')");
                            }
                            catch (Exception exception15)
                            {
                                try
                                {
                                    if (transaction != null)
                                    {
                                        transaction.Rollback();
                                    }
                                }
                                catch
                                {
                                }
                                connection7.Close();
                                num12 = 11;
                                MessageBox.Show(exception15.Message + "خطا در انتقال تراکنش های صندوق");
                            }
                        }
                    }
                    new Class13.Class14().method_0("update Shop set Tick6='" + 1 + "' WHERE ID= 1 ");
                }
                catch (Exception exception16)
                {
                    num12 = 11;
                    MessageBox.Show(exception16.Message + "خطای غیر منتظره در آپدیت دیتابیس-با پشتیبانی نرم افزار تماس بگیرید");
                    connection7.Close();
                }
                try
                {
                    Class13.Class14 class8 = new Class13.Class14();
                    if (this.dataGridView3.RowCount > 0)
                    {
                        for (int num52 = 0; num52 < this.dataGridView3.Rows.Count; num52++)
                        {
                            try
                            {
                                int num53 = Convert.ToInt32(this.dataGridView3.Rows[num52].Cells[0].Value);
                                string str86 = class2.method_5("SELECT id_order FROM Monitor where id= N'" + num53 + "'").ToString();
                                string str87 = class2.method_5("SELECT Repairman_ID FROM Orders where id= N'" + str86 + "'").ToString();
                                class8.method_0(string.Concat(new object[] { "update Monitor set id_rprman= N'", str87, "' WHERE ID=", num53 }));
                            }
                            catch
                            {
                            }
                        }
                    }
                }
                catch
                {
                }
                if (num12 == 11)
                {
                    try
                    {
                        this.Cursor = Cursors.WaitCursor;
                        string str88 = Application.StartupPath + @"\databack.bak";
                        this.Refresh();
                        SqlCommand command42 = new SqlCommand {
                            Connection = new SqlConnection(Class2.string_1)
                        };
                        command42.Connection.Open();
                        command42.Connection.Close();
                        SqlConnection.ClearAllPools();
                        string str89 = "ALTER DATABASE n_hesabdata SET SINGLE_USER with ROLLBACK IMMEDIATE use master  RESTORE DATABASE n_hesabdata FROM DISK='" + str88 + "'WITH REPLACE";
                        command42.Connection = new SqlConnection(Class2.string_1);
                        command42.Connection.Open();
                        command42.CommandText = str89;
                        command42.ExecuteNonQuery();
                        command42.Connection.Close();
                        this.Refresh();
                        this.Cursor = Cursors.Arrow;
                    }
                    catch (Exception exception17)
                    {
                        MessageBox.Show(exception17.Message + "خطا در بازیابی", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        this.Cursor = Cursors.Arrow;
                    }
                    Application.Exit();
                    return;
                }
            }
            this.timer_0.Stop();
            this.timer_0.Enabled = false;
            base.Hide();
            Class1.bool_0 = smethod_0();
            SqlConnection connection10 = new SqlConnection {
                ConnectionString = Class2.string_1
            };
            SqlCommand selectCommand = new SqlCommand {
                CommandText = "select ID from Orders where Reg_Date Like '%1392' Or Reg_Date Like '%1393' Or Reg_Date Like '%1394' Or Reg_Date Like '%1395' Or Reg_Date Like '%1396' Or Reg_Date Like '%1397' Or Reg_Date Like '%1398' Or Reg_Date Like '%1399'  ",
                CommandType = CommandType.Text,
                Connection = connection10
            };
            SqlDataAdapter adapter3 = new SqlDataAdapter(selectCommand);
            DataTable dataTable = new DataTable();
            connection10.Open();
            adapter3.Fill(dataTable);
            SqlCommand command44 = new SqlCommand {
                CommandText = "select ID from Orders where Reg_Date Like '%-%' ",
                CommandType = CommandType.Text,
                Connection = connection10
            };
            SqlDataAdapter adapter4 = new SqlDataAdapter(command44);
            DataTable table4 = new DataTable();
            adapter4.Fill(table4);
            if ((dataTable != null) | (table4 != null))
            {
                if ((dataTable.Rows.Count > 0) | (table4.Rows.Count > 0))
                {
                    Class1.bool_1 = true;
                }
                else
                {
                    Class1.bool_1 = false;
                }
            }
            connection10.Close();
            new Frm_Asli().ShowDialog();
            Application.Exit();
        }
    }
}

