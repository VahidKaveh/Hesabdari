namespace TakHesab
{
    using DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Windows.Forms;

    public class Frm_Capture1 : Form
    {
        public static Bitmap _latestFrame;
        private Button btn_sbttasvir;
        private Button button1;
        private Button button2;
        private ComboBox comboBox1;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private int int_0;
        private Label label1;
        private Label label2;
        private LabelX labelX1;
        private PictureBox pictureBox1;
        private ComboBox snapshotResolutionsCombo;
        private string string_0;
        private TextBox textBox1;

        public Frm_Capture1()
        {
            Class16.AhRyqQNzr6TmT();
            this.string_0 = "";
            this.InitializeComponent();
        }

        private void btn_sbttasvir_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] buffer = this.method_0(this.textBox1.Text);
                SqlConnection connection = new SqlConnection(Class2.string_1);
                connection.Open();
                SqlCommand command = new SqlCommand("insert into Sowtitasviri (OLETasvir) values(@picdatabase1)", connection);
                command.Parameters.Add(new SqlParameter("@picdatabase1", buffer));
                command.ExecuteNonQuery();
                connection.Close();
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
                string str4 = DateTime.Now.ToString("T");
                string str5 = "تغییر آرم تعمیرگاه ";
                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str3 + "', N'" + str4 + "', N'" + str5 + "' )");
                MessageBox.Show("تصویر ذخیره شد");
                base.Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + " خطا در ثبت تصویر");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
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

        private void Frm_Capture1_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void Frm_Capture1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Capture1_Load(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Capture1));
            this.btn_sbttasvir = new Button();
            this.groupBox1 = new GroupBox();
            this.label2 = new Label();
            this.label1 = new Label();
            this.snapshotResolutionsCombo = new ComboBox();
            this.button2 = new Button();
            this.button1 = new Button();
            this.comboBox1 = new ComboBox();
            this.textBox1 = new TextBox();
            this.pictureBox1 = new PictureBox();
            this.labelX1 = new LabelX();
            this.groupBox1.SuspendLayout();
            ((ISupportInitialize) this.pictureBox1).BeginInit();
            base.SuspendLayout();
            this.btn_sbttasvir.BackColor = SystemColors.Control;
            this.btn_sbttasvir.Cursor = Cursors.Hand;
            this.btn_sbttasvir.Font = new Font("B Yekan", 9.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.btn_sbttasvir.Location = new Point(0x42, 0xa8);
            this.btn_sbttasvir.Name = "btn_sbttasvir";
            this.btn_sbttasvir.Size = new Size(0x4b, 0x1d);
            this.btn_sbttasvir.TabIndex = 0x3a;
            this.btn_sbttasvir.Text = "ذخیره تصویر";
            this.btn_sbttasvir.UseVisualStyleBackColor = false;
            this.btn_sbttasvir.Click += new EventHandler(this.btn_sbttasvir_Click);
            this.groupBox1.BackColor = Color.SandyBrown;
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.snapshotResolutionsCombo);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Location = new Point(-11, 0x263);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x361, 0x3e);
            this.groupBox1.TabIndex = 0x3d;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new EventHandler(this.groupBox1_Enter);
            this.label2.AutoSize = true;
            this.label2.Font = new Font("B Yekan", 9.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x300, 0x6f);
            this.label2.Name = "label2";
            this.label2.RightToLeft = RightToLeft.Yes;
            this.label2.Size = new Size(0x3a, 20);
            this.label2.TabIndex = 0x43;
            this.label2.Text = "رزولیشن:";
            this.label2.Visible = false;
            this.label1.AutoSize = true;
            this.label1.Font = new Font("B Yekan", 9.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x2df, 0x73);
            this.label1.Name = "label1";
            this.label1.RightToLeft = RightToLeft.Yes;
            this.label1.Size = new Size(0x51, 20);
            this.label1.TabIndex = 0x42;
            this.label1.Text = "انتخاب وب کم:";
            this.snapshotResolutionsCombo.FormattingEnabled = true;
            this.snapshotResolutionsCombo.Location = new Point(0x228, 0x70);
            this.snapshotResolutionsCombo.Name = "snapshotResolutionsCombo";
            this.snapshotResolutionsCombo.Size = new Size(0xd4, 0x15);
            this.snapshotResolutionsCombo.TabIndex = 0x41;
            this.snapshotResolutionsCombo.Visible = false;
            this.button2.Location = new Point(0x25, 0x70);
            this.button2.Name = "button2";
            this.button2.Size = new Size(0x4b, 0x17);
            this.button2.TabIndex = 0x40;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new EventHandler(this.button2_Click);
            this.button1.Location = new Point(0x76, 0x70);
            this.button1.Name = "button1";
            this.button1.Size = new Size(0x4b, 0x17);
            this.button1.TabIndex = 0x3f;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new EventHandler(this.button1_Click);
            this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new Font("Tahoma", 9.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new Point(0x207, 0x72);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new Size(0xd4, 0x18);
            this.comboBox1.TabIndex = 0x3e;
            this.textBox1.Location = new Point(0x1a, 0x13d);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new Size(0x1ff, 20);
            this.textBox1.TabIndex = 0x3e;
            this.pictureBox1.BackColor = Color.PaleGreen;
            this.pictureBox1.Cursor = Cursors.Hand;
            this.pictureBox1.Location = new Point(0x1a, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(150, 150);
            this.pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0x3f;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new EventHandler(this.pictureBox1_Click);
            this.labelX1.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderBottomColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderBottomWidth = 1;
            this.labelX1.BackgroundStyle.BorderColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderLeftColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderLeftWidth = 1;
            this.labelX1.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderRightColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderRightWidth = 1;
            this.labelX1.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderTopColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderTopWidth = 1;
            this.labelX1.BackgroundStyle.CornerType = eCornerType.Square;
            this.labelX1.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.labelX1.Location = new Point(0xb6, 12);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0xa1, 150);
            this.labelX1.TabIndex = 0x40;
            this.labelX1.Text = manager.GetString("labelX1.Text");
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            this.labelX1.Click += new EventHandler(this.labelX1_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = SystemColors.Control;
            base.ClientSize = new Size(0x15f, 0xc9);
            base.Controls.Add(this.labelX1);
            base.Controls.Add(this.pictureBox1);
            base.Controls.Add(this.textBox1);
            base.Controls.Add(this.btn_sbttasvir);
            base.Controls.Add(this.groupBox1);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Capture1";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "انتخاب آرم فروشگاه";
            base.FormClosing += new FormClosingEventHandler(this.Frm_Capture1_FormClosing);
            base.Load += new EventHandler(this.Frm_Capture1_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Capture1_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((ISupportInitialize) this.pictureBox1).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void labelX1_Click(object sender, EventArgs e)
        {
        }

        private byte[] method_0(string string_1)
        {
            FileInfo info = new FileInfo(string_1);
            long length = info.Length;
            FileStream input = new FileStream(string_1, FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(input);
            return reader.ReadBytes((int) length);
        }

        private void method_1(object sender, EventArgs e)
        {
            base.Close();
        }

        private void method_2(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog {
                Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp)|*.jpg; *.jpeg; *.gif; *.bmp"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                this.pictureBox1.Image = new Bitmap(dialog.FileName);
                this.textBox1.Text = dialog.FileName;
            }
        }

        public string Datadate1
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

        public int DataId
        {
            get
            {
                return this.int_0;
            }
            set
            {
                this.int_0 = value;
            }
        }
    }
}

