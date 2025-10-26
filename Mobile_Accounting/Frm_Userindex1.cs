namespace Mobile_Accounting
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_Userindex1 : Form
    {
        private BindingSource bindingSource_0;
        private RadButton btn_Sbt;
        private Button button1;
        private Button button2;
        private Class2 class2_0;
        private ComboBox comboBox_0;
        private ComboBox comboBox_1;
        private ComboBox comboBox_10;
        private ComboBox comboBox_11;
        private ComboBox comboBox_12;
        private ComboBox comboBox_13;
        private ComboBox comboBox_14;
        private ComboBox comboBox_15;
        private ComboBox comboBox_2;
        private ComboBox comboBox_3;
        private ComboBox comboBox_4;
        private ComboBox comboBox_5;
        private ComboBox comboBox_6;
        private ComboBox comboBox_7;
        private ComboBox comboBox_8;
        private ComboBox comboBox_9;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private ComboBox comboBox4;
        private ComboBox comboBox5;
        private ComboBox comboBox6;
        private ComboBox comboBox7;
        private ComboBox comboBox8;
        private ComboBox comboBox9;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private int int_0;
        private int int_1;
        private int int_10;
        private int int_11;
        private int int_12;
        private int int_13;
        private int int_14;
        private int int_15;
        private int int_16;
        private int int_17;
        private int int_18;
        private int int_19;
        private int int_2;
        private int int_20;
        private int int_21;
        private int int_22;
        private int int_23;
        private int int_24;
        private int int_25;
        private int int_26;
        private int int_27;
        private int int_28;
        private int int_29;
        private int int_3;
        private int int_30;
        private int int_31;
        private int int_32;
        private int int_33;
        private int int_34;
        private int int_35;
        private int int_36;
        private int int_37;
        private int int_38;
        private int int_39;
        private int int_4;
        private int int_40;
        private int int_41;
        private int int_42;
        private int int_43;
        private int int_44;
        private int int_45;
        private int int_46;
        private int int_47;
        private int int_48;
        private int int_49;
        private int int_5;
        private int int_6;
        private int int_7;
        private int int_8;
        private int int_9;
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
        private Label label20;
        private Label label21;
        private Label label22;
        private Label label23;
        private Label label24;
        private Label label25;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private List<MyItem> list_0;
        private DataGridViewTextBoxColumn Radif;

        public Frm_Userindex1()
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
            this.list_0 = list;
            this.int_0 = -1;
            this.int_1 = -1;
            this.int_2 = -1;
            this.int_3 = -1;
            this.int_4 = -1;
            this.int_5 = -1;
            this.int_6 = -1;
            this.int_7 = -1;
            this.int_8 = -1;
            this.int_9 = -1;
            this.int_10 = -1;
            this.int_11 = -1;
            this.int_12 = -1;
            this.int_13 = -1;
            this.int_14 = -1;
            this.int_15 = -1;
            this.int_16 = -1;
            this.int_17 = -1;
            this.int_18 = -1;
            this.int_19 = -1;
            this.int_20 = -1;
            this.int_21 = -1;
            this.int_22 = -1;
            this.int_23 = -1;
            this.int_24 = -1;
            this.int_25 = -1;
            this.int_26 = -1;
            this.int_27 = -1;
            this.int_28 = -1;
            this.int_29 = -1;
            this.int_30 = -1;
            this.int_31 = -1;
            this.int_32 = -1;
            this.int_33 = -1;
            this.int_34 = -1;
            this.int_35 = -1;
            this.int_36 = -1;
            this.int_37 = -1;
            this.int_38 = -1;
            this.int_39 = -1;
            this.int_40 = -1;
            this.int_41 = -1;
            this.int_42 = -1;
            this.int_43 = -1;
            this.int_44 = -1;
            this.int_45 = -1;
            this.int_46 = -1;
            this.int_47 = -1;
            this.int_48 = -1;
            this.int_49 = -1;
            this.InitializeComponent();
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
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
                    int num4 = Convert.ToInt32(this.dataGridView1.Rows[i].Cells[1].Value);
                    string str = this.dataGridView1.Rows[i].Cells[2].Value.ToString();
                    class2.method_0(string.Concat(new object[] { "update usersetting set OrderIndex= N'", num, "' WHERE ID= N'", num4, "'" }));
                    class2.method_0(string.Concat(new object[] { "update usersetting set OrderName= N'", str, "' ,Orderidasli= N'", num4, "'  WHERE ID= N'", num2, "'" }));
                }
                MessageBox.Show("تغييرات با موفقيت ذخیره گرديد.جهت اعمال تغییرات نرم افزار را بسته و مجددا اجرا نمایید");
                base.Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void button1_Click(object sender, EventArgs e)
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

        private void button2_Click(object sender, EventArgs e)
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

        private void comboBox_0_Enter(object sender, EventArgs e)
        {
            this.int_22 = this.comboBox_0.SelectedIndex;
        }

        private void comboBox_0_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_23 = this.comboBox_0.SelectedIndex;
            if (this.int_23 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_23 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_22;
            }
            if (this.int_23 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_22;
            }
        }

        private void comboBox_1_Click(object sender, EventArgs e)
        {
            this.int_20 = this.comboBox_1.SelectedIndex;
        }

        private void comboBox_1_Enter(object sender, EventArgs e)
        {
            this.int_20 = this.comboBox_1.SelectedIndex;
        }

        private void comboBox_1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_21 = this.comboBox_1.SelectedIndex;
            if (this.int_21 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_21 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_20;
            }
            if (this.int_21 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_20;
            }
        }

        private void comboBox_10_Click(object sender, EventArgs e)
        {
            this.int_32 = this.comboBox_10.SelectedIndex;
        }

        private void comboBox_10_Enter(object sender, EventArgs e)
        {
            this.int_32 = this.comboBox_10.SelectedIndex;
        }

        private void comboBox_10_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_33 = this.comboBox_10.SelectedIndex;
            if (this.int_33 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_33 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_32;
            }
            if (this.int_33 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_32;
            }
        }

        private void comboBox_11_Click(object sender, EventArgs e)
        {
            this.int_30 = this.comboBox_11.SelectedIndex;
        }

        private void comboBox_11_Enter(object sender, EventArgs e)
        {
            this.int_30 = this.comboBox_11.SelectedIndex;
        }

        private void comboBox_11_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_31 = this.comboBox_11.SelectedIndex;
            if (this.int_31 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_31 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_30;
            }
            if (this.int_31 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_30;
            }
        }

        private void comboBox_12_Click(object sender, EventArgs e)
        {
            this.int_28 = this.comboBox_12.SelectedIndex;
        }

        private void comboBox_12_Enter(object sender, EventArgs e)
        {
            this.int_28 = this.comboBox_12.SelectedIndex;
        }

        private void comboBox_12_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_29 = this.comboBox_12.SelectedIndex;
            if (this.int_29 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_29 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_28;
            }
            if (this.int_29 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_28;
            }
        }

        private void comboBox_13_Click(object sender, EventArgs e)
        {
            this.int_26 = this.comboBox_13.SelectedIndex;
        }

        private void comboBox_13_Enter(object sender, EventArgs e)
        {
            this.int_26 = this.comboBox_13.SelectedIndex;
        }

        private void comboBox_13_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_27 = this.comboBox_13.SelectedIndex;
            if (this.int_27 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_27 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_26;
            }
            if (this.int_27 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_26;
            }
        }

        private void comboBox_14_Click(object sender, EventArgs e)
        {
            this.int_24 = this.comboBox_14.SelectedIndex;
        }

        private void comboBox_14_Enter(object sender, EventArgs e)
        {
            this.int_24 = this.comboBox_14.SelectedIndex;
        }

        private void comboBox_14_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_25 = this.comboBox_14.SelectedIndex;
            if (this.int_25 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_25 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_24;
            }
            if (this.int_25 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_24;
            }
        }

        private void comboBox_15_Click(object sender, EventArgs e)
        {
            this.int_48 = this.comboBox_15.SelectedIndex;
        }

        private void comboBox_15_Enter(object sender, EventArgs e)
        {
            this.int_48 = this.comboBox_15.SelectedIndex;
        }

        private void comboBox_15_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_49 = this.comboBox_15.SelectedIndex;
            if (this.int_49 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_48;
            }
            if (this.int_49 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_48;
            }
        }

        private void comboBox_2_Click(object sender, EventArgs e)
        {
            this.int_18 = this.comboBox_2.SelectedIndex;
        }

        private void comboBox_2_Enter(object sender, EventArgs e)
        {
            this.int_18 = this.comboBox_2.SelectedIndex;
        }

        private void comboBox_2_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_19 = this.comboBox_2.SelectedIndex;
            if (this.int_19 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_19 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_18;
            }
            if (this.int_19 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_18;
            }
        }

        private void comboBox_3_Click(object sender, EventArgs e)
        {
            this.int_46 = this.comboBox_3.SelectedIndex;
        }

        private void comboBox_3_Enter(object sender, EventArgs e)
        {
            this.int_46 = this.comboBox_3.SelectedIndex;
        }

        private void comboBox_3_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_47 = this.comboBox_3.SelectedIndex;
            if (this.int_47 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_46;
            }
            if (this.int_47 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_46;
            }
        }

        private void comboBox_4_Click(object sender, EventArgs e)
        {
            this.int_44 = this.comboBox_4.SelectedIndex;
        }

        private void comboBox_4_Enter(object sender, EventArgs e)
        {
            this.int_44 = this.comboBox_4.SelectedIndex;
        }

        private void comboBox_4_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_45 = this.comboBox_4.SelectedIndex;
            if (this.int_45 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_44;
            }
            if (this.int_45 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_44;
            }
        }

        private void comboBox_5_Click(object sender, EventArgs e)
        {
            this.int_42 = this.comboBox_5.SelectedIndex;
        }

        private void comboBox_5_Enter(object sender, EventArgs e)
        {
            this.int_42 = this.comboBox_5.SelectedIndex;
        }

        private void comboBox_5_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_43 = this.comboBox_5.SelectedIndex;
            if (this.int_43 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_42;
            }
            if (this.int_43 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_42;
            }
        }

        private void comboBox_6_Click(object sender, EventArgs e)
        {
            this.int_40 = this.comboBox_6.SelectedIndex;
        }

        private void comboBox_6_Enter(object sender, EventArgs e)
        {
            this.int_40 = this.comboBox_6.SelectedIndex;
        }

        private void comboBox_6_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_41 = this.comboBox_6.SelectedIndex;
            if (this.int_41 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_41 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_40;
            }
            if (this.int_41 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_40;
            }
        }

        private void comboBox_7_Click(object sender, EventArgs e)
        {
            this.int_38 = this.comboBox_7.SelectedIndex;
        }

        private void comboBox_7_Enter(object sender, EventArgs e)
        {
            this.int_38 = this.comboBox_7.SelectedIndex;
        }

        private void comboBox_7_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_39 = this.comboBox_7.SelectedIndex;
            if (this.int_39 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_39 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_38;
            }
            if (this.int_39 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_38;
            }
        }

        private void comboBox_8_Click(object sender, EventArgs e)
        {
            this.int_36 = this.comboBox_8.SelectedIndex;
        }

        private void comboBox_8_Enter(object sender, EventArgs e)
        {
            this.int_36 = this.comboBox_8.SelectedIndex;
        }

        private void comboBox_8_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_37 = this.comboBox_8.SelectedIndex;
            if (this.int_37 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_37 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_36;
            }
            if (this.int_37 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_36;
            }
        }

        private void comboBox_9_Click(object sender, EventArgs e)
        {
            this.int_34 = this.comboBox_9.SelectedIndex;
        }

        private void comboBox_9_Enter(object sender, EventArgs e)
        {
            this.int_34 = this.comboBox_9.SelectedIndex;
        }

        private void comboBox_9_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_35 = this.comboBox_9.SelectedIndex;
            if (this.int_35 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_35 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_34;
            }
            if (this.int_35 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_34;
            }
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            this.int_0 = this.comboBox1.SelectedIndex;
        }

        private void comboBox1_Enter(object sender, EventArgs e)
        {
            this.int_0 = this.comboBox1.SelectedIndex;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_1 = this.comboBox1.SelectedIndex;
            if (this.int_1 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_1 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_0;
            }
            if (this.int_1 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_0;
            }
        }

        private void comboBox2_Click(object sender, EventArgs e)
        {
            this.int_2 = this.comboBox2.SelectedIndex;
        }

        private void comboBox2_Enter(object sender, EventArgs e)
        {
            this.int_2 = this.comboBox2.SelectedIndex;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_3 = this.comboBox2.SelectedIndex;
            if (this.int_3 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_3 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_2;
            }
            if (this.int_3 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_2;
            }
        }

        private void comboBox3_Click(object sender, EventArgs e)
        {
            this.int_4 = this.comboBox3.SelectedIndex;
        }

        private void comboBox3_Enter(object sender, EventArgs e)
        {
            this.int_4 = this.comboBox3.SelectedIndex;
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_5 = this.comboBox3.SelectedIndex;
            if (this.int_5 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_5 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_4;
            }
            if (this.int_5 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_4;
            }
        }

        private void comboBox4_Click(object sender, EventArgs e)
        {
            this.int_6 = this.comboBox4.SelectedIndex;
        }

        private void comboBox4_Enter(object sender, EventArgs e)
        {
            this.int_6 = this.comboBox4.SelectedIndex;
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_7 = this.comboBox4.SelectedIndex;
            if (this.int_7 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_7 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_6;
            }
            if (this.int_7 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_6;
            }
        }

        private void comboBox5_Click(object sender, EventArgs e)
        {
            this.int_8 = this.comboBox5.SelectedIndex;
        }

        private void comboBox5_Enter(object sender, EventArgs e)
        {
            this.int_8 = this.comboBox5.SelectedIndex;
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_9 = this.comboBox5.SelectedIndex;
            if (this.int_9 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_9 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_8;
            }
            if (this.int_9 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_8;
            }
        }

        private void comboBox6_Click(object sender, EventArgs e)
        {
            this.int_10 = this.comboBox6.SelectedIndex;
        }

        private void comboBox6_Enter(object sender, EventArgs e)
        {
            this.int_10 = this.comboBox6.SelectedIndex;
        }

        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_11 = this.comboBox6.SelectedIndex;
            if (this.int_11 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_11 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_10;
            }
            if (this.int_11 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_10;
            }
        }

        private void comboBox7_Click(object sender, EventArgs e)
        {
            this.int_12 = this.comboBox7.SelectedIndex;
        }

        private void comboBox7_Enter(object sender, EventArgs e)
        {
            this.int_12 = this.comboBox7.SelectedIndex;
        }

        private void comboBox7_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_13 = this.comboBox7.SelectedIndex;
            if (this.int_13 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_13 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_12;
            }
            if (this.int_13 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_12;
            }
        }

        private void comboBox8_Click(object sender, EventArgs e)
        {
            this.int_14 = this.comboBox8.SelectedIndex;
        }

        private void comboBox8_Enter(object sender, EventArgs e)
        {
            this.int_14 = this.comboBox8.SelectedIndex;
        }

        private void comboBox8_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_15 = this.comboBox8.SelectedIndex;
            if (this.int_15 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_15 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox9.SelectedIndex)
            {
                this.comboBox9.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_14;
            }
            if (this.int_15 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_14;
            }
        }

        private void comboBox9_Click(object sender, EventArgs e)
        {
            this.int_16 = this.comboBox9.SelectedIndex;
        }

        private void comboBox9_Enter(object sender, EventArgs e)
        {
            this.int_16 = this.comboBox9.SelectedIndex;
        }

        private void comboBox9_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.int_17 = this.comboBox9.SelectedIndex;
            if (this.int_17 == this.comboBox_15.SelectedIndex)
            {
                this.comboBox_15.SelectedIndex = this.int_42;
            }
            if (this.int_17 == this.comboBox1.SelectedIndex)
            {
                this.comboBox1.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox3.SelectedIndex)
            {
                this.comboBox3.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox4.SelectedIndex)
            {
                this.comboBox4.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox5.SelectedIndex)
            {
                this.comboBox5.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox6.SelectedIndex)
            {
                this.comboBox6.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox7.SelectedIndex)
            {
                this.comboBox7.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox8.SelectedIndex)
            {
                this.comboBox8.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox2.SelectedIndex)
            {
                this.comboBox2.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_2.SelectedIndex)
            {
                this.comboBox_2.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_1.SelectedIndex)
            {
                this.comboBox_1.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_0.SelectedIndex)
            {
                this.comboBox_0.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_14.SelectedIndex)
            {
                this.comboBox_14.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_13.SelectedIndex)
            {
                this.comboBox_13.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_12.SelectedIndex)
            {
                this.comboBox_12.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_11.SelectedIndex)
            {
                this.comboBox_11.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_10.SelectedIndex)
            {
                this.comboBox_10.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_9.SelectedIndex)
            {
                this.comboBox_9.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_8.SelectedIndex)
            {
                this.comboBox_8.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_7.SelectedIndex)
            {
                this.comboBox_7.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_6.SelectedIndex)
            {
                this.comboBox_6.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_5.SelectedIndex)
            {
                this.comboBox_5.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_4.SelectedIndex)
            {
                this.comboBox_4.SelectedIndex = this.int_16;
            }
            if (this.int_17 == this.comboBox_3.SelectedIndex)
            {
                this.comboBox_3.SelectedIndex = this.int_16;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            this.dataGridView1.Rows[e.RowIndex].Cells[0].Value = e.RowIndex + 1;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_Userindex1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Userindex1_Load(object sender, EventArgs e)
        {
            this.bindingSource_0 = new BindingSource(this.list_0, string.Empty);
            this.dataGridView1.DataSource = this.bindingSource_0;
            this.dataGridView1.Columns[2].Width = 150;
            this.dataGridView1.Columns[2].HeaderText = "عنوان ستون";
        }

        private void InitializeComponent()
        {
            this.groupBox1 = new GroupBox();
            this.comboBox_15 = new ComboBox();
            this.label25 = new Label();
            this.comboBox_3 = new ComboBox();
            this.label13 = new Label();
            this.comboBox_4 = new ComboBox();
            this.label14 = new Label();
            this.comboBox_5 = new ComboBox();
            this.label15 = new Label();
            this.comboBox_6 = new ComboBox();
            this.label16 = new Label();
            this.comboBox_7 = new ComboBox();
            this.label17 = new Label();
            this.comboBox_8 = new ComboBox();
            this.label18 = new Label();
            this.comboBox_9 = new ComboBox();
            this.label19 = new Label();
            this.comboBox_10 = new ComboBox();
            this.label20 = new Label();
            this.comboBox_11 = new ComboBox();
            this.label21 = new Label();
            this.comboBox_12 = new ComboBox();
            this.label22 = new Label();
            this.comboBox_13 = new ComboBox();
            this.label23 = new Label();
            this.comboBox_14 = new ComboBox();
            this.label24 = new Label();
            this.comboBox_0 = new ComboBox();
            this.label12 = new Label();
            this.comboBox_1 = new ComboBox();
            this.label11 = new Label();
            this.comboBox_2 = new ComboBox();
            this.label10 = new Label();
            this.comboBox9 = new ComboBox();
            this.label9 = new Label();
            this.comboBox8 = new ComboBox();
            this.label8 = new Label();
            this.comboBox7 = new ComboBox();
            this.label7 = new Label();
            this.comboBox6 = new ComboBox();
            this.label6 = new Label();
            this.comboBox5 = new ComboBox();
            this.label5 = new Label();
            this.comboBox4 = new ComboBox();
            this.label4 = new Label();
            this.comboBox3 = new ComboBox();
            this.label3 = new Label();
            this.comboBox2 = new ComboBox();
            this.label2 = new Label();
            this.comboBox1 = new ComboBox();
            this.label1 = new Label();
            this.btn_Sbt = new RadButton();
            this.dataGridView1 = new DataGridView();
            this.button1 = new Button();
            this.button2 = new Button();
            this.Radif = new DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            this.btn_Sbt.BeginInit();
            ((ISupportInitialize) this.dataGridView1).BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.comboBox_15);
            this.groupBox1.Controls.Add(this.label25);
            this.groupBox1.Controls.Add(this.comboBox_3);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.comboBox_4);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.comboBox_5);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.comboBox_6);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.comboBox_7);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.comboBox_8);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Controls.Add(this.comboBox_9);
            this.groupBox1.Controls.Add(this.label19);
            this.groupBox1.Controls.Add(this.comboBox_10);
            this.groupBox1.Controls.Add(this.label20);
            this.groupBox1.Controls.Add(this.comboBox_11);
            this.groupBox1.Controls.Add(this.label21);
            this.groupBox1.Controls.Add(this.comboBox_12);
            this.groupBox1.Controls.Add(this.label22);
            this.groupBox1.Controls.Add(this.comboBox_13);
            this.groupBox1.Controls.Add(this.label23);
            this.groupBox1.Controls.Add(this.comboBox_14);
            this.groupBox1.Controls.Add(this.label24);
            this.groupBox1.Controls.Add(this.comboBox_0);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.comboBox_1);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.comboBox_2);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.comboBox9);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.comboBox8);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.comboBox7);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.comboBox6);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.comboBox5);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.comboBox4);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.comboBox3);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.comboBox2);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new Point(6, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x1ee, 0x180);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.comboBox_15.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_15.FormattingEnabled = true;
            this.comboBox_15.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_15.Location = new Point(6, 0x143);
            this.comboBox_15.Name = "comboBox25";
            this.comboBox_15.Size = new Size(0xb3, 0x16);
            this.comboBox_15.TabIndex = 0x34;
            this.comboBox_15.SelectedIndexChanged += new EventHandler(this.comboBox_15_SelectedIndexChanged);
            this.comboBox_15.Click += new EventHandler(this.comboBox_15_Click);
            this.comboBox_15.Enter += new EventHandler(this.comboBox_15_Enter);
            this.label25.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label25.Location = new Point(0xb6, 0x145);
            this.label25.Name = "label25";
            this.label25.Size = new Size(0x3d, 0x15);
            this.label25.TabIndex = 0x35;
            this.label25.Text = "ستون25:";
            this.comboBox_3.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_3.FormattingEnabled = true;
            this.comboBox_3.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_3.Location = new Point(6, 0x127);
            this.comboBox_3.Name = "comboBox24";
            this.comboBox_3.Size = new Size(0xb3, 0x16);
            this.comboBox_3.TabIndex = 40;
            this.comboBox_3.SelectedIndexChanged += new EventHandler(this.comboBox_3_SelectedIndexChanged);
            this.comboBox_3.Click += new EventHandler(this.comboBox_3_Click);
            this.comboBox_3.Enter += new EventHandler(this.comboBox_3_Enter);
            this.label13.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0xb6, 0x129);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x3d, 0x15);
            this.label13.TabIndex = 0x33;
            this.label13.Text = "ستون24:";
            this.comboBox_4.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_4.FormattingEnabled = true;
            this.comboBox_4.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_4.Location = new Point(6, 0x10b);
            this.comboBox_4.Name = "comboBox23";
            this.comboBox_4.Size = new Size(0xb3, 0x16);
            this.comboBox_4.TabIndex = 0x27;
            this.comboBox_4.SelectedIndexChanged += new EventHandler(this.comboBox_4_SelectedIndexChanged);
            this.comboBox_4.Click += new EventHandler(this.comboBox_4_Click);
            this.comboBox_4.Enter += new EventHandler(this.comboBox_4_Enter);
            this.label14.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label14.Location = new Point(0xb6, 0x10d);
            this.label14.Name = "label14";
            this.label14.Size = new Size(0x3d, 0x15);
            this.label14.TabIndex = 0x31;
            this.label14.Text = "ستون23:";
            this.comboBox_5.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_5.FormattingEnabled = true;
            this.comboBox_5.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_5.Location = new Point(6, 0xef);
            this.comboBox_5.Name = "comboBox22";
            this.comboBox_5.Size = new Size(0xb3, 0x16);
            this.comboBox_5.TabIndex = 0x26;
            this.comboBox_5.SelectedIndexChanged += new EventHandler(this.comboBox_5_SelectedIndexChanged);
            this.comboBox_5.Click += new EventHandler(this.comboBox_5_Click);
            this.comboBox_5.Enter += new EventHandler(this.comboBox_5_Enter);
            this.label15.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0xb6, 0xf1);
            this.label15.Name = "label15";
            this.label15.Size = new Size(0x3d, 0x15);
            this.label15.TabIndex = 0x2f;
            this.label15.Text = "ستون22:";
            this.comboBox_6.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_6.FormattingEnabled = true;
            this.comboBox_6.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_6.Location = new Point(6, 0xd3);
            this.comboBox_6.Name = "comboBox21";
            this.comboBox_6.Size = new Size(0xb3, 0x16);
            this.comboBox_6.TabIndex = 0x25;
            this.comboBox_6.SelectedIndexChanged += new EventHandler(this.comboBox_6_SelectedIndexChanged);
            this.comboBox_6.Click += new EventHandler(this.comboBox_6_Click);
            this.comboBox_6.Enter += new EventHandler(this.comboBox_6_Enter);
            this.label16.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label16.Location = new Point(0xb6, 0xd5);
            this.label16.Name = "label16";
            this.label16.Size = new Size(0x3d, 0x15);
            this.label16.TabIndex = 0x2d;
            this.label16.Text = "ستون21:";
            this.comboBox_7.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_7.FormattingEnabled = true;
            this.comboBox_7.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_7.Location = new Point(6, 0xb7);
            this.comboBox_7.Name = "comboBox20";
            this.comboBox_7.Size = new Size(0xb3, 0x16);
            this.comboBox_7.TabIndex = 0x24;
            this.comboBox_7.SelectedIndexChanged += new EventHandler(this.comboBox_7_SelectedIndexChanged);
            this.comboBox_7.Click += new EventHandler(this.comboBox_7_Click);
            this.comboBox_7.Enter += new EventHandler(this.comboBox_7_Enter);
            this.label17.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label17.Location = new Point(0xb6, 0xb9);
            this.label17.Name = "label17";
            this.label17.Size = new Size(0x3d, 0x15);
            this.label17.TabIndex = 0x2b;
            this.label17.Text = "ستون20:";
            this.comboBox_8.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_8.FormattingEnabled = true;
            this.comboBox_8.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_8.Location = new Point(6, 0x9b);
            this.comboBox_8.Name = "comboBox19";
            this.comboBox_8.Size = new Size(0xb3, 0x16);
            this.comboBox_8.TabIndex = 0x23;
            this.comboBox_8.SelectedIndexChanged += new EventHandler(this.comboBox_8_SelectedIndexChanged);
            this.comboBox_8.Click += new EventHandler(this.comboBox_8_Click);
            this.comboBox_8.Enter += new EventHandler(this.comboBox_8_Enter);
            this.label18.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label18.Location = new Point(0xb6, 0x9d);
            this.label18.Name = "label18";
            this.label18.Size = new Size(0x3d, 0x15);
            this.label18.TabIndex = 0x29;
            this.label18.Text = "ستون19:";
            this.comboBox_9.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_9.FormattingEnabled = true;
            this.comboBox_9.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_9.Location = new Point(6, 0x7f);
            this.comboBox_9.Name = "comboBox18";
            this.comboBox_9.Size = new Size(0xb3, 0x16);
            this.comboBox_9.TabIndex = 0x22;
            this.comboBox_9.SelectedIndexChanged += new EventHandler(this.comboBox_9_SelectedIndexChanged);
            this.comboBox_9.Click += new EventHandler(this.comboBox_9_Click);
            this.comboBox_9.Enter += new EventHandler(this.comboBox_9_Enter);
            this.label19.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label19.Location = new Point(0xb6, 0x81);
            this.label19.Name = "label19";
            this.label19.Size = new Size(0x3d, 0x15);
            this.label19.TabIndex = 0x27;
            this.label19.Text = "ستون18:";
            this.comboBox_10.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_10.FormattingEnabled = true;
            this.comboBox_10.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_10.Location = new Point(6, 0x63);
            this.comboBox_10.Name = "comboBox17";
            this.comboBox_10.Size = new Size(0xb3, 0x16);
            this.comboBox_10.TabIndex = 0x21;
            this.comboBox_10.SelectedIndexChanged += new EventHandler(this.comboBox_10_SelectedIndexChanged);
            this.comboBox_10.Click += new EventHandler(this.comboBox_10_Click);
            this.comboBox_10.Enter += new EventHandler(this.comboBox_10_Enter);
            this.label20.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label20.Location = new Point(0xb6, 0x65);
            this.label20.Name = "label20";
            this.label20.Size = new Size(0x3d, 0x15);
            this.label20.TabIndex = 0x25;
            this.label20.Text = "ستون17:";
            this.comboBox_11.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_11.FormattingEnabled = true;
            this.comboBox_11.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_11.Location = new Point(6, 0x47);
            this.comboBox_11.Name = "comboBox16";
            this.comboBox_11.Size = new Size(0xb3, 0x16);
            this.comboBox_11.TabIndex = 0x20;
            this.comboBox_11.SelectedIndexChanged += new EventHandler(this.comboBox_11_SelectedIndexChanged);
            this.comboBox_11.Click += new EventHandler(this.comboBox_11_Click);
            this.comboBox_11.Enter += new EventHandler(this.comboBox_11_Enter);
            this.label21.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label21.Location = new Point(0xb6, 0x49);
            this.label21.Name = "label21";
            this.label21.Size = new Size(0x3d, 0x15);
            this.label21.TabIndex = 0x23;
            this.label21.Text = "ستون16:";
            this.comboBox_12.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_12.FormattingEnabled = true;
            this.comboBox_12.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_12.Location = new Point(6, 0x2b);
            this.comboBox_12.Name = "comboBox15";
            this.comboBox_12.Size = new Size(0xb3, 0x16);
            this.comboBox_12.TabIndex = 0x1f;
            this.comboBox_12.SelectedIndexChanged += new EventHandler(this.comboBox_12_SelectedIndexChanged);
            this.comboBox_12.Click += new EventHandler(this.comboBox_12_Click);
            this.comboBox_12.Enter += new EventHandler(this.comboBox_12_Enter);
            this.label22.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label22.Location = new Point(0xb6, 0x2d);
            this.label22.Name = "label22";
            this.label22.Size = new Size(0x3d, 0x15);
            this.label22.TabIndex = 0x21;
            this.label22.Text = "ستون15:";
            this.comboBox_13.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_13.FormattingEnabled = true;
            this.comboBox_13.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_13.Location = new Point(6, 15);
            this.comboBox_13.Name = "comboBox14";
            this.comboBox_13.Size = new Size(0xb3, 0x16);
            this.comboBox_13.TabIndex = 30;
            this.comboBox_13.SelectedIndexChanged += new EventHandler(this.comboBox_13_SelectedIndexChanged);
            this.comboBox_13.Click += new EventHandler(this.comboBox_13_Click);
            this.comboBox_13.Enter += new EventHandler(this.comboBox_13_Enter);
            this.label23.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label23.Location = new Point(0xb6, 0x11);
            this.label23.Name = "label23";
            this.label23.Size = new Size(0x3d, 0x15);
            this.label23.TabIndex = 0x1f;
            this.label23.Text = "ستون14:";
            this.comboBox_14.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_14.FormattingEnabled = true;
            this.comboBox_14.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_14.Location = new Point(0xfb, 0x15f);
            this.comboBox_14.Name = "comboBox13";
            this.comboBox_14.Size = new Size(0xb3, 0x16);
            this.comboBox_14.TabIndex = 0x1d;
            this.comboBox_14.SelectedIndexChanged += new EventHandler(this.comboBox_14_SelectedIndexChanged);
            this.comboBox_14.Click += new EventHandler(this.comboBox_14_Click);
            this.comboBox_14.Enter += new EventHandler(this.comboBox_14_Enter);
            this.label24.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label24.Location = new Point(0x1ab, 0x161);
            this.label24.Name = "label24";
            this.label24.Size = new Size(0x3d, 0x15);
            this.label24.TabIndex = 0x1d;
            this.label24.Text = "ستون13:";
            this.comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_0.FormattingEnabled = true;
            this.comboBox_0.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_0.Location = new Point(0xfb, 0x143);
            this.comboBox_0.Name = "comboBox12";
            this.comboBox_0.Size = new Size(0xb3, 0x16);
            this.comboBox_0.TabIndex = 0x1c;
            this.comboBox_0.SelectedIndexChanged += new EventHandler(this.comboBox_0_SelectedIndexChanged);
            this.comboBox_0.Click += new EventHandler(this.svazysMcbZ);
            this.comboBox_0.Enter += new EventHandler(this.comboBox_0_Enter);
            this.label12.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(0x1b4, 0x145);
            this.label12.Name = "label12";
            this.label12.Size = new Size(50, 0x15);
            this.label12.TabIndex = 0x1b;
            this.label12.Text = "ستون12:";
            this.comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_1.FormattingEnabled = true;
            this.comboBox_1.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_1.Location = new Point(0xfb, 0x127);
            this.comboBox_1.Name = "comboBox11";
            this.comboBox_1.Size = new Size(0xb3, 0x16);
            this.comboBox_1.TabIndex = 0x1a;
            this.comboBox_1.SelectedIndexChanged += new EventHandler(this.comboBox_1_SelectedIndexChanged);
            this.comboBox_1.Click += new EventHandler(this.comboBox_1_Click);
            this.comboBox_1.Enter += new EventHandler(this.comboBox_1_Enter);
            this.label11.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(0x1b4, 0x129);
            this.label11.Name = "label11";
            this.label11.Size = new Size(50, 0x15);
            this.label11.TabIndex = 0x19;
            this.label11.Text = "ستون11:";
            this.comboBox_2.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox_2.FormattingEnabled = true;
            this.comboBox_2.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox_2.Location = new Point(0xfb, 0x10b);
            this.comboBox_2.Name = "comboBox10";
            this.comboBox_2.Size = new Size(0xb3, 0x16);
            this.comboBox_2.TabIndex = 0x18;
            this.comboBox_2.SelectedIndexChanged += new EventHandler(this.comboBox_2_SelectedIndexChanged);
            this.comboBox_2.Click += new EventHandler(this.comboBox_2_Click);
            this.comboBox_2.Enter += new EventHandler(this.comboBox_2_Enter);
            this.label10.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x1b4, 0x10d);
            this.label10.Name = "label10";
            this.label10.Size = new Size(50, 0x15);
            this.label10.TabIndex = 0x17;
            this.label10.Text = "ستون10:";
            this.comboBox9.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox9.FormattingEnabled = true;
            this.comboBox9.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox9.Location = new Point(0xfb, 0xef);
            this.comboBox9.Name = "comboBox9";
            this.comboBox9.Size = new Size(0xb3, 0x16);
            this.comboBox9.TabIndex = 0x16;
            this.comboBox9.SelectedIndexChanged += new EventHandler(this.comboBox9_SelectedIndexChanged);
            this.comboBox9.Click += new EventHandler(this.comboBox9_Click);
            this.comboBox9.Enter += new EventHandler(this.comboBox9_Enter);
            this.label9.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0x1b4, 0xf1);
            this.label9.Name = "label9";
            this.label9.Size = new Size(50, 0x15);
            this.label9.TabIndex = 0x15;
            this.label9.Text = "ستون9:";
            this.comboBox8.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox8.FormattingEnabled = true;
            this.comboBox8.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox8.Location = new Point(0xfb, 0xd3);
            this.comboBox8.Name = "comboBox8";
            this.comboBox8.Size = new Size(0xb3, 0x16);
            this.comboBox8.TabIndex = 20;
            this.comboBox8.SelectedIndexChanged += new EventHandler(this.comboBox8_SelectedIndexChanged);
            this.comboBox8.Click += new EventHandler(this.comboBox8_Click);
            this.comboBox8.Enter += new EventHandler(this.comboBox8_Enter);
            this.label8.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x1b4, 0xd5);
            this.label8.Name = "label8";
            this.label8.Size = new Size(50, 0x15);
            this.label8.TabIndex = 0x13;
            this.label8.Text = "ستون8:";
            this.comboBox7.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox7.FormattingEnabled = true;
            this.comboBox7.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox7.Location = new Point(0xfb, 0xb7);
            this.comboBox7.Name = "comboBox7";
            this.comboBox7.Size = new Size(0xb3, 0x16);
            this.comboBox7.TabIndex = 0x12;
            this.comboBox7.SelectedIndexChanged += new EventHandler(this.comboBox7_SelectedIndexChanged);
            this.comboBox7.Click += new EventHandler(this.comboBox7_Click);
            this.comboBox7.Enter += new EventHandler(this.comboBox7_Enter);
            this.label7.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x1b4, 0xb9);
            this.label7.Name = "label7";
            this.label7.Size = new Size(50, 0x15);
            this.label7.TabIndex = 0x11;
            this.label7.Text = "ستون7:";
            this.comboBox6.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox6.FormattingEnabled = true;
            this.comboBox6.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox6.Location = new Point(0xfb, 0x9b);
            this.comboBox6.Name = "comboBox6";
            this.comboBox6.Size = new Size(0xb3, 0x16);
            this.comboBox6.TabIndex = 0x10;
            this.comboBox6.SelectedIndexChanged += new EventHandler(this.comboBox6_SelectedIndexChanged);
            this.comboBox6.Click += new EventHandler(this.comboBox6_Click);
            this.comboBox6.Enter += new EventHandler(this.comboBox6_Enter);
            this.label6.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x1b4, 0x9d);
            this.label6.Name = "label6";
            this.label6.Size = new Size(50, 0x15);
            this.label6.TabIndex = 15;
            this.label6.Text = "ستون6:";
            this.comboBox5.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox5.FormattingEnabled = true;
            this.comboBox5.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox5.Location = new Point(0xfb, 0x7f);
            this.comboBox5.Name = "comboBox5";
            this.comboBox5.Size = new Size(0xb3, 0x16);
            this.comboBox5.TabIndex = 14;
            this.comboBox5.SelectedIndexChanged += new EventHandler(this.comboBox5_SelectedIndexChanged);
            this.comboBox5.Click += new EventHandler(this.comboBox5_Click);
            this.comboBox5.Enter += new EventHandler(this.comboBox5_Enter);
            this.label5.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x1b4, 0x81);
            this.label5.Name = "label5";
            this.label5.Size = new Size(50, 0x15);
            this.label5.TabIndex = 13;
            this.label5.Text = "ستون5:";
            this.comboBox4.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox4.FormattingEnabled = true;
            this.comboBox4.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox4.Location = new Point(0xfb, 0x63);
            this.comboBox4.Name = "comboBox4";
            this.comboBox4.Size = new Size(0xb3, 0x16);
            this.comboBox4.TabIndex = 12;
            this.comboBox4.SelectedIndexChanged += new EventHandler(this.comboBox4_SelectedIndexChanged);
            this.comboBox4.Click += new EventHandler(this.comboBox4_Click);
            this.comboBox4.Enter += new EventHandler(this.comboBox4_Enter);
            this.label4.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x1b4, 0x65);
            this.label4.Name = "label4";
            this.label4.Size = new Size(50, 0x15);
            this.label4.TabIndex = 11;
            this.label4.Text = "ستون4:";
            this.comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox3.FormattingEnabled = true;
            this.comboBox3.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox3.Location = new Point(0xfb, 0x47);
            this.comboBox3.Name = "comboBox3";
            this.comboBox3.Size = new Size(0xb3, 0x16);
            this.comboBox3.TabIndex = 10;
            this.comboBox3.SelectedIndexChanged += new EventHandler(this.comboBox3_SelectedIndexChanged);
            this.comboBox3.Click += new EventHandler(this.comboBox3_Click);
            this.comboBox3.Enter += new EventHandler(this.comboBox3_Enter);
            this.label3.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x1b4, 0x49);
            this.label3.Name = "label3";
            this.label3.Size = new Size(50, 0x15);
            this.label3.TabIndex = 9;
            this.label3.Text = "ستون3:";
            this.comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox2.Location = new Point(0xfb, 0x2b);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new Size(0xb3, 0x16);
            this.comboBox2.TabIndex = 8;
            this.comboBox2.SelectedIndexChanged += new EventHandler(this.comboBox2_SelectedIndexChanged);
            this.comboBox2.Click += new EventHandler(this.comboBox2_Click);
            this.comboBox2.Enter += new EventHandler(this.comboBox2_Enter);
            this.label2.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x1b4, 0x2d);
            this.label2.Name = "label2";
            this.label2.Size = new Size(50, 0x15);
            this.label2.TabIndex = 7;
            this.label2.Text = "ستون2:";
            this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] { 
                "کد سفارش", "کد مشتری", "نام مشتری", "مدل دستگاه", "ایراد", "سریال دستگاه", "متعلقات", "سایر خدمات", "کد تعمیرکار", "قطعات مصرفی", "هزینه تعمیر", "ساعت ثبت", "تاریخ ثبت", "تاریخ تعمیر", "تاریخ تحویل", "توضیحات",
                "وضعیت تحویل", "قفسه نگهداری", "پیش پرداخت", "بارکد", "هزینه خدمات", "اجرت تعمیر و هزینه قطعات", "موعد تحویل", "غیرقابل تعمیر", "گروه دستگاه"
            });
            this.comboBox1.Location = new Point(0xfb, 15);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new Size(0xb3, 0x16);
            this.comboBox1.TabIndex = 6;
            this.comboBox1.SelectedIndexChanged += new EventHandler(this.comboBox1_SelectedIndexChanged);
            this.comboBox1.Click += new EventHandler(this.comboBox1_Click);
            this.comboBox1.Enter += new EventHandler(this.comboBox1_Enter);
            this.label1.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x1b4, 0x11);
            this.label1.Name = "label1";
            this.label1.Size = new Size(50, 0x15);
            this.label1.TabIndex = 5;
            this.label1.Text = "ستون1:";
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sbt.Location = new Point(0xd4, 0x1e2);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x53, 0x1f);
            this.btn_Sbt.TabIndex = 6;
            this.btn_Sbt.Text = "ذخیره";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] { this.Radif });
            this.dataGridView1.Location = new Point(6, 6);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new Size(0x1ee, 470);
            this.dataGridView1.TabIndex = 7;
            this.dataGridView1.CellContentClick += new DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
            this.button1.Location = new Point(0x1a9, 0x1e2);
            this.button1.Name = "button1";
            this.button1.Size = new Size(0x4b, 0x17);
            this.button1.TabIndex = 8;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new EventHandler(this.button1_Click);
            this.button2.Location = new Point(0x144, 0x1e2);
            this.button2.Name = "button2";
            this.button2.Size = new Size(0x4b, 0x17);
            this.button2.TabIndex = 9;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new EventHandler(this.button2_Click);
            this.Radif.HeaderText = "ترتیب ستون";
            this.Radif.Name = "Radif";
            this.Radif.ReadOnly = true;
            this.Radif.Width = 90;
            base.AcceptButton = this.btn_Sbt;
            base.AutoScaleDimensions = new SizeF(7f, 14f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x1fb, 0x205);
            base.Controls.Add(this.button2);
            base.Controls.Add(this.button1);
            base.Controls.Add(this.dataGridView1);
            base.Controls.Add(this.btn_Sbt);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Userindex";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ویرایش ترتیب ستون های جستجوی سفارشات";
            base.Load += new EventHandler(this.Frm_Userindex1_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Userindex1_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.btn_Sbt.EndInit();
            ((ISupportInitialize) this.dataGridView1).EndInit();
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

        private void svazysMcbZ(object sender, EventArgs e)
        {
            this.int_22 = this.comboBox_0.SelectedIndex;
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
    }
}

