namespace TakHesab
{
    using System;
    using System.ComponentModel;
    using System.Data.Common;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Zwork : Form
    {
        private BackgroundWorker backgroundWorker_0;
        private Class2 class2_0;
        private RadButton Enseraf_btn;
        private RadButton EslahResid;
        private IContainer icontainer_0;
        private int int_0;
        private int int_1;
        private int int_2;
        private int int_3;
        private Label label1;
        private Timer timer_0;
        private Timer timer_1;
        private TextBox txt_Count;

        public Zwork()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void backgroundWorker_0_DoWork(object sender, DoWorkEventArgs e)
        {
        }

        private void backgroundWorker_0_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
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

        private void Enseraf_btn_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void EslahResid_Click(object sender, EventArgs e)
        {
            this.int_3 = Convert.ToInt32(this.class2_0.method_5("SELECT IDENT_CURRENT('Orders')"));
            MessageBox.Show(this.int_3.ToString());
            if (((this.txt_Count.Text == "") | (this.txt_Count.Text == null)) | (this.txt_Count.Text == "0"))
            {
                MessageBox.Show("عدد وارد شده صحیح نیست", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                this.int_1 = Convert.ToInt32(this.class2_0.method_5("SELECT COUNT(*) FROM Orders"));
                if (this.int_1 > 0)
                {
                    if (this.txt_Count.Text == "1")
                    {
                        this.int_2 = Convert.ToInt32(this.txt_Count.Text);
                    }
                    else
                    {
                        this.int_2 = Convert.ToInt32(this.txt_Count.Text) - 1;
                    }
                }
                else
                {
                    this.int_2 = Convert.ToInt32(this.txt_Count.Text);
                }
                try
                {
                    this.int_0 = Convert.ToInt32(this.class2_0.method_5("SELECT MAX(ID) FROM Orders"));
                }
                catch
                {
                    this.int_0 = 0;
                }
                if (Convert.ToInt32(this.txt_Count.Text) <= this.int_0)
                {
                    MessageBox.Show("عدد انتخابی شما باید بزرگتر از شماره آخرین رسید ثبت شده در بانک اطلاعاتی باشد\r\n شماره آخرین سفارش ثبت شده در بانک :  " + this.int_0, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    try
                    {
                        using (DbConnection connection = new SqlConnection(Class2.string_1))
                        {
                            connection.Open();
                            using (DbCommand command = new SqlCommand("DBCC CHECKIDENT('Orders', RESEED, " + this.int_2 + ");"))
                            {
                                command.Connection = connection;
                                command.ExecuteNonQuery();
                            }
                            connection.Close();
                            MessageBox.Show("تغییرات موردنظر با موفقیت ذخیره و اعمال شد");
                            base.Close();
                        }
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "  خطای غیرمنتظره");
                        base.Close();
                    }
                }
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            this.timer_0 = new Timer(this.icontainer_0);
            this.label1 = new Label();
            this.timer_1 = new Timer(this.icontainer_0);
            this.backgroundWorker_0 = new BackgroundWorker();
            this.txt_Count = new TextBox();
            this.EslahResid = new RadButton();
            this.Enseraf_btn = new RadButton();
            this.EslahResid.BeginInit();
            this.Enseraf_btn.BeginInit();
            base.SuspendLayout();
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.label1.AutoSize = true;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x59, 0x18);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x53, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "شروع از شماره:";
            this.timer_1.Tick += new EventHandler(this.timer_1_Tick);
            this.backgroundWorker_0.DoWork += new DoWorkEventHandler(this.backgroundWorker_0_DoWork);
            this.backgroundWorker_0.RunWorkerCompleted += new RunWorkerCompletedEventHandler(this.backgroundWorker_0_RunWorkerCompleted);
            this.txt_Count.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Count.Location = new Point(0x27, 0x34);
            this.txt_Count.Name = "txt_Count";
            this.txt_Count.RightToLeft = RightToLeft.No;
            this.txt_Count.Size = new Size(0xad, 30);
            this.txt_Count.TabIndex = 0x12;
            this.txt_Count.TextAlign = HorizontalAlignment.Center;
            this.txt_Count.TextChanged += new EventHandler(this.txt_Count_TextChanged);
            this.txt_Count.KeyPress += new KeyPressEventHandler(this.txt_Count_KeyPress);
            this.EslahResid.Cursor = Cursors.Hand;
            this.EslahResid.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.EslahResid.Location = new Point(0x27, 0x59);
            this.EslahResid.Name = "EslahResid";
            this.EslahResid.Size = new Size(0xad, 0x1f);
            this.EslahResid.TabIndex = 0x13;
            this.EslahResid.Text = "ذخیره";
            this.EslahResid.Click += new EventHandler(this.EslahResid_Click);
            this.Enseraf_btn.Cursor = Cursors.Hand;
            this.Enseraf_btn.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.Enseraf_btn.Location = new Point(0x27, 0x7e);
            this.Enseraf_btn.Name = "Enseraf_btn";
            this.Enseraf_btn.Size = new Size(0xad, 0x1f);
            this.Enseraf_btn.TabIndex = 20;
            this.Enseraf_btn.Text = "انصراف";
            this.Enseraf_btn.Click += new EventHandler(this.Enseraf_btn_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(250, 0xa5);
            base.Controls.Add(this.Enseraf_btn);
            base.Controls.Add(this.EslahResid);
            base.Controls.Add(this.txt_Count);
            base.Controls.Add(this.label1);
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Zwork";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "تنظیم شماره رسید";
            base.FormClosing += new FormClosingEventHandler(this.Zwork_FormClosing);
            base.Load += new EventHandler(this.Zwork_Load);
            base.KeyDown += new KeyEventHandler(this.Zwork_KeyDown);
            base.Resize += new EventHandler(this.Zwork_Resize);
            this.EslahResid.EndInit();
            this.Enseraf_btn.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void method_0()
        {
            try
            {
                this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
                this.timer_0.Interval = 0x3e8;
                this.timer_0.Start();
            }
            catch
            {
            }
        }

        private void method_1(object sender, MouseEventArgs e)
        {
        }

        private void method_2(object sender, EventArgs e)
        {
            base.WindowState = FormWindowState.Minimized;
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            try
            {
                this.backgroundWorker_0.RunWorkerAsync();
            }
            catch
            {
            }
        }

        private void timer_1_Tick(object sender, EventArgs e)
        {
        }

        private void txt_Count_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Count_TextChanged(object sender, EventArgs e)
        {
        }

        private void Zwork_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void Zwork_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Zwork_Load(object sender, EventArgs e)
        {
        }

        private void Zwork_Resize(object sender, EventArgs e)
        {
        }
    }
}

