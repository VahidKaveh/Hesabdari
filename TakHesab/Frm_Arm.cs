namespace TakHesab
{
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.IO;
    using System.Windows.Forms;
    using TakHesab.DatabaseDataSetTableAdapters;

    public class Frm_Arm : Form
    {
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private Button button1;
        private Button button2;
        private Button button3;
        private DatabaseDataSet databaseDataSet_0;
        private IContainer icontainer_0;
        private MobileTypeTableAdapter mobileTypeTableAdapter_0;
        private OpenFileDialog openFileDialog_0;
        private OrdersTableAdapter ordersTableAdapter_0;
        private PictureBox pictureBox1;
        private ShopTableAdapter shopTableAdapter_0;
        private TextBox textBox1;

        public Frm_Arm()
        {
            Class16.AhRyqQNzr6TmT();
            this.InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Bitmap image = (Bitmap) this.pictureBox1.Image;
            MemoryStream stream = new MemoryStream();
            image.Save(stream, image.RawFormat);
            stream.GetBuffer();
            stream.Close();
        }

        private void button3_Click(object sender, EventArgs e)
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

        private void Frm_Arm_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void Frm_Arm_Load(object sender, EventArgs e)
        {
            this.mobileTypeTableAdapter_0.Fill(this.databaseDataSet_0.MobileType);
            this.shopTableAdapter_0.Fill(this.databaseDataSet_0.Shop);
            this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
            Image image = Image.FromFile("Arm.png");
            this.pictureBox1.Image = image;
            this.textBox1.Text = Application.StartupPath + @"\Arm.png";
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            this.textBox1 = new TextBox();
            this.button1 = new Button();
            this.openFileDialog_0 = new OpenFileDialog();
            this.pictureBox1 = new PictureBox();
            this.button2 = new Button();
            this.button3 = new Button();
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.shopTableAdapter_0 = new ShopTableAdapter();
            this.mobileTypeTableAdapter_0 = new MobileTypeTableAdapter();
            ((ISupportInitialize) this.pictureBox1).BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            base.SuspendLayout();
            this.textBox1.Location = new Point(9, 260);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new Size(0x16a, 20);
            this.textBox1.TabIndex = 1;
            this.button1.Location = new Point(0x89, 0xcc);
            this.button1.Name = "button1";
            this.button1.Size = new Size(0x6d, 50);
            this.button1.TabIndex = 2;
            this.button1.Text = "انتخاب آرم فروشگاه";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new EventHandler(this.button1_Click);
            this.openFileDialog_0.FileName = "openFileDialog1";
            this.pictureBox1.Location = new Point(0x89, 0x44);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(0x6c, 0x59);
            this.pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.button2.Location = new Point(0x89, 0x11e);
            this.button2.Name = "button2";
            this.button2.Size = new Size(0x6d, 0x21);
            this.button2.TabIndex = 3;
            this.button2.Text = "ثبت";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new EventHandler(this.button2_Click);
            this.button3.Location = new Point(0x16, 0x11e);
            this.button3.Name = "button3";
            this.button3.Size = new Size(0x6d, 0x21);
            this.button3.TabIndex = 6;
            this.button3.Text = "ثبت";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new EventHandler(this.button3_Click);
            this.bindingSource_2.DataMember = "MobileType";
            this.bindingSource_2.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            this.bindingSource_1.DataMember = "Shop";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.shopTableAdapter_0.ClearBeforeFill = true;
            this.mobileTypeTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x345, 0x144);
            base.ControlBox = false;
            base.Controls.Add(this.button3);
            base.Controls.Add(this.button2);
            base.Controls.Add(this.button1);
            base.Controls.Add(this.textBox1);
            base.Controls.Add(this.pictureBox1);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_Arm";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "انتخاب آرم فروشگاه";
            base.FormClosing += new FormClosingEventHandler(this.Frm_Arm_FormClosing);
            base.Load += new EventHandler(this.Frm_Arm_Load);
            ((ISupportInitialize) this.pictureBox1).EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

