namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;

    public class Frm_SbtDDCash : Form
    {
        private Button btn_Enseraf;
        private Button btn_Sabt;
        private Class2 class2_0;
        private ComboBox cmb_Ctm;
        private IContainer icontainer_0;
        private GroupBox iZirlhsSicc;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private RadioButton rdb_Repair;
        private RadioButton rdb_Saier;
        private RadioButton rdb_Sales;
        private TextBox txt_Cost;
        private TextBox txt_Date;
        private TextBox txt_MCash;

        public Frm_SbtDDCash()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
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

        private void Frm_SbtDDCash_Load(object sender, EventArgs e)
        {
            try
            {
                this.class2_0.method_3("SELECT FName + ' ' + LName + '/' + TPhone AS Fullname FROM Customers", this.cmb_Ctm);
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
                long num3 = Convert.ToInt64(this.class2_0.method_5("SELECT TMoney FROM Cash1 where ID= 1  "));
                this.txt_MCash.Text = Convert.ToString(num3);
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void InitializeComponent()
        {
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.txt_Date = new TextBox();
            this.txt_Cost = new TextBox();
            this.iZirlhsSicc = new GroupBox();
            this.rdb_Saier = new RadioButton();
            this.rdb_Sales = new RadioButton();
            this.rdb_Repair = new RadioButton();
            this.cmb_Ctm = new ComboBox();
            this.btn_Sabt = new Button();
            this.btn_Enseraf = new Button();
            this.txt_MCash = new TextBox();
            this.label6 = new Label();
            this.iZirlhsSicc.SuspendLayout();
            base.SuspendLayout();
            this.label2.AutoSize = true;
            this.label2.Location = new Point(0x1a8, 0x11);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x42, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "نام مشتری";
            this.label3.AutoSize = true;
            this.label3.Location = new Point(0xeb, 0x10);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x1d, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "مبلغ";
            this.label4.AutoSize = true;
            this.label4.Location = new Point(0x5b, 0x10);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x21, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "تاریخ";
            this.label5.AutoSize = true;
            this.label5.Location = new Point(430, 0x38);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x21, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "بابت:";
            this.txt_Date.Location = new Point(6, 14);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.ReadOnly = true;
            this.txt_Date.Size = new Size(0x52, 0x15);
            this.txt_Date.TabIndex = 5;
            this.txt_Date.TabStop = false;
            this.txt_Date.TextAlign = HorizontalAlignment.Center;
            this.txt_Cost.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Cost.Location = new Point(0x92, 14);
            this.txt_Cost.Name = "txt_Cost";
            this.txt_Cost.Size = new Size(0x56, 0x15);
            this.txt_Cost.TabIndex = 2;
            this.txt_Cost.TextAlign = HorizontalAlignment.Center;
            this.txt_Cost.TextChanged += new EventHandler(this.txt_Cost_TextChanged);
            this.txt_Cost.KeyPress += new KeyPressEventHandler(this.txt_Cost_KeyPress);
            this.iZirlhsSicc.Controls.Add(this.rdb_Saier);
            this.iZirlhsSicc.Controls.Add(this.rdb_Sales);
            this.iZirlhsSicc.Controls.Add(this.rdb_Repair);
            this.iZirlhsSicc.Controls.Add(this.cmb_Ctm);
            this.iZirlhsSicc.Controls.Add(this.txt_Date);
            this.iZirlhsSicc.Controls.Add(this.label4);
            this.iZirlhsSicc.Controls.Add(this.txt_Cost);
            this.iZirlhsSicc.Controls.Add(this.label3);
            this.iZirlhsSicc.Controls.Add(this.label2);
            this.iZirlhsSicc.Controls.Add(this.label5);
            this.iZirlhsSicc.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iZirlhsSicc.Location = new Point(5, 4);
            this.iZirlhsSicc.Name = "groupBox1";
            this.iZirlhsSicc.Size = new Size(0x1ef, 100);
            this.iZirlhsSicc.TabIndex = 0;
            this.iZirlhsSicc.TabStop = false;
            this.rdb_Saier.AutoSize = true;
            this.rdb_Saier.Location = new Point(160, 0x36);
            this.rdb_Saier.Name = "rdb_Saier";
            this.rdb_Saier.Size = new Size(0x33, 0x11);
            this.rdb_Saier.TabIndex = 5;
            this.rdb_Saier.Text = "سایر";
            this.rdb_Saier.UseVisualStyleBackColor = true;
            this.rdb_Sales.AutoSize = true;
            this.rdb_Sales.Location = new Point(0xe4, 0x36);
            this.rdb_Sales.Name = "rdb_Sales";
            this.rdb_Sales.Size = new Size(0x59, 0x11);
            this.rdb_Sales.TabIndex = 4;
            this.rdb_Sales.Text = "فروش قطعه";
            this.rdb_Sales.UseVisualStyleBackColor = true;
            this.rdb_Repair.AutoSize = true;
            this.rdb_Repair.Checked = true;
            this.rdb_Repair.Location = new Point(330, 0x36);
            this.rdb_Repair.Name = "rdb_Repair";
            this.rdb_Repair.Size = new Size(0x5e, 0x11);
            this.rdb_Repair.TabIndex = 3;
            this.rdb_Repair.TabStop = true;
            this.rdb_Repair.Text = "تعمیر دستگاه";
            this.rdb_Repair.UseVisualStyleBackColor = true;
            this.cmb_Ctm.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.cmb_Ctm.FormattingEnabled = true;
            this.cmb_Ctm.Location = new Point(0x113, 14);
            this.cmb_Ctm.Name = "cmb_Ctm";
            this.cmb_Ctm.Size = new Size(0x92, 0x15);
            this.cmb_Ctm.TabIndex = 1;
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.btn_Sabt.Location = new Point(0x57, 110);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x4b, 30);
            this.btn_Sabt.TabIndex = 6;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.UseVisualStyleBackColor = true;
            this.btn_Sabt.Click += new EventHandler(this.lIyrRovfZwK);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.DialogResult = DialogResult.Cancel;
            this.btn_Enseraf.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.btn_Enseraf.Location = new Point(7, 110);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 30);
            this.btn_Enseraf.TabIndex = 7;
            this.btn_Enseraf.Text = "انصراف";
            this.btn_Enseraf.UseVisualStyleBackColor = true;
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.txt_MCash.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_MCash.Location = new Point(0x134, 110);
            this.txt_MCash.Name = "txt_MCash";
            this.txt_MCash.ReadOnly = true;
            this.txt_MCash.Size = new Size(0x5d, 0x15);
            this.txt_MCash.TabIndex = 11;
            this.txt_MCash.TabStop = false;
            this.txt_MCash.TextAlign = HorizontalAlignment.Center;
            this.txt_MCash.TextChanged += new EventHandler(this.txt_MCash_TextChanged);
            this.label6.AutoSize = true;
            this.label6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x193, 0x71);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x5b, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "موجودی صندوق";
            base.AcceptButton = this.btn_Sabt;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.CancelButton = this.btn_Enseraf;
            base.ClientSize = new Size(0x1f9, 0x90);
            base.ControlBox = false;
            base.Controls.Add(this.txt_MCash);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.label6);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.iZirlhsSicc);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_SbtDDCash";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت دریافت وجه نقد";
            base.Load += new EventHandler(this.Frm_SbtDDCash_Load);
            this.iZirlhsSicc.ResumeLayout(false);
            this.iZirlhsSicc.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void lIyrRovfZwK(object sender, EventArgs e)
        {
            if ((this.txt_Cost.Text == "") | (this.cmb_Ctm.Text == ""))
            {
                MessageBox.Show("لطفا تمامی فیلدها را کامل نمایید", "خطا", MessageBoxButtons.OK);
            }
            else
            {
                try
                {
                    string str = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                    int num = int.Parse(this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '/' + TPhone='" + this.cmb_Ctm.Text + "'"));
                    string str2 = "";
                    string str3 = "";
                    this.cmb_Ctm.Text = this.cmb_Ctm.Text.Remove(this.cmb_Ctm.Text.IndexOf('/'));
                    if (this.rdb_Repair.Checked)
                    {
                        str2 = "1";
                        str3 = "دریافت دستی بابت تعمیر دستگاه";
                    }
                    if (this.rdb_Sales.Checked)
                    {
                        str2 = "3";
                        str3 = "دریافت دستی بابت فروش کالا یا قطعه";
                    }
                    if (this.rdb_Saier.Checked)
                    {
                        str2 = "1";
                        str3 = "دریافت دستی بابت سایر خدمات";
                    }
                    long num3 = Convert.ToInt64(this.class2_0.method_5("SELECT TMoney FROM Cash1 where ID= 1  ")) + Convert.ToInt64(str);
                    this.class2_0.method_1(string.Concat(new object[] { "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Text1, Tick1) VALUES (", num, ", '", this.cmb_Ctm.Text, "', '", str, "', '", this.txt_Date.Text, "', '", str2, "', '", str3, "', '', N'", 0, "' )" }));
                    new Class13.Class14().method_0("update Cash1 set TMoney='" + Convert.ToString(num3) + "'  WHERE ID= 1 ");
                    MessageBox.Show("وجه مورد نظر به صندوق اضافه گردید");
                    long num4 = Convert.ToInt64(this.class2_0.method_5("SELECT TMoney FROM Cash1 where ID= 1  "));
                    this.txt_MCash.Text = Convert.ToString(num4);
                    this.cmb_Ctm.Text = "";
                    this.txt_Cost.Text = "";
                    this.rdb_Repair.Checked = true;
                }
                catch
                {
                    MessageBox.Show("ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void txt_Cost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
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
    }
}

