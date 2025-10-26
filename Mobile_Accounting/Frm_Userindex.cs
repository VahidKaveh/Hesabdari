namespace Mobile_Accounting
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using TakHesab.Properties;
    using Telerik.WinControls.UI;

    public class Frm_Userindex : Form
    {
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private RadButton btn_Sbt;
        private Button btn_tahvilDw;
        private RadButton btn_tahvilSv;
        private Button btn_tahvilUp;
        private Button btn_tamirDw;
        private RadButton btn_tamirSv;
        private Button btn_tamirUp;
        private Class2 class2_0;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridView dgv_tahvil;
        private DataGridView dgv_tamir;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private GroupBox groupBox6;
        private IContainer icontainer_0;
        private List<MyItem> list_0;
        private List<MyItem1> list_1;
        private List<MyItem2> list_2;
        private Button Pic_But;
        private Button Pic_top;
        private DataGridViewTextBoxColumn Radif;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;

        public Frm_Userindex()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            List<MyItem> list = new List<MyItem>();
            MyItem item = new MyItem {
                Int32_0 = Class4.int_25,
                String_0 = Class5.string_0
            };
            list.Add(item);
            MyItem item2 = new MyItem {
                Int32_0 = Class4.int_26,
                String_0 = Class5.string_1
            };
            list.Add(item2);
            MyItem item3 = new MyItem {
                Int32_0 = Class4.int_27,
                String_0 = Class5.string_2
            };
            list.Add(item3);
            MyItem item4 = new MyItem {
                Int32_0 = Class4.int_28,
                String_0 = Class5.string_3
            };
            list.Add(item4);
            MyItem item5 = new MyItem {
                Int32_0 = Class4.int_29,
                String_0 = Class5.string_4
            };
            list.Add(item5);
            MyItem item6 = new MyItem {
                Int32_0 = Class4.int_30,
                String_0 = Class5.string_5
            };
            list.Add(item6);
            MyItem item7 = new MyItem {
                Int32_0 = Class4.int_31,
                String_0 = Class5.string_6
            };
            list.Add(item7);
            MyItem item8 = new MyItem {
                Int32_0 = Class4.int_32,
                String_0 = Class5.string_7
            };
            list.Add(item8);
            MyItem item9 = new MyItem {
                Int32_0 = Class4.int_33,
                String_0 = Class5.string_8
            };
            list.Add(item9);
            MyItem item10 = new MyItem {
                Int32_0 = Class4.int_34,
                String_0 = Class5.string_9
            };
            list.Add(item10);
            MyItem item11 = new MyItem {
                Int32_0 = Class4.int_35,
                String_0 = Class5.string_10
            };
            list.Add(item11);
            MyItem item12 = new MyItem {
                Int32_0 = Class4.int_36,
                String_0 = Class5.string_11
            };
            list.Add(item12);
            MyItem item13 = new MyItem {
                Int32_0 = Class4.int_37,
                String_0 = Class5.string_12
            };
            list.Add(item13);
            MyItem item14 = new MyItem {
                Int32_0 = Class4.int_38,
                String_0 = Class5.string_13
            };
            list.Add(item14);
            MyItem item15 = new MyItem {
                Int32_0 = Class4.int_39,
                String_0 = Class5.string_14
            };
            list.Add(item15);
            MyItem item16 = new MyItem {
                Int32_0 = Class4.int_40,
                String_0 = Class5.string_15
            };
            list.Add(item16);
            MyItem item17 = new MyItem {
                Int32_0 = Class4.int_41,
                String_0 = Class5.string_16
            };
            list.Add(item17);
            MyItem item18 = new MyItem {
                Int32_0 = Class4.int_42,
                String_0 = Class5.string_17
            };
            list.Add(item18);
            MyItem item19 = new MyItem {
                Int32_0 = Class4.int_43,
                String_0 = Class5.string_18
            };
            list.Add(item19);
            MyItem item20 = new MyItem {
                Int32_0 = Class4.int_44,
                String_0 = Class5.string_19
            };
            list.Add(item20);
            MyItem item21 = new MyItem {
                Int32_0 = Class4.int_45,
                String_0 = Class5.string_20
            };
            list.Add(item21);
            MyItem item22 = new MyItem {
                Int32_0 = Class4.ymMrDoScHr,
                String_0 = Class5.string_21
            };
            list.Add(item22);
            MyItem item23 = new MyItem {
                Int32_0 = Class4.int_46,
                String_0 = Class5.string_22
            };
            list.Add(item23);
            MyItem item24 = new MyItem {
                Int32_0 = Class4.int_47,
                String_0 = Class5.string_23
            };
            list.Add(item24);
            MyItem item25 = new MyItem {
                Int32_0 = Class4.PkErKlUeCf,
                String_0 = Class5.string_24
            };
            list.Add(item25);
            MyItem item26 = new MyItem {
                Int32_0 = Class4.int_48,
                String_0 = Class5.string_25
            };
            list.Add(item26);
            this.list_0 = list;
            List<MyItem1> list2 = new List<MyItem1>();
            MyItem1 item27 = new MyItem1 {
                Int32_0 = Class6.int_26,
                String_0 = Class7.string_0
            };
            list2.Add(item27);
            MyItem1 item28 = new MyItem1 {
                Int32_0 = Class6.int_27,
                String_0 = Class7.string_1
            };
            list2.Add(item28);
            MyItem1 item29 = new MyItem1 {
                Int32_0 = Class6.int_28,
                String_0 = Class7.string_2
            };
            list2.Add(item29);
            MyItem1 item30 = new MyItem1 {
                Int32_0 = Class6.int_29,
                String_0 = Class7.string_3
            };
            list2.Add(item30);
            MyItem1 item31 = new MyItem1 {
                Int32_0 = Class6.int_30,
                String_0 = Class7.string_4
            };
            list2.Add(item31);
            MyItem1 item32 = new MyItem1 {
                Int32_0 = Class6.int_31,
                String_0 = Class7.string_5
            };
            list2.Add(item32);
            MyItem1 item33 = new MyItem1 {
                Int32_0 = Class6.int_32,
                String_0 = Class7.string_6
            };
            list2.Add(item33);
            MyItem1 item34 = new MyItem1 {
                Int32_0 = Class6.rEwTdigKbc,
                String_0 = Class7.string_7
            };
            list2.Add(item34);
            MyItem1 item35 = new MyItem1 {
                Int32_0 = Class6.int_33,
                String_0 = Class7.string_8
            };
            list2.Add(item35);
            MyItem1 item36 = new MyItem1 {
                Int32_0 = Class6.int_34,
                String_0 = Class7.string_9
            };
            list2.Add(item36);
            MyItem1 item37 = new MyItem1 {
                Int32_0 = Class6.int_35,
                String_0 = Class7.string_10
            };
            list2.Add(item37);
            MyItem1 item38 = new MyItem1 {
                Int32_0 = Class6.int_36,
                String_0 = Class7.string_11
            };
            list2.Add(item38);
            MyItem1 item39 = new MyItem1 {
                Int32_0 = Class6.int_37,
                String_0 = Class7.string_12
            };
            list2.Add(item39);
            MyItem1 item40 = new MyItem1 {
                Int32_0 = Class6.int_38,
                String_0 = Class7.meqhCkhXa2
            };
            list2.Add(item40);
            MyItem1 item41 = new MyItem1 {
                Int32_0 = Class6.int_39,
                String_0 = Class7.string_13
            };
            list2.Add(item41);
            this.list_1 = list2;
            List<MyItem2> list3 = new List<MyItem2>();
            MyItem2 item42 = new MyItem2 {
                Int32_0 = Class8.int_25,
                String_0 = Class9.string_0
            };
            list3.Add(item42);
            MyItem2 item43 = new MyItem2 {
                Int32_0 = Class8.int_26,
                String_0 = Class9.string_1
            };
            list3.Add(item43);
            MyItem2 item44 = new MyItem2 {
                Int32_0 = Class8.int_27,
                String_0 = Class9.string_2
            };
            list3.Add(item44);
            MyItem2 item45 = new MyItem2 {
                Int32_0 = Class8.int_28,
                String_0 = Class9.string_3
            };
            list3.Add(item45);
            MyItem2 item46 = new MyItem2 {
                Int32_0 = Class8.int_29,
                String_0 = Class9.string_4
            };
            list3.Add(item46);
            MyItem2 item47 = new MyItem2 {
                Int32_0 = Class8.int_30,
                String_0 = Class9.string_5
            };
            list3.Add(item47);
            MyItem2 item48 = new MyItem2 {
                Int32_0 = Class8.int_31,
                String_0 = Class9.string_6
            };
            list3.Add(item48);
            MyItem2 item49 = new MyItem2 {
                Int32_0 = Class8.int_32,
                String_0 = Class9.string_7
            };
            list3.Add(item49);
            MyItem2 item50 = new MyItem2 {
                Int32_0 = Class8.int_33,
                String_0 = Class9.string_8
            };
            list3.Add(item50);
            MyItem2 item51 = new MyItem2 {
                Int32_0 = Class8.int_34,
                String_0 = Class9.string_9
            };
            list3.Add(item51);
            MyItem2 item52 = new MyItem2 {
                Int32_0 = Class8.int_35,
                String_0 = Class9.string_10
            };
            list3.Add(item52);
            MyItem2 item53 = new MyItem2 {
                Int32_0 = Class8.int_36,
                String_0 = Class9.string_11
            };
            list3.Add(item53);
            MyItem2 item54 = new MyItem2 {
                Int32_0 = Class8.int_37,
                String_0 = Class9.string_12
            };
            list3.Add(item54);
            MyItem2 item55 = new MyItem2 {
                Int32_0 = Class8.int_38,
                String_0 = Class9.string_13
            };
            list3.Add(item55);
            MyItem2 item56 = new MyItem2 {
                Int32_0 = Class8.int_39,
                String_0 = Class9.string_14
            };
            list3.Add(item56);
            this.list_2 = list3;
            this.InitializeComponent();
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            Class13.Class14 class2 = new Class13.Class14();
            if (this.dataGridView1.RowCount > 0)
            {
                this.dataGridView1.FirstDisplayedScrollingRowIndex = this.dataGridView1.RowCount - 1;
            }
            int num = -1;
            int num2 = 0;
            try
            {
                for (int i = 0; i < this.dataGridView1.Rows.Count; i++)
                {
                    num++;
                    num2++;
                    int num4 = Convert.ToInt32(this.dataGridView1.Rows[i].Cells[1].Value) + 1;
                    int num5 = Convert.ToInt32(this.dataGridView1.Rows[i].Cells[1].Value);
                    string str = this.dataGridView1.Rows[i].Cells[2].Value.ToString();
                    class2.method_0(string.Concat(new object[] { "update usersetting set OrderIndex= N'", num, "' WHERE ID= N'", num4, "'" }));
                    class2.method_0(string.Concat(new object[] { "update usersetting set OrderName= N'", str, "' ,Orderidasli= N'", num5, "'  WHERE ID= N'", num2, "'" }));
                }
                Class4.int_0 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=1 "));
                Class4.int_1 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=2 "));
                Class4.int_2 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=3 "));
                Class4.int_3 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=4 "));
                Class4.int_4 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=5 "));
                Class4.int_5 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=6 "));
                Class4.int_6 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=7 "));
                Class4.int_7 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=8 "));
                Class4.int_8 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=9 "));
                Class4.int_9 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=10 "));
                Class4.int_10 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=11 "));
                Class4.int_11 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=12 "));
                Class4.int_12 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=13 "));
                Class4.int_13 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=14 "));
                Class4.int_14 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=15 "));
                Class4.int_15 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=16 "));
                Class4.qihrhGdcHn = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=17 "));
                Class4.int_16 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=18 "));
                Class4.int_17 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=19 "));
                Class4.int_18 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=20 "));
                Class4.int_19 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=21 "));
                Class4.VqQrwaIlAP = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=22 "));
                Class4.int_20 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=23 "));
                Class4.int_21 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=24 "));
                Class4.int_22 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=25 "));
                Class4.int_23 = Convert.ToInt32(this.class2_0.method_5("SELECT OrderIndex FROM usersetting where Id=26 "));
                Class4.int_25 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=1 "));
                Class4.int_26 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=2 "));
                Class4.int_27 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=3 "));
                Class4.int_28 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=4 "));
                Class4.int_29 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=5 "));
                Class4.int_30 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=6 "));
                Class4.int_31 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=7 "));
                Class4.int_32 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=8 "));
                Class4.int_33 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=9 "));
                Class4.int_34 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=10 "));
                Class4.int_35 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=11 "));
                Class4.int_36 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=12 "));
                Class4.int_37 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=13 "));
                Class4.int_38 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=14 "));
                Class4.int_39 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=15 "));
                Class4.int_40 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=16 "));
                Class4.int_41 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=17 "));
                Class4.int_42 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=18 "));
                Class4.int_43 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=19 "));
                Class4.int_44 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=20 "));
                Class4.int_45 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=21 "));
                Class4.ymMrDoScHr = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=22 "));
                Class4.int_46 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=23 "));
                Class4.int_47 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=24 "));
                Class4.PkErKlUeCf = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=25 "));
                Class4.int_48 = Convert.ToInt32(this.class2_0.method_5("SELECT Orderidasli FROM usersetting where ID=26 "));
                Class5.string_0 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=1 ");
                Class5.string_1 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=2 ");
                Class5.string_2 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=3 ");
                Class5.string_3 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=4 ");
                Class5.string_4 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=5 ");
                Class5.string_5 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=6 ");
                Class5.string_6 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=7 ");
                Class5.string_7 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=8 ");
                Class5.string_8 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=9 ");
                Class5.string_9 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=10 ");
                Class5.string_10 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=11 ");
                Class5.string_11 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=12 ");
                Class5.string_12 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=13 ");
                Class5.string_13 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=14 ");
                Class5.string_14 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=15 ");
                Class5.string_15 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=16 ");
                Class5.string_16 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=17 ");
                Class5.string_17 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=18 ");
                Class5.string_18 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=19 ");
                Class5.string_19 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=20 ");
                Class5.string_20 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=21 ");
                Class5.string_21 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=22 ");
                Class5.string_22 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=23 ");
                Class5.string_23 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=24 ");
                Class5.string_24 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=25 ");
                Class5.string_25 = this.class2_0.method_5("SELECT OrderName FROM usersetting where ID=26 ");
                this.Cursor = Cursors.Arrow;
                MessageBox.Show("تغييرات با موفقيت ذخیره و اعمال گرديد");
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            this.Cursor = Cursors.Arrow;
        }

        private void btn_tahvilDw_Click(object sender, EventArgs e)
        {
            int position = this.bindingSource_2.Position;
            if (position != (this.bindingSource_2.Count - 1))
            {
                this.bindingSource_2.RaiseListChangedEvents = false;
                MyItem2 current = (MyItem2) this.bindingSource_2.Current;
                this.bindingSource_2.Remove(current);
                position++;
                this.bindingSource_2.Insert(position, current);
                this.bindingSource_2.Position = position;
                this.bindingSource_2.RaiseListChangedEvents = true;
                this.bindingSource_2.ResetBindings(false);
            }
        }

        private void btn_tahvilSv_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            Class13.Class14 class2 = new Class13.Class14();
            if (this.dgv_tahvil.RowCount > 0)
            {
                this.dgv_tahvil.FirstDisplayedScrollingRowIndex = this.dgv_tahvil.RowCount - 1;
            }
            int num = -1;
            int num2 = 0;
            try
            {
                for (int i = 0; i < this.dgv_tahvil.Rows.Count; i++)
                {
                    num++;
                    num2++;
                    int num4 = Convert.ToInt32(this.dgv_tahvil.Rows[i].Cells[1].Value) + 1;
                    int num5 = Convert.ToInt32(this.dgv_tahvil.Rows[i].Cells[1].Value);
                    string str = this.dgv_tahvil.Rows[i].Cells[2].Value.ToString();
                    class2.method_0(string.Concat(new object[] { "update usersetting set TahvilIndex= N'", num, "' WHERE ID= N'", num4, "'" }));
                    class2.method_0(string.Concat(new object[] { "update usersetting set TahvilName= N'", str, "' ,Tahvilidasli= N'", num5, "'  WHERE ID= N'", num2, "'" }));
                }
                Class8.int_0 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=1 "));
                Class8.int_1 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=2 "));
                Class8.int_2 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=3 "));
                Class8.int_3 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=4 "));
                Class8.int_4 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=5 "));
                Class8.int_5 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=6 "));
                Class8.int_6 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=7 "));
                Class8.int_7 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=8 "));
                Class8.int_8 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=9 "));
                Class8.int_9 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=10 "));
                Class8.int_10 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=11 "));
                Class8.int_11 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=12 "));
                Class8.int_12 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=13 "));
                Class8.int_13 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=14 "));
                Class8.int_14 = Convert.ToInt32(this.class2_0.method_5("SELECT TahvilIndex FROM usersetting where Id=15 "));
                Class8.int_25 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=1 "));
                Class8.int_26 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=2 "));
                Class8.int_27 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=3 "));
                Class8.int_28 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=4 "));
                Class8.int_29 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=5 "));
                Class8.int_30 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=6 "));
                Class8.int_31 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=7 "));
                Class8.int_32 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=8 "));
                Class8.int_33 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=9 "));
                Class8.int_34 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=10 "));
                Class8.int_35 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=11 "));
                Class8.int_36 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=12 "));
                Class8.int_37 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=13 "));
                Class8.int_38 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=14 "));
                Class8.int_39 = Convert.ToInt32(this.class2_0.method_5("SELECT Tahvilidasli FROM usersetting where ID=15 "));
                Class9.string_0 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=1 ");
                Class9.string_1 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=2 ");
                Class9.string_2 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=3 ");
                Class9.string_3 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=4 ");
                Class9.string_4 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=5 ");
                Class9.string_5 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=6 ");
                Class9.string_6 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=7 ");
                Class9.string_7 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=8 ");
                Class9.string_8 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=9 ");
                Class9.string_9 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=10 ");
                Class9.string_10 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=11 ");
                Class9.string_11 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=12 ");
                Class9.string_12 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=13 ");
                Class9.string_13 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=14 ");
                Class9.string_14 = this.class2_0.method_5("SELECT TahvilName FROM usersetting where ID=15 ");
                this.Cursor = Cursors.Arrow;
                MessageBox.Show("تغييرات با موفقيت ذخیره و اعمال گرديد");
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            this.Cursor = Cursors.Arrow;
        }

        private void btn_tahvilUp_Click(object sender, EventArgs e)
        {
            int position = this.bindingSource_2.Position;
            if (position != 0)
            {
                this.bindingSource_2.RaiseListChangedEvents = false;
                MyItem2 current = (MyItem2) this.bindingSource_2.Current;
                this.bindingSource_2.Remove(current);
                position--;
                this.bindingSource_2.Insert(position, current);
                this.bindingSource_2.Position = position;
                this.bindingSource_2.RaiseListChangedEvents = true;
                this.bindingSource_2.ResetBindings(false);
            }
        }

        private void btn_tamirDw_Click(object sender, EventArgs e)
        {
            int position = this.bindingSource_1.Position;
            if (position != (this.bindingSource_1.Count - 1))
            {
                this.bindingSource_1.RaiseListChangedEvents = false;
                MyItem1 current = (MyItem1) this.bindingSource_1.Current;
                this.bindingSource_1.Remove(current);
                position++;
                this.bindingSource_1.Insert(position, current);
                this.bindingSource_1.Position = position;
                this.bindingSource_1.RaiseListChangedEvents = true;
                this.bindingSource_1.ResetBindings(false);
            }
        }

        private void btn_tamirSv_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            Class13.Class14 class2 = new Class13.Class14();
            if (this.dgv_tamir.RowCount > 0)
            {
                this.dgv_tamir.FirstDisplayedScrollingRowIndex = this.dgv_tamir.RowCount - 1;
            }
            int num = -1;
            int num2 = 0;
            try
            {
                for (int i = 0; i < this.dgv_tamir.Rows.Count; i++)
                {
                    num++;
                    num2++;
                    int num4 = Convert.ToInt32(this.dgv_tamir.Rows[i].Cells[1].Value) + 1;
                    int num5 = Convert.ToInt32(this.dgv_tamir.Rows[i].Cells[1].Value);
                    string str = this.dgv_tamir.Rows[i].Cells[2].Value.ToString();
                    class2.method_0(string.Concat(new object[] { "update usersetting set TamirIndex= N'", num, "' WHERE ID= N'", num4, "'" }));
                    class2.method_0(string.Concat(new object[] { "update usersetting set TamirName= N'", str, "' ,Tamiridasli= N'", num5, "'  WHERE ID= N'", num2, "'" }));
                }
                Class6.int_0 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=1 "));
                Class6.int_1 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=2 "));
                Class6.int_2 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=3 "));
                Class6.int_3 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=4 "));
                Class6.int_4 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=5 "));
                Class6.int_5 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=6 "));
                Class6.pfhTnkOliy = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=7 "));
                Class6.int_6 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=8 "));
                Class6.int_7 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=9 "));
                Class6.int_8 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=10 "));
                Class6.int_9 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=11 "));
                Class6.int_10 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=12 "));
                Class6.int_11 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=13 "));
                Class6.int_12 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=14 "));
                Class6.int_13 = Convert.ToInt32(this.class2_0.method_5("SELECT TamirIndex FROM usersetting where Id=15 "));
                Class6.int_26 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=1 "));
                Class6.int_27 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=2 "));
                Class6.int_28 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=3 "));
                Class6.int_29 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=4 "));
                Class6.int_30 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=5 "));
                Class6.int_31 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=6 "));
                Class6.int_32 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=7 "));
                Class6.rEwTdigKbc = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=8 "));
                Class6.int_33 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=9 "));
                Class6.int_34 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=10 "));
                Class6.int_35 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=11 "));
                Class6.int_36 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=12 "));
                Class6.int_37 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=13 "));
                Class6.int_38 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=14 "));
                Class6.int_39 = Convert.ToInt32(this.class2_0.method_5("SELECT Tamiridasli FROM usersetting where ID=15 "));
                Class7.string_0 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=1 ");
                Class7.string_1 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=2 ");
                Class7.string_2 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=3 ");
                Class7.string_3 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=4 ");
                Class7.string_4 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=5 ");
                Class7.string_5 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=6 ");
                Class7.string_6 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=7 ");
                Class7.string_7 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=8 ");
                Class7.string_8 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=9 ");
                Class7.string_9 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=10 ");
                Class7.string_10 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=11 ");
                Class7.string_11 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=12 ");
                Class7.string_12 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=13 ");
                Class7.meqhCkhXa2 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=14 ");
                Class7.string_13 = this.class2_0.method_5("SELECT TamirName FROM usersetting where ID=15 ");
                this.Cursor = Cursors.Arrow;
                MessageBox.Show("تغييرات با موفقيت ذخیره و اعمال گرديد");
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            this.Cursor = Cursors.Arrow;
        }

        private void btn_tamirUp_Click(object sender, EventArgs e)
        {
            int position = this.bindingSource_1.Position;
            if (position != 0)
            {
                this.bindingSource_1.RaiseListChangedEvents = false;
                MyItem1 current = (MyItem1) this.bindingSource_1.Current;
                this.bindingSource_1.Remove(current);
                position--;
                this.bindingSource_1.Insert(position, current);
                this.bindingSource_1.Position = position;
                this.bindingSource_1.RaiseListChangedEvents = true;
                this.bindingSource_1.ResetBindings(false);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            this.dataGridView1.Rows[e.RowIndex].Cells[0].Value = e.RowIndex + 1;
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private void dgv_tahvil_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            this.dgv_tahvil.Rows[e.RowIndex].Cells[0].Value = e.RowIndex + 1;
        }

        private void dgv_tamir_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            this.dgv_tamir.Rows[e.RowIndex].Cells[0].Value = e.RowIndex + 1;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_Userindex_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Userindex_Load(object sender, EventArgs e)
        {
            this.bindingSource_0 = new BindingSource(this.list_0, string.Empty);
            this.dataGridView1.DataSource = this.bindingSource_0;
            this.dataGridView1.Columns[2].Width = 150;
            this.dataGridView1.Columns[2].HeaderText = "عنوان ستون";
            this.bindingSource_1 = new BindingSource(this.list_1, string.Empty);
            this.dgv_tamir.DataSource = this.bindingSource_1;
            this.dgv_tamir.Columns[2].Width = 150;
            this.dgv_tamir.Columns[2].HeaderText = "عنوان ستون";
            this.bindingSource_2 = new BindingSource(this.list_2, string.Empty);
            this.dgv_tahvil.DataSource = this.bindingSource_2;
            this.dgv_tahvil.Columns[2].Width = 150;
            this.dgv_tahvil.Columns[2].HeaderText = "عنوان ستون";
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            this.groupBox1 = new GroupBox();
            this.dataGridView1 = new DataGridView();
            this.Radif = new DataGridViewTextBoxColumn();
            this.btn_Sbt = new RadButton();
            this.groupBox2 = new GroupBox();
            this.Pic_But = new Button();
            this.Pic_top = new Button();
            this.tabControl1 = new TabControl();
            this.tabPage1 = new TabPage();
            this.tabPage2 = new TabPage();
            this.groupBox3 = new GroupBox();
            this.btn_tamirDw = new Button();
            this.btn_tamirUp = new Button();
            this.groupBox4 = new GroupBox();
            this.dgv_tamir = new DataGridView();
            this.dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.btn_tamirSv = new RadButton();
            this.tabPage3 = new TabPage();
            this.groupBox5 = new GroupBox();
            this.btn_tahvilDw = new Button();
            this.btn_tahvilUp = new Button();
            this.groupBox6 = new GroupBox();
            this.dgv_tahvil = new DataGridView();
            this.dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.btn_tahvilSv = new RadButton();
            this.groupBox1.SuspendLayout();
            ((ISupportInitialize) this.dataGridView1).BeginInit();
            this.btn_Sbt.BeginInit();
            this.groupBox2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((ISupportInitialize) this.dgv_tamir).BeginInit();
            this.btn_tamirSv.BeginInit();
            this.tabPage3.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((ISupportInitialize) this.dgv_tahvil).BeginInit();
            this.btn_tahvilSv.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Location = new Point(6, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(470, 0x210);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = SystemColors.Control;
            style.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = style;
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] { this.Radif });
            this.dataGridView1.Location = new Point(8, 15);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new Size(0x1c6, 0x1fb);
            this.dataGridView1.TabIndex = 7;
            this.dataGridView1.CellContentClick += new DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            this.dataGridView1.KeyDown += new KeyEventHandler(this.dataGridView1_KeyDown);
            this.Radif.HeaderText = "ترتیب ستونها";
            this.Radif.Name = "Radif";
            this.Radif.ReadOnly = true;
            this.Radif.Width = 110;
            this.btn_Sbt.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("Tahoma", 8.5f);
            this.btn_Sbt.Location = new Point(0x1e2, 0x134);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x48, 0x21);
            this.btn_Sbt.TabIndex = 6;
            this.btn_Sbt.Text = "ذخیره تغییرات";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox2.Controls.Add(this.Pic_But);
            this.groupBox2.Controls.Add(this.Pic_top);
            this.groupBox2.Location = new Point(0x1e2, 0x9f);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x48, 0x91);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.Pic_But.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.Pic_But.BackgroundImage = Resources.smethod_22();
            this.Pic_But.BackgroundImageLayout = ImageLayout.Stretch;
            this.Pic_But.Cursor = Cursors.Hand;
            this.Pic_But.Location = new Point(6, 0x4d);
            this.Pic_But.Name = "Pic_But";
            this.Pic_But.Size = new Size(60, 60);
            this.Pic_But.TabIndex = 14;
            this.Pic_But.UseVisualStyleBackColor = true;
            this.Pic_But.Click += new EventHandler(this.Pic_But_Click);
            this.Pic_top.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.Pic_top.BackgroundImage = Resources.smethod_21();
            this.Pic_top.BackgroundImageLayout = ImageLayout.Stretch;
            this.Pic_top.Cursor = Cursors.Hand;
            this.Pic_top.Location = new Point(6, 12);
            this.Pic_top.Name = "Pic_top";
            this.Pic_top.Size = new Size(60, 60);
            this.Pic_top.TabIndex = 13;
            this.Pic_top.UseVisualStyleBackColor = true;
            this.Pic_top.Click += new EventHandler(this.Pic_top_Click);
            this.tabControl1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new Point(12, 6);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.RightToLeftLayout = true;
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new Size(0x238, 560);
            this.tabControl1.TabIndex = 13;
            this.tabPage1.Controls.Add(this.groupBox2);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Controls.Add(this.btn_Sbt);
            this.tabPage1.Location = new Point(4, 0x17);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new Padding(3);
            this.tabPage1.Size = new Size(560, 0x215);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "فرم جستجوی سفارشات";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage2.Controls.Add(this.groupBox3);
            this.tabPage2.Controls.Add(this.groupBox4);
            this.tabPage2.Controls.Add(this.btn_tamirSv);
            this.tabPage2.Location = new Point(4, 0x17);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new Padding(3);
            this.tabPage2.Size = new Size(560, 0x215);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "فرم ثبت اتمام تعمیر";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox3.Controls.Add(this.btn_tamirDw);
            this.groupBox3.Controls.Add(this.btn_tamirUp);
            this.groupBox3.Location = new Point(0x1e2, 0x9f);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x48, 0x91);
            this.groupBox3.TabIndex = 0x10;
            this.groupBox3.TabStop = false;
            this.btn_tamirDw.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_tamirDw.BackgroundImage = Resources.smethod_22();
            this.btn_tamirDw.BackgroundImageLayout = ImageLayout.Stretch;
            this.btn_tamirDw.Cursor = Cursors.Hand;
            this.btn_tamirDw.Location = new Point(6, 0x4d);
            this.btn_tamirDw.Name = "btn_tamirDw";
            this.btn_tamirDw.Size = new Size(60, 60);
            this.btn_tamirDw.TabIndex = 14;
            this.btn_tamirDw.UseVisualStyleBackColor = true;
            this.btn_tamirDw.Click += new EventHandler(this.btn_tamirDw_Click);
            this.btn_tamirUp.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_tamirUp.BackgroundImage = Resources.smethod_21();
            this.btn_tamirUp.BackgroundImageLayout = ImageLayout.Stretch;
            this.btn_tamirUp.Cursor = Cursors.Hand;
            this.btn_tamirUp.Location = new Point(6, 12);
            this.btn_tamirUp.Name = "btn_tamirUp";
            this.btn_tamirUp.Size = new Size(60, 60);
            this.btn_tamirUp.TabIndex = 13;
            this.btn_tamirUp.UseVisualStyleBackColor = true;
            this.btn_tamirUp.Click += new EventHandler(this.btn_tamirUp_Click);
            this.groupBox4.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox4.Controls.Add(this.dgv_tamir);
            this.groupBox4.Location = new Point(6, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(470, 0x210);
            this.groupBox4.TabIndex = 14;
            this.groupBox4.TabStop = false;
            this.dgv_tamir.AllowUserToAddRows = false;
            this.dgv_tamir.AllowUserToDeleteRows = false;
            this.dgv_tamir.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            style2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style2.BackColor = SystemColors.Control;
            style2.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            style2.ForeColor = SystemColors.WindowText;
            style2.SelectionBackColor = SystemColors.Highlight;
            style2.SelectionForeColor = SystemColors.HighlightText;
            style2.WrapMode = DataGridViewTriState.True;
            this.dgv_tamir.ColumnHeadersDefaultCellStyle = style2;
            this.dgv_tamir.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_tamir.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn1 });
            this.dgv_tamir.Location = new Point(8, 15);
            this.dgv_tamir.MultiSelect = false;
            this.dgv_tamir.Name = "dgv_tamir";
            this.dgv_tamir.ReadOnly = true;
            this.dgv_tamir.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_tamir.Size = new Size(0x1c6, 0x1fb);
            this.dgv_tamir.TabIndex = 7;
            this.dgv_tamir.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_tamir_CellFormatting);
            this.dataGridViewTextBoxColumn1.HeaderText = "ترتیب ستونها";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 110;
            this.btn_tamirSv.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_tamirSv.Cursor = Cursors.Hand;
            this.btn_tamirSv.Font = new Font("Tahoma", 8.5f);
            this.btn_tamirSv.Location = new Point(0x1e2, 0x134);
            this.btn_tamirSv.Name = "btn_tamirSv";
            this.btn_tamirSv.Size = new Size(0x48, 0x21);
            this.btn_tamirSv.TabIndex = 15;
            this.btn_tamirSv.Text = "ذخیره تغییرات";
            this.btn_tamirSv.Click += new EventHandler(this.btn_tamirSv_Click);
            this.tabPage3.Controls.Add(this.groupBox5);
            this.tabPage3.Controls.Add(this.groupBox6);
            this.tabPage3.Controls.Add(this.btn_tahvilSv);
            this.tabPage3.Location = new Point(4, 0x17);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new Padding(3);
            this.tabPage3.Size = new Size(560, 0x215);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "فرم ثبت تحویل";
            this.tabPage3.UseVisualStyleBackColor = true;
            this.groupBox5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox5.Controls.Add(this.btn_tahvilDw);
            this.groupBox5.Controls.Add(this.btn_tahvilUp);
            this.groupBox5.Location = new Point(0x1e2, 0x9f);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new Size(0x48, 0x91);
            this.groupBox5.TabIndex = 0x10;
            this.groupBox5.TabStop = false;
            this.btn_tahvilDw.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_tahvilDw.BackgroundImage = Resources.smethod_22();
            this.btn_tahvilDw.BackgroundImageLayout = ImageLayout.Stretch;
            this.btn_tahvilDw.Cursor = Cursors.Hand;
            this.btn_tahvilDw.Location = new Point(6, 0x4d);
            this.btn_tahvilDw.Name = "btn_tahvilDw";
            this.btn_tahvilDw.Size = new Size(60, 60);
            this.btn_tahvilDw.TabIndex = 14;
            this.btn_tahvilDw.UseVisualStyleBackColor = true;
            this.btn_tahvilDw.Click += new EventHandler(this.btn_tahvilDw_Click);
            this.btn_tahvilUp.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_tahvilUp.BackgroundImage = Resources.smethod_21();
            this.btn_tahvilUp.BackgroundImageLayout = ImageLayout.Stretch;
            this.btn_tahvilUp.Cursor = Cursors.Hand;
            this.btn_tahvilUp.Location = new Point(6, 12);
            this.btn_tahvilUp.Name = "btn_tahvilUp";
            this.btn_tahvilUp.Size = new Size(60, 60);
            this.btn_tahvilUp.TabIndex = 13;
            this.btn_tahvilUp.UseVisualStyleBackColor = true;
            this.btn_tahvilUp.Click += new EventHandler(this.btn_tahvilUp_Click);
            this.groupBox6.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox6.Controls.Add(this.dgv_tahvil);
            this.groupBox6.Location = new Point(6, 2);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new Size(470, 0x210);
            this.groupBox6.TabIndex = 14;
            this.groupBox6.TabStop = false;
            this.dgv_tahvil.AllowUserToAddRows = false;
            this.dgv_tahvil.AllowUserToDeleteRows = false;
            this.dgv_tahvil.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            style3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style3.BackColor = SystemColors.Control;
            style3.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            style3.ForeColor = SystemColors.WindowText;
            style3.SelectionBackColor = SystemColors.Highlight;
            style3.SelectionForeColor = SystemColors.HighlightText;
            style3.WrapMode = DataGridViewTriState.True;
            this.dgv_tahvil.ColumnHeadersDefaultCellStyle = style3;
            this.dgv_tahvil.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_tahvil.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn2 });
            this.dgv_tahvil.Location = new Point(8, 15);
            this.dgv_tahvil.MultiSelect = false;
            this.dgv_tahvil.Name = "dgv_tahvil";
            this.dgv_tahvil.ReadOnly = true;
            this.dgv_tahvil.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_tahvil.Size = new Size(0x1c6, 0x1fb);
            this.dgv_tahvil.TabIndex = 7;
            this.dgv_tahvil.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_tahvil_CellFormatting);
            this.dataGridViewTextBoxColumn2.HeaderText = "ترتیب ستونها";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 110;
            this.btn_tahvilSv.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_tahvilSv.Cursor = Cursors.Hand;
            this.btn_tahvilSv.Font = new Font("Tahoma", 8.5f);
            this.btn_tahvilSv.Location = new Point(0x1e2, 0x134);
            this.btn_tahvilSv.Name = "btn_tahvilSv";
            this.btn_tahvilSv.Size = new Size(0x48, 0x21);
            this.btn_tahvilSv.TabIndex = 15;
            this.btn_tahvilSv.Text = "ذخیره تغییرات";
            this.btn_tahvilSv.Click += new EventHandler(this.btn_tahvilSv_Click);
            base.AcceptButton = this.btn_Sbt;
            base.AutoScaleDimensions = new SizeF(7f, 14f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x249, 0x242);
            base.Controls.Add(this.tabControl1);
            this.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.Name = "Frm_Userindex";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ویرایش ترتیب ستون ها";
            base.Load += new EventHandler(this.Frm_Userindex_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Userindex_KeyDown);
            this.groupBox1.ResumeLayout(false);
            ((ISupportInitialize) this.dataGridView1).EndInit();
            this.btn_Sbt.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            ((ISupportInitialize) this.dgv_tamir).EndInit();
            this.btn_tamirSv.EndInit();
            this.tabPage3.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            ((ISupportInitialize) this.dgv_tahvil).EndInit();
            this.btn_tahvilSv.EndInit();
            base.ResumeLayout(false);
        }

        private void method_0(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void method_1(object sender, EventArgs e)
        {
        }

        private void method_2(object sender, EventArgs e)
        {
        }

        private void method_3(object sender, EventArgs e)
        {
        }

        private void Pic_But_Click(object sender, EventArgs e)
        {
            int position = this.bindingSource_0.Position;
            if (position != (this.bindingSource_0.Count - 1))
            {
                this.bindingSource_0.RaiseListChangedEvents = false;
                MyItem current = (MyItem) this.bindingSource_0.Current;
                this.bindingSource_0.Remove(current);
                position++;
                this.bindingSource_0.Insert(position, current);
                this.bindingSource_0.Position = position;
                this.bindingSource_0.RaiseListChangedEvents = true;
                this.bindingSource_0.ResetBindings(false);
            }
        }

        private void Pic_top_Click(object sender, EventArgs e)
        {
            int position = this.bindingSource_0.Position;
            if (position != 0)
            {
                this.bindingSource_0.RaiseListChangedEvents = false;
                MyItem current = (MyItem) this.bindingSource_0.Current;
                this.bindingSource_0.Remove(current);
                position--;
                this.bindingSource_0.Insert(position, current);
                this.bindingSource_0.Position = position;
                this.bindingSource_0.RaiseListChangedEvents = true;
                this.bindingSource_0.ResetBindings(false);
            }
        }

        public class MyItem
        {
            [CompilerGenerated]
            private int int_0;
            [CompilerGenerated]
            private string string_0;

            public MyItem()
            {
                Class16.AhRyqQNzr6TmT();
            }

            public int Int32_0
            {
                [CompilerGenerated]
                get
                {
                    return this.int_0;
                }
                [CompilerGenerated]
                set
                {
                    this.int_0 = value;
                }
            }

            public string String_0
            {
                [CompilerGenerated]
                get
                {
                    return this.string_0;
                }
                [CompilerGenerated]
                set
                {
                    this.string_0 = value;
                }
            }
        }

        public class MyItem1
        {
            [CompilerGenerated]
            private int int_0;
            [CompilerGenerated]
            private string string_0;

            public MyItem1()
            {
                Class16.AhRyqQNzr6TmT();
            }

            public int Int32_0
            {
                [CompilerGenerated]
                get
                {
                    return this.int_0;
                }
                [CompilerGenerated]
                set
                {
                    this.int_0 = value;
                }
            }

            public string String_0
            {
                [CompilerGenerated]
                get
                {
                    return this.string_0;
                }
                [CompilerGenerated]
                set
                {
                    this.string_0 = value;
                }
            }
        }

        public class MyItem2
        {
            [CompilerGenerated]
            private int int_0;
            [CompilerGenerated]
            private string string_0;

            public MyItem2()
            {
                Class16.AhRyqQNzr6TmT();
            }

            public int Int32_0
            {
                [CompilerGenerated]
                get
                {
                    return this.int_0;
                }
                [CompilerGenerated]
                set
                {
                    this.int_0 = value;
                }
            }

            public string String_0
            {
                [CompilerGenerated]
                get
                {
                    return this.string_0;
                }
                [CompilerGenerated]
                set
                {
                    this.string_0 = value;
                }
            }
        }
    }
}

