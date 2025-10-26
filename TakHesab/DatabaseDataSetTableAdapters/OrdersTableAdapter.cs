namespace TakHesab.DatabaseDataSetTableAdapters
{
    using System;
    using System.CodeDom.Compiler;
    using System.ComponentModel;
    using System.ComponentModel.Design;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using System.Diagnostics;
    using TakHesab;

    [HelpKeyword("vs.data.TableAdapter"), ToolboxItem(true), DesignerCategory("code"), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), DataObject(true)]
    public class OrdersTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public OrdersTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Delete, true)]
        public virtual int Delete(int Original_ID, int? Original_Ctm_ID, string Original_Reg_Time, string Original_Reg_Date, string Original_Mob_Type, string Original_Brd_Serial, bool? Original_Repaired, string Original_Repaired_Date, bool? Original_Delivered, string Original_Delivered_Date, int? Original_Repairman_ID, string Original_Ctm_FullName, double? Original_Repair_Cost, double? Original_Com_Cost, double? Original_TotalCost, double? Original_ComTSPrice, string Original_Place_1, double? Original_Bestankaramount, string Original_Settype, string Original_Barcode, double? Original_Servicecost, double? Original_RCcost, bool? Original_Nashod, double? Original_Mandeh, double? Original_Takhfif, string Original_Maxsoodcom, bool? Original_Orderback, string Original_codebestankar, string Original_txt_123, double? Original_num_11, int? Original_num_12, bool? Original_chk_11)
        {
            int num2;
            this.Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
            if (Original_Ctm_ID.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 0;
                this.Adapter.DeleteCommand.Parameters[2].Value = Original_Ctm_ID.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 1;
                this.Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Original_Reg_Time == null)
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 1;
                this.Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 0;
                this.Adapter.DeleteCommand.Parameters[4].Value = Original_Reg_Time;
            }
            if (Original_Reg_Date == null)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_Reg_Date;
            }
            if (Original_Mob_Type == null)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_Mob_Type;
            }
            if (Original_Brd_Serial == null)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_Brd_Serial;
            }
            if (Original_Repaired.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_Repaired.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
            }
            if (Original_Repaired_Date == null)
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[14].Value = Original_Repaired_Date;
            }
            if (Original_Delivered.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = Original_Delivered.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (Original_Delivered_Date == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = Original_Delivered_Date;
            }
            if (Original_Repairman_ID.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[20].Value = Original_Repairman_ID.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Original_Ctm_FullName == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = Original_Ctm_FullName;
            }
            if (Original_Repair_Cost.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = Original_Repair_Cost.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = DBNull.Value;
            }
            if (Original_Com_Cost.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = Original_Com_Cost.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            if (Original_TotalCost.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x1b].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x1c].Value = Original_TotalCost.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1b].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            if (Original_ComTSPrice.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x1d].Value = 0;
                this.Adapter.DeleteCommand.Parameters[30].Value = Original_ComTSPrice.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1d].Value = 1;
                this.Adapter.DeleteCommand.Parameters[30].Value = DBNull.Value;
            }
            if (Original_Place_1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x1f].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1f].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x20].Value = Original_Place_1;
            }
            if (Original_Bestankaramount.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x21].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x22].Value = Original_Bestankaramount.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x21].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x22].Value = DBNull.Value;
            }
            if (Original_Settype == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x23].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x24].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x23].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x24].Value = Original_Settype;
            }
            if (Original_Barcode == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x25].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x26].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x25].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x26].Value = Original_Barcode;
            }
            if (Original_Servicecost.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x27].Value = 0;
                this.Adapter.DeleteCommand.Parameters[40].Value = Original_Servicecost.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x27].Value = 1;
                this.Adapter.DeleteCommand.Parameters[40].Value = DBNull.Value;
            }
            if (Original_RCcost.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x29].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x2a].Value = Original_RCcost.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x29].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x2a].Value = DBNull.Value;
            }
            if (Original_Nashod.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x2b].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x2c].Value = Original_Nashod.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x2b].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x2c].Value = DBNull.Value;
            }
            if (Original_Mandeh.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x2d].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x2e].Value = Original_Mandeh.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x2d].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x2e].Value = DBNull.Value;
            }
            if (Original_Takhfif.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x2f].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x30].Value = Original_Takhfif.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x2f].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x30].Value = DBNull.Value;
            }
            if (Original_Maxsoodcom == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x31].Value = 1;
                this.Adapter.DeleteCommand.Parameters[50].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x31].Value = 0;
                this.Adapter.DeleteCommand.Parameters[50].Value = Original_Maxsoodcom;
            }
            if (Original_Orderback.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x33].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x34].Value = Original_Orderback.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x33].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x34].Value = DBNull.Value;
            }
            if (Original_codebestankar == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x35].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x36].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x35].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x36].Value = Original_codebestankar;
            }
            if (Original_txt_123 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x37].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x38].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x37].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x38].Value = Original_txt_123;
            }
            if (Original_num_11.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x39].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x3a].Value = Original_num_11.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x39].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x3a].Value = DBNull.Value;
            }
            if (Original_num_12.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x3b].Value = 0;
                this.Adapter.DeleteCommand.Parameters[60].Value = Original_num_12.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x3b].Value = 1;
                this.Adapter.DeleteCommand.Parameters[60].Value = DBNull.Value;
            }
            if (Original_chk_11.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x3d].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x3e].Value = Original_chk_11.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x3d].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x3e].Value = DBNull.Value;
            }
            ConnectionState state = this.Adapter.DeleteCommand.Connection.State;
            if ((this.Adapter.DeleteCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
            {
                this.Adapter.DeleteCommand.Connection.Open();
            }
            try
            {
                num2 = this.Adapter.DeleteCommand.ExecuteNonQuery();
            }
            finally
            {
                if (state == ConnectionState.Closed)
                {
                    this.Adapter.DeleteCommand.Connection.Close();
                }
            }
            return num2;
        }

        [HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Fill, true), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Fill(DatabaseDataSet.OrdersDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Fill, false)]
        public virtual int FillBynr(DatabaseDataSet.OrdersDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[1];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Fill, false), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int FillByrt(DatabaseDataSet.OrdersDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[2];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Select, true)]
        public virtual DatabaseDataSet.OrdersDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            DatabaseDataSet.OrdersDataTable dataTable = new DatabaseDataSet.OrdersDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Select, false)]
        public virtual DatabaseDataSet.OrdersDataTable GetDataBy()
        {
            this.Adapter.SelectCommand = this.CommandCollection[1];
            DatabaseDataSet.OrdersDataTable dataTable = new DatabaseDataSet.OrdersDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Select, false)]
        public virtual DatabaseDataSet.OrdersDataTable GetDataBy1()
        {
            this.Adapter.SelectCommand = this.CommandCollection[2];
            DatabaseDataSet.OrdersDataTable dataTable = new DatabaseDataSet.OrdersDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Insert, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Insert(int? Ctm_ID, string Reg_Time, string Reg_Date, string Mob_Type, string Brd_Serial, string Accessories, string Problems, string Services, bool? Repaired, string Repaired_Date, bool? Delivered, string Delivered_Date, int? Repairman_ID, string Description, string Ctm_FullName, double? Repair_Cost, double? Com_Cost, double? TotalCost, double? nullable_0, string Component, string Place_1, double? Bestankaramount, string Settype, string Barcode, double? Servicecost, double? RCcost, bool? Nashod, double? Mandeh, double? Takhfif, string Maxsoodcom, bool? Orderback, string Richtext1, string codebestankar, string txt_123, string txt_124, double? num_11, int? num_12, bool? chk_11, string txt_ramz, string guarantycom)
        {
            int num2;
            if (Ctm_ID.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0].Value = Ctm_ID.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
            }
            if (Reg_Time == null)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = Reg_Time;
            }
            if (Reg_Date == null)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = Reg_Date;
            }
            if (Mob_Type == null)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = Mob_Type;
            }
            if (Brd_Serial == null)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = Brd_Serial;
            }
            if (Accessories == null)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = Accessories;
            }
            if (Problems == null)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = Problems;
            }
            if (Services == null)
            {
                this.Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[7].Value = Services;
            }
            if (Repaired.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[8].Value = Repaired.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Repaired_Date == null)
            {
                this.Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[9].Value = Repaired_Date;
            }
            if (Delivered.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[10].Value = Delivered.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Delivered_Date == null)
            {
                this.Adapter.InsertCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[11].Value = Delivered_Date;
            }
            if (Repairman_ID.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[12].Value = Repairman_ID.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[12].Value = DBNull.Value;
            }
            if (Description == null)
            {
                this.Adapter.InsertCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[13].Value = Description;
            }
            if (Ctm_FullName == null)
            {
                this.Adapter.InsertCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[14].Value = Ctm_FullName;
            }
            if (Repair_Cost.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[15].Value = Repair_Cost.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[15].Value = DBNull.Value;
            }
            if (Com_Cost.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x10].Value = Com_Cost.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (TotalCost.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x11].Value = TotalCost.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x11].Value = DBNull.Value;
            }
            if (nullable_0.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x12].Value = nullable_0.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x12].Value = DBNull.Value;
            }
            if (Component == null)
            {
                this.Adapter.InsertCommand.Parameters[0x13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x13].Value = Component;
            }
            if (Place_1 == null)
            {
                this.Adapter.InsertCommand.Parameters[20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[20].Value = Place_1;
            }
            if (Bestankaramount.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x15].Value = Bestankaramount.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x15].Value = DBNull.Value;
            }
            if (Settype == null)
            {
                this.Adapter.InsertCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x16].Value = Settype;
            }
            if (Barcode == null)
            {
                this.Adapter.InsertCommand.Parameters[0x17].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x17].Value = Barcode;
            }
            if (Servicecost.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x18].Value = Servicecost.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x18].Value = DBNull.Value;
            }
            if (RCcost.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x19].Value = RCcost.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x19].Value = DBNull.Value;
            }
            if (Nashod.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x1a].Value = Nashod.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            if (Mandeh.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x1b].Value = Mandeh.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x1b].Value = DBNull.Value;
            }
            if (Takhfif.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x1c].Value = Takhfif.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            if (Maxsoodcom == null)
            {
                this.Adapter.InsertCommand.Parameters[0x1d].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x1d].Value = Maxsoodcom;
            }
            if (Orderback.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[30].Value = Orderback.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[30].Value = DBNull.Value;
            }
            if (Richtext1 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x1f].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x1f].Value = Richtext1;
            }
            if (codebestankar == null)
            {
                this.Adapter.InsertCommand.Parameters[0x20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x20].Value = codebestankar;
            }
            if (txt_123 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x21].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x21].Value = txt_123;
            }
            if (txt_124 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x22].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x22].Value = txt_124;
            }
            if (num_11.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x23].Value = num_11.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x23].Value = DBNull.Value;
            }
            if (num_12.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x24].Value = num_12.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x24].Value = DBNull.Value;
            }
            if (chk_11.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x25].Value = chk_11.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x25].Value = DBNull.Value;
            }
            if (txt_ramz == null)
            {
                this.Adapter.InsertCommand.Parameters[0x26].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x26].Value = txt_ramz;
            }
            if (guarantycom == null)
            {
                this.Adapter.InsertCommand.Parameters[0x27].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x27].Value = guarantycom;
            }
            ConnectionState state = this.Adapter.InsertCommand.Connection.State;
            if ((this.Adapter.InsertCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
            {
                this.Adapter.InsertCommand.Connection.Open();
            }
            try
            {
                num2 = this.Adapter.InsertCommand.ExecuteNonQuery();
            }
            finally
            {
                if (state == ConnectionState.Closed)
                {
                    this.Adapter.InsertCommand.Connection.Close();
                }
            }
            return num2;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        private void method_0()
        {
            this.sqlDataAdapter_0 = new SqlDataAdapter();
            DataTableMapping mapping = new DataTableMapping {
                SourceTable = "Table",
                DataSetTable = "Orders",
                ColumnMappings = { 
                    { 
                        "ID",
                        "ID"
                    },
                    { 
                        "Ctm_ID",
                        "Ctm_ID"
                    },
                    { 
                        "Reg_Time",
                        "Reg_Time"
                    },
                    { 
                        "Reg_Date",
                        "Reg_Date"
                    },
                    { 
                        "Mob_Type",
                        "Mob_Type"
                    },
                    { 
                        "Brd_Serial",
                        "Brd_Serial"
                    },
                    { 
                        "Accessories",
                        "Accessories"
                    },
                    { 
                        "Problems",
                        "Problems"
                    },
                    { 
                        "Services",
                        "Services"
                    },
                    { 
                        "Repaired",
                        "Repaired"
                    },
                    { 
                        "Repaired_Date",
                        "Repaired_Date"
                    },
                    { 
                        "Delivered",
                        "Delivered"
                    },
                    { 
                        "Delivered_Date",
                        "Delivered_Date"
                    },
                    { 
                        "Repairman_ID",
                        "Repairman_ID"
                    },
                    { 
                        "Description",
                        "Description"
                    },
                    { 
                        "Ctm_FullName",
                        "Ctm_FullName"
                    },
                    { 
                        "Repair_Cost",
                        "Repair_Cost"
                    },
                    { 
                        "Com_Cost",
                        "Com_Cost"
                    },
                    { 
                        "TotalCost",
                        "TotalCost"
                    },
                    { 
                        "ComTSPrice",
                        "ComTSPrice"
                    },
                    { 
                        "Component",
                        "Component"
                    },
                    { 
                        "Place_1",
                        "Place_1"
                    },
                    { 
                        "Bestankaramount",
                        "Bestankaramount"
                    },
                    { 
                        "Settype",
                        "Settype"
                    },
                    { 
                        "Barcode",
                        "Barcode"
                    },
                    { 
                        "Servicecost",
                        "Servicecost"
                    },
                    { 
                        "RCcost",
                        "RCcost"
                    },
                    { 
                        "Nashod",
                        "Nashod"
                    },
                    { 
                        "Mandeh",
                        "Mandeh"
                    },
                    { 
                        "Takhfif",
                        "Takhfif"
                    },
                    { 
                        "Maxsoodcom",
                        "Maxsoodcom"
                    },
                    { 
                        "Orderback",
                        "Orderback"
                    },
                    { 
                        "Richtext1",
                        "Richtext1"
                    },
                    { 
                        "codebestankar",
                        "codebestankar"
                    },
                    { 
                        "txt_123",
                        "txt_123"
                    },
                    { 
                        "txt_124",
                        "txt_124"
                    },
                    { 
                        "num_11",
                        "num_11"
                    },
                    { 
                        "num_12",
                        "num_12"
                    },
                    { 
                        "chk_11",
                        "chk_11"
                    },
                    { 
                        "txt_ramz",
                        "txt_ramz"
                    },
                    { 
                        "guarantycom",
                        "guarantycom"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[Orders] WHERE (([ID] = @Original_ID) AND ((@IsNull_Ctm_ID = 1 AND [Ctm_ID] IS NULL) OR ([Ctm_ID] = @Original_Ctm_ID)) AND ((@IsNull_Reg_Time = 1 AND [Reg_Time] IS NULL) OR ([Reg_Time] = @Original_Reg_Time)) AND ((@IsNull_Reg_Date = 1 AND [Reg_Date] IS NULL) OR ([Reg_Date] = @Original_Reg_Date)) AND ((@IsNull_Mob_Type = 1 AND [Mob_Type] IS NULL) OR ([Mob_Type] = @Original_Mob_Type)) AND ((@IsNull_Brd_Serial = 1 AND [Brd_Serial] IS NULL) OR ([Brd_Serial] = @Original_Brd_Serial)) AND ((@IsNull_Repaired = 1 AND [Repaired] IS NULL) OR ([Repaired] = @Original_Repaired)) AND ((@IsNull_Repaired_Date = 1 AND [Repaired_Date] IS NULL) OR ([Repaired_Date] = @Original_Repaired_Date)) AND ((@IsNull_Delivered = 1 AND [Delivered] IS NULL) OR ([Delivered] = @Original_Delivered)) AND ((@IsNull_Delivered_Date = 1 AND [Delivered_Date] IS NULL) OR ([Delivered_Date] = @Original_Delivered_Date)) AND ((@IsNull_Repairman_ID = 1 AND [Repairman_ID] IS NULL) OR ([Repairman_ID] = @Original_Repairman_ID)) AND ((@IsNull_Ctm_FullName = 1 AND [Ctm_FullName] IS NULL) OR ([Ctm_FullName] = @Original_Ctm_FullName)) AND ((@IsNull_Repair_Cost = 1 AND [Repair_Cost] IS NULL) OR ([Repair_Cost] = @Original_Repair_Cost)) AND ((@IsNull_Com_Cost = 1 AND [Com_Cost] IS NULL) OR ([Com_Cost] = @Original_Com_Cost)) AND ((@IsNull_TotalCost = 1 AND [TotalCost] IS NULL) OR ([TotalCost] = @Original_TotalCost)) AND ((@IsNull_ComTSPrice = 1 AND [ComTSPrice] IS NULL) OR ([ComTSPrice] = @Original_ComTSPrice)) AND ((@IsNull_Place_1 = 1 AND [Place_1] IS NULL) OR ([Place_1] = @Original_Place_1)) AND ((@IsNull_Bestankaramount = 1 AND [Bestankaramount] IS NULL) OR ([Bestankaramount] = @Original_Bestankaramount)) AND ((@IsNull_Settype = 1 AND [Settype] IS NULL) OR ([Settype] = @Original_Settype)) AND ((@IsNull_Barcode = 1 AND [Barcode] IS NULL) OR ([Barcode] = @Original_Barcode)) AND ((@IsNull_Servicecost = 1 AND [Servicecost] IS NULL) OR ([Servicecost] = @Original_Servicecost)) AND ((@IsNull_RCcost = 1 AND [RCcost] IS NULL) OR ([RCcost] = @Original_RCcost)) AND ((@IsNull_Nashod = 1 AND [Nashod] IS NULL) OR ([Nashod] = @Original_Nashod)) AND ((@IsNull_Mandeh = 1 AND [Mandeh] IS NULL) OR ([Mandeh] = @Original_Mandeh)) AND ((@IsNull_Takhfif = 1 AND [Takhfif] IS NULL) OR ([Takhfif] = @Original_Takhfif)) AND ((@IsNull_Maxsoodcom = 1 AND [Maxsoodcom] IS NULL) OR ([Maxsoodcom] = @Original_Maxsoodcom)) AND ((@IsNull_Orderback = 1 AND [Orderback] IS NULL) OR ([Orderback] = @Original_Orderback)) AND ((@IsNull_codebestankar = 1 AND [codebestankar] IS NULL) OR ([codebestankar] = @Original_codebestankar)) AND ((@IsNull_txt_123 = 1 AND [txt_123] IS NULL) OR ([txt_123] = @Original_txt_123)) AND ((@IsNull_num_11 = 1 AND [num_11] IS NULL) OR ([num_11] = @Original_num_11)) AND ((@IsNull_num_12 = 1 AND [num_12] IS NULL) OR ([num_12] = @Original_num_12)) AND ((@IsNull_chk_11 = 1 AND [chk_11] IS NULL) OR ([chk_11] = @Original_chk_11)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Reg_Time", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Reg_Time", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Reg_Time", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Reg_Time", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Reg_Date", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Reg_Date", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Reg_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Reg_Date", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Mob_Type", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Mob_Type", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Mob_Type", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Mob_Type", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Brd_Serial", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Brd_Serial", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Brd_Serial", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Brd_Serial", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Repaired", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Repaired", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Repaired", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Repaired", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Repaired_Date", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Repaired_Date", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Repaired_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Repaired_Date", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Delivered", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Delivered", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Delivered", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Delivered", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Delivered_Date", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Delivered_Date", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Delivered_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Delivered_Date", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Repairman_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Repairman_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Repairman_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Repairman_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_FullName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_FullName", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Ctm_FullName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_FullName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Repair_Cost", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Repair_Cost", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Repair_Cost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Repair_Cost", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_Cost", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Cost", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_Cost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_Cost", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_TotalCost", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TotalCost", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_TotalCost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "TotalCost", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_ComTSPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ComTSPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ComTSPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "ComTSPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Place_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Place_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Place_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Place_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Bestankaramount", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Bestankaramount", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Bestankaramount", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Bestankaramount", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Settype", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Settype", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Settype", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Settype", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Barcode", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Barcode", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Barcode", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Barcode", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Servicecost", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Servicecost", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Servicecost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Servicecost", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_RCcost", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "RCcost", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_RCcost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "RCcost", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Nashod", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Nashod", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Nashod", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Nashod", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Mandeh", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Mandeh", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Mandeh", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Mandeh", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Takhfif", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Takhfif", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Takhfif", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Takhfif", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Maxsoodcom", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Maxsoodcom", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Maxsoodcom", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Maxsoodcom", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Orderback", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Orderback", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Orderback", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Orderback", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_codebestankar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "codebestankar", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_codebestankar", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "codebestankar", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_txt_123", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "txt_123", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_txt_123", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_123", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_num_11", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_11", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_num_11", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "num_11", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_num_12", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_12", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_num_12", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_12", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_chk_11", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "chk_11", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_chk_11", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "chk_11", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[Orders] ([Ctm_ID], [Reg_Time], [Reg_Date], [Mob_Type], [Brd_Serial], [Accessories], [Problems], [Services], [Repaired], [Repaired_Date], [Delivered], [Delivered_Date], [Repairman_ID], [Description], [Ctm_FullName], [Repair_Cost], [Com_Cost], [TotalCost], [ComTSPrice], [Component], [Place_1], [Bestankaramount], [Settype], [Barcode], [Servicecost], [RCcost], [Nashod], [Mandeh], [Takhfif], [Maxsoodcom], [Orderback], [Richtext1], [codebestankar], [txt_123], [txt_124], [num_11], [num_12], [chk_11], [txt_ramz], [guarantycom]) VALUES (@Ctm_ID, @Reg_Time, @Reg_Date, @Mob_Type, @Brd_Serial, @Accessories, @Problems, @Services, @Repaired, @Repaired_Date, @Delivered, @Delivered_Date, @Repairman_ID, @Description, @Ctm_FullName, @Repair_Cost, @Com_Cost, @TotalCost, @ComTSPrice, @Component, @Place_1, @Bestankaramount, @Settype, @Barcode, @Servicecost, @RCcost, @Nashod, @Mandeh, @Takhfif, @Maxsoodcom, @Orderback, @Richtext1, @codebestankar, @txt_123, @txt_124, @num_11, @num_12, @chk_11, @txt_ramz, @guarantycom);\r\nSELECT ID, Ctm_ID, Reg_Time, Reg_Date, Mob_Type, Brd_Serial, Accessories, Problems, Services, Repaired, Repaired_Date, Delivered, Delivered_Date, Repairman_ID, Description, Ctm_FullName, Repair_Cost, Com_Cost, TotalCost, ComTSPrice, Component, Place_1, Bestankaramount, Settype, Barcode, Servicecost, RCcost, Nashod, Mandeh, Takhfif, Maxsoodcom, Orderback, Richtext1, codebestankar, txt_123, txt_124, num_11, num_12, chk_11, txt_ramz, guarantycom FROM Orders WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Reg_Time", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Reg_Time", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Reg_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Reg_Date", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Mob_Type", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Mob_Type", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Brd_Serial", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Brd_Serial", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Accessories", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Accessories", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Problems", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Problems", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Services", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Services", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Repaired", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Repaired", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Repaired_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Repaired_Date", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Delivered", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Delivered", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Delivered_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Delivered_Date", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Repairman_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Repairman_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Description", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Ctm_FullName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_FullName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Repair_Cost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Repair_Cost", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_Cost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_Cost", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@TotalCost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "TotalCost", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@ComTSPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "ComTSPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Component", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Component", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Place_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Place_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Bestankaramount", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Bestankaramount", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Settype", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Settype", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Barcode", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Barcode", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Servicecost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Servicecost", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@RCcost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "RCcost", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Nashod", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Nashod", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Mandeh", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Mandeh", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Takhfif", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Takhfif", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Maxsoodcom", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Maxsoodcom", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Orderback", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Orderback", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Richtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@codebestankar", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "codebestankar", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@txt_123", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_123", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@txt_124", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_124", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@num_11", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "num_11", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@num_12", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_12", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@chk_11", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "chk_11", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@txt_ramz", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_ramz", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@guarantycom", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "guarantycom", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[Orders] SET [Ctm_ID] = @Ctm_ID, [Reg_Time] = @Reg_Time, [Reg_Date] = @Reg_Date, [Mob_Type] = @Mob_Type, [Brd_Serial] = @Brd_Serial, [Accessories] = @Accessories, [Problems] = @Problems, [Services] = @Services, [Repaired] = @Repaired, [Repaired_Date] = @Repaired_Date, [Delivered] = @Delivered, [Delivered_Date] = @Delivered_Date, [Repairman_ID] = @Repairman_ID, [Description] = @Description, [Ctm_FullName] = @Ctm_FullName, [Repair_Cost] = @Repair_Cost, [Com_Cost] = @Com_Cost, [TotalCost] = @TotalCost, [ComTSPrice] = @ComTSPrice, [Component] = @Component, [Place_1] = @Place_1, [Bestankaramount] = @Bestankaramount, [Settype] = @Settype, [Barcode] = @Barcode, [Servicecost] = @Servicecost, [RCcost] = @RCcost, [Nashod] = @Nashod, [Mandeh] = @Mandeh, [Takhfif] = @Takhfif, [Maxsoodcom] = @Maxsoodcom, [Orderback] = @Orderback, [Richtext1] = @Richtext1, [codebestankar] = @codebestankar, [txt_123] = @txt_123, [txt_124] = @txt_124, [num_11] = @num_11, [num_12] = @num_12, [chk_11] = @chk_11, [txt_ramz] = @txt_ramz, [guarantycom] = @guarantycom WHERE (([ID] = @Original_ID) AND ((@IsNull_Ctm_ID = 1 AND [Ctm_ID] IS NULL) OR ([Ctm_ID] = @Original_Ctm_ID)) AND ((@IsNull_Reg_Time = 1 AND [Reg_Time] IS NULL) OR ([Reg_Time] = @Original_Reg_Time)) AND ((@IsNull_Reg_Date = 1 AND [Reg_Date] IS NULL) OR ([Reg_Date] = @Original_Reg_Date)) AND ((@IsNull_Mob_Type = 1 AND [Mob_Type] IS NULL) OR ([Mob_Type] = @Original_Mob_Type)) AND ((@IsNull_Brd_Serial = 1 AND [Brd_Serial] IS NULL) OR ([Brd_Serial] = @Original_Brd_Serial)) AND ((@IsNull_Repaired = 1 AND [Repaired] IS NULL) OR ([Repaired] = @Original_Repaired)) AND ((@IsNull_Repaired_Date = 1 AND [Repaired_Date] IS NULL) OR ([Repaired_Date] = @Original_Repaired_Date)) AND ((@IsNull_Delivered = 1 AND [Delivered] IS NULL) OR ([Delivered] = @Original_Delivered)) AND ((@IsNull_Delivered_Date = 1 AND [Delivered_Date] IS NULL) OR ([Delivered_Date] = @Original_Delivered_Date)) AND ((@IsNull_Repairman_ID = 1 AND [Repairman_ID] IS NULL) OR ([Repairman_ID] = @Original_Repairman_ID)) AND ((@IsNull_Ctm_FullName = 1 AND [Ctm_FullName] IS NULL) OR ([Ctm_FullName] = @Original_Ctm_FullName)) AND ((@IsNull_Repair_Cost = 1 AND [Repair_Cost] IS NULL) OR ([Repair_Cost] = @Original_Repair_Cost)) AND ((@IsNull_Com_Cost = 1 AND [Com_Cost] IS NULL) OR ([Com_Cost] = @Original_Com_Cost)) AND ((@IsNull_TotalCost = 1 AND [TotalCost] IS NULL) OR ([TotalCost] = @Original_TotalCost)) AND ((@IsNull_ComTSPrice = 1 AND [ComTSPrice] IS NULL) OR ([ComTSPrice] = @Original_ComTSPrice)) AND ((@IsNull_Place_1 = 1 AND [Place_1] IS NULL) OR ([Place_1] = @Original_Place_1)) AND ((@IsNull_Bestankaramount = 1 AND [Bestankaramount] IS NULL) OR ([Bestankaramount] = @Original_Bestankaramount)) AND ((@IsNull_Settype = 1 AND [Settype] IS NULL) OR ([Settype] = @Original_Settype)) AND ((@IsNull_Barcode = 1 AND [Barcode] IS NULL) OR ([Barcode] = @Original_Barcode)) AND ((@IsNull_Servicecost = 1 AND [Servicecost] IS NULL) OR ([Servicecost] = @Original_Servicecost)) AND ((@IsNull_RCcost = 1 AND [RCcost] IS NULL) OR ([RCcost] = @Original_RCcost)) AND ((@IsNull_Nashod = 1 AND [Nashod] IS NULL) OR ([Nashod] = @Original_Nashod)) AND ((@IsNull_Mandeh = 1 AND [Mandeh] IS NULL) OR ([Mandeh] = @Original_Mandeh)) AND ((@IsNull_Takhfif = 1 AND [Takhfif] IS NULL) OR ([Takhfif] = @Original_Takhfif)) AND ((@IsNull_Maxsoodcom = 1 AND [Maxsoodcom] IS NULL) OR ([Maxsoodcom] = @Original_Maxsoodcom)) AND ((@IsNull_Orderback = 1 AND [Orderback] IS NULL) OR ([Orderback] = @Original_Orderback)) AND ((@IsNull_codebestankar = 1 AND [codebestankar] IS NULL) OR ([codebestankar] = @Original_codebestankar)) AND ((@IsNull_txt_123 = 1 AND [txt_123] IS NULL) OR ([txt_123] = @Original_txt_123)) AND ((@IsNull_num_11 = 1 AND [num_11] IS NULL) OR ([num_11] = @Original_num_11)) AND ((@IsNull_num_12 = 1 AND [num_12] IS NULL) OR ([num_12] = @Original_num_12)) AND ((@IsNull_chk_11 = 1 AND [chk_11] IS NULL) OR ([chk_11] = @Original_chk_11)));\r\nSELECT ID, Ctm_ID, Reg_Time, Reg_Date, Mob_Type, Brd_Serial, Accessories, Problems, Services, Repaired, Repaired_Date, Delivered, Delivered_Date, Repairman_ID, Description, Ctm_FullName, Repair_Cost, Com_Cost, TotalCost, ComTSPrice, Component, Place_1, Bestankaramount, Settype, Barcode, Servicecost, RCcost, Nashod, Mandeh, Takhfif, Maxsoodcom, Orderback, Richtext1, codebestankar, txt_123, txt_124, num_11, num_12, chk_11, txt_ramz, guarantycom FROM Orders WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Reg_Time", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Reg_Time", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Reg_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Reg_Date", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Mob_Type", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Mob_Type", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Brd_Serial", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Brd_Serial", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Accessories", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Accessories", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Problems", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Problems", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Services", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Services", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Repaired", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Repaired", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Repaired_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Repaired_Date", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Delivered", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Delivered", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Delivered_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Delivered_Date", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Repairman_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Repairman_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Description", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Ctm_FullName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_FullName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Repair_Cost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Repair_Cost", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_Cost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_Cost", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@TotalCost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "TotalCost", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ComTSPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "ComTSPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Component", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Component", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Place_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Place_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Bestankaramount", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Bestankaramount", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Settype", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Settype", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Barcode", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Barcode", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Servicecost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Servicecost", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@RCcost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "RCcost", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Nashod", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Nashod", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Mandeh", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Mandeh", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Takhfif", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Takhfif", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Maxsoodcom", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Maxsoodcom", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Orderback", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Orderback", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Richtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@codebestankar", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "codebestankar", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@txt_123", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_123", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@txt_124", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_124", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@num_11", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "num_11", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@num_12", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_12", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@chk_11", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "chk_11", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@txt_ramz", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_ramz", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@guarantycom", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "guarantycom", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Reg_Time", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Reg_Time", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Reg_Time", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Reg_Time", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Reg_Date", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Reg_Date", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Reg_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Reg_Date", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Mob_Type", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Mob_Type", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Mob_Type", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Mob_Type", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Brd_Serial", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Brd_Serial", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Brd_Serial", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Brd_Serial", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Repaired", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Repaired", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Repaired", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Repaired", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Repaired_Date", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Repaired_Date", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Repaired_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Repaired_Date", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Delivered", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Delivered", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Delivered", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Delivered", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Delivered_Date", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Delivered_Date", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Delivered_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Delivered_Date", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Repairman_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Repairman_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Repairman_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Repairman_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_FullName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_FullName", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Ctm_FullName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_FullName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Repair_Cost", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Repair_Cost", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Repair_Cost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Repair_Cost", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_Cost", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Cost", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_Cost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_Cost", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_TotalCost", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TotalCost", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_TotalCost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "TotalCost", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_ComTSPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ComTSPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ComTSPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "ComTSPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Place_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Place_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Place_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Place_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Bestankaramount", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Bestankaramount", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Bestankaramount", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Bestankaramount", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Settype", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Settype", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Settype", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Settype", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Barcode", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Barcode", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Barcode", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Barcode", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Servicecost", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Servicecost", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Servicecost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Servicecost", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_RCcost", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "RCcost", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_RCcost", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "RCcost", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Nashod", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Nashod", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Nashod", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Nashod", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Mandeh", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Mandeh", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Mandeh", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Mandeh", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Takhfif", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Takhfif", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Takhfif", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Takhfif", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Maxsoodcom", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Maxsoodcom", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Maxsoodcom", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Maxsoodcom", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Orderback", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Orderback", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Orderback", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Orderback", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_codebestankar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "codebestankar", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_codebestankar", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "codebestankar", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_txt_123", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "txt_123", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_txt_123", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_123", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_num_11", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_11", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_num_11", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "num_11", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_num_12", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_12", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_num_12", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_12", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_chk_11", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "chk_11", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_chk_11", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "chk_11", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Current, false, null, "", "", ""));
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private void method_1()
        {
            this.sqlConnection_0 = new SqlConnection();
            this.sqlConnection_0.ConnectionString = Class2.string_1;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        private void method_2()
        {
            this.sqlCommand_0 = new SqlCommand[3];
            this.sqlCommand_0[0] = new SqlCommand();
            this.sqlCommand_0[0].Connection = this.SqlConnection_0;
            this.sqlCommand_0[0].CommandText = "SELECT ID, Ctm_ID, Reg_Time, Reg_Date, Mob_Type, Brd_Serial, Accessories, Problems, Services, Repaired, Repaired_Date, Delivered, Delivered_Date, Repairman_ID, Description, Ctm_FullName, Repair_Cost, Com_Cost, TotalCost, ComTSPrice, Component, Place_1, Bestankaramount, Settype, Barcode, Servicecost, RCcost, Nashod, Mandeh, Takhfif, Maxsoodcom, Orderback, Richtext1, codebestankar, txt_123, txt_124, num_11, num_12, chk_11, txt_ramz, guarantycom FROM dbo.Orders";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
            this.sqlCommand_0[1] = new SqlCommand();
            this.sqlCommand_0[1].Connection = this.SqlConnection_0;
            this.sqlCommand_0[1].CommandText = "SELECT Accessories, Barcode, Bestankaramount, Brd_Serial, ComTSPrice, Com_Cost, Component, Ctm_FullName, Ctm_ID, Delivered, Delivered_Date, Description, ID, Mandeh, Maxsoodcom, Mob_Type, Nashod, Orderback, Place_1, Problems, RCcost, Reg_Date, Reg_Time, Repair_Cost, Repaired, Repaired_Date, Repairman_ID, Richtext1, Servicecost, Services, Settype, Takhfif, TotalCost, chk_11, codebestankar, guarantycom, num_11, num_12, txt_123, txt_124, txt_ramz FROM Orders WHERE (Repaired = 0)";
            this.sqlCommand_0[1].CommandType = CommandType.Text;
            this.sqlCommand_0[2] = new SqlCommand();
            this.sqlCommand_0[2].Connection = this.SqlConnection_0;
            this.sqlCommand_0[2].CommandText = "SELECT Accessories, Barcode, Bestankaramount, Brd_Serial, ComTSPrice, Com_Cost, Component, Ctm_FullName, Ctm_ID, Delivered, Delivered_Date, Description, ID, Mandeh, Maxsoodcom, Mob_Type, Nashod, Orderback, Place_1, Problems, RCcost, Reg_Date, Reg_Time, Repair_Cost, Repaired, Repaired_Date, Repairman_ID, Richtext1, Servicecost, Services, Settype, Takhfif, TotalCost, chk_11, codebestankar, guarantycom, num_11, num_12, txt_123, txt_124, txt_ramz FROM Orders WHERE (Repaired = 1) AND (Delivered = 0)";
            this.sqlCommand_0[2].CommandType = CommandType.Text;
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DatabaseDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "Orders");
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DatabaseDataSet.OrdersDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [DataObjectMethod(DataObjectMethodType.Update, true), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(int? Ctm_ID, string Reg_Time, string Reg_Date, string Mob_Type, string Brd_Serial, string Accessories, string Problems, string Services, bool? Repaired, string Repaired_Date, bool? Delivered, string Delivered_Date, int? Repairman_ID, string Description, string Ctm_FullName, double? Repair_Cost, double? Com_Cost, double? TotalCost, double? nullable_0, string Component, string Place_1, double? Bestankaramount, string Settype, string Barcode, double? Servicecost, double? RCcost, bool? Nashod, double? Mandeh, double? Takhfif, string Maxsoodcom, bool? Orderback, string Richtext1, string codebestankar, string txt_123, string txt_124, double? num_11, int? num_12, bool? chk_11, string txt_ramz, string guarantycom, int Original_ID, int? Original_Ctm_ID, string Original_Reg_Time, string Original_Reg_Date, string Original_Mob_Type, string Original_Brd_Serial, bool? Original_Repaired, string Original_Repaired_Date, bool? Original_Delivered, string Original_Delivered_Date, int? Original_Repairman_ID, string Original_Ctm_FullName, double? Original_Repair_Cost, double? Original_Com_Cost, double? Original_TotalCost, double? Original_ComTSPrice, string Original_Place_1, double? Original_Bestankaramount, string Original_Settype, string Original_Barcode, double? Original_Servicecost, double? Original_RCcost, bool? Original_Nashod, double? Original_Mandeh, double? Original_Takhfif, string Original_Maxsoodcom, bool? Original_Orderback, string Original_codebestankar, string Original_txt_123, double? Original_num_11, int? Original_num_12, bool? Original_chk_11)
        {
            return this.Update(Ctm_ID, Reg_Time, Reg_Date, Mob_Type, Brd_Serial, Accessories, Problems, Services, Repaired, Repaired_Date, Delivered, Delivered_Date, Repairman_ID, Description, Ctm_FullName, Repair_Cost, Com_Cost, TotalCost, nullable_0, Component, Place_1, Bestankaramount, Settype, Barcode, Servicecost, RCcost, Nashod, Mandeh, Takhfif, Maxsoodcom, Orderback, Richtext1, codebestankar, txt_123, txt_124, num_11, num_12, chk_11, txt_ramz, guarantycom, Original_ID, Original_Ctm_ID, Original_Reg_Time, Original_Reg_Date, Original_Mob_Type, Original_Brd_Serial, Original_Repaired, Original_Repaired_Date, Original_Delivered, Original_Delivered_Date, Original_Repairman_ID, Original_Ctm_FullName, Original_Repair_Cost, Original_Com_Cost, Original_TotalCost, Original_ComTSPrice, Original_Place_1, Original_Bestankaramount, Original_Settype, Original_Barcode, Original_Servicecost, Original_RCcost, Original_Nashod, Original_Mandeh, Original_Takhfif, Original_Maxsoodcom, Original_Orderback, Original_codebestankar, Original_txt_123, Original_num_11, Original_num_12, Original_chk_11, Original_ID);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Update, true)]
        public virtual int Update(int? Ctm_ID, string Reg_Time, string Reg_Date, string Mob_Type, string Brd_Serial, string Accessories, string Problems, string Services, bool? Repaired, string Repaired_Date, bool? Delivered, string Delivered_Date, int? Repairman_ID, string Description, string Ctm_FullName, double? Repair_Cost, double? Com_Cost, double? TotalCost, double? nullable_0, string Component, string Place_1, double? Bestankaramount, string Settype, string Barcode, double? Servicecost, double? RCcost, bool? Nashod, double? Mandeh, double? Takhfif, string Maxsoodcom, bool? Orderback, string Richtext1, string codebestankar, string txt_123, string txt_124, double? num_11, int? num_12, bool? chk_11, string txt_ramz, string guarantycom, int Original_ID, int? Original_Ctm_ID, string Original_Reg_Time, string Original_Reg_Date, string Original_Mob_Type, string Original_Brd_Serial, bool? Original_Repaired, string Original_Repaired_Date, bool? Original_Delivered, string Original_Delivered_Date, int? Original_Repairman_ID, string Original_Ctm_FullName, double? Original_Repair_Cost, double? Original_Com_Cost, double? Original_TotalCost, double? Original_ComTSPrice, string Original_Place_1, double? Original_Bestankaramount, string Original_Settype, string Original_Barcode, double? Original_Servicecost, double? Original_RCcost, bool? Original_Nashod, double? Original_Mandeh, double? Original_Takhfif, string Original_Maxsoodcom, bool? Original_Orderback, string Original_codebestankar, string Original_txt_123, double? Original_num_11, int? Original_num_12, bool? Original_chk_11, int ID)
        {
            int num2;
            if (Ctm_ID.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = Ctm_ID.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
            }
            if (Reg_Time == null)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = Reg_Time;
            }
            if (Reg_Date == null)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = Reg_Date;
            }
            if (Mob_Type == null)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = Mob_Type;
            }
            if (Brd_Serial == null)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = Brd_Serial;
            }
            if (Accessories == null)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = Accessories;
            }
            if (Problems == null)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = Problems;
            }
            if (Services == null)
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = Services;
            }
            if (Repaired.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = Repaired.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Repaired_Date == null)
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = Repaired_Date;
            }
            if (Delivered.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = Delivered.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Delivered_Date == null)
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = Delivered_Date;
            }
            if (Repairman_ID.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = Repairman_ID.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = DBNull.Value;
            }
            if (Description == null)
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = Description;
            }
            if (Ctm_FullName == null)
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = Ctm_FullName;
            }
            if (Repair_Cost.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = Repair_Cost.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = DBNull.Value;
            }
            if (Com_Cost.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = Com_Cost.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (TotalCost.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = TotalCost.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = DBNull.Value;
            }
            if (nullable_0.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = nullable_0.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = DBNull.Value;
            }
            if (Component == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = Component;
            }
            if (Place_1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = Place_1;
            }
            if (Bestankaramount.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = Bestankaramount.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = DBNull.Value;
            }
            if (Settype == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = Settype;
            }
            if (Barcode == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = Barcode;
            }
            if (Servicecost.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = Servicecost.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = DBNull.Value;
            }
            if (RCcost.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = RCcost.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = DBNull.Value;
            }
            if (Nashod.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = Nashod.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            if (Mandeh.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = Mandeh.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = DBNull.Value;
            }
            if (Takhfif.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = Takhfif.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            if (Maxsoodcom == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = Maxsoodcom;
            }
            if (Orderback.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[30].Value = Orderback.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[30].Value = DBNull.Value;
            }
            if (Richtext1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = Richtext1;
            }
            if (codebestankar == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x20].Value = codebestankar;
            }
            if (txt_123 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = txt_123;
            }
            if (txt_124 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x22].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x22].Value = txt_124;
            }
            if (num_11.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = num_11.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = DBNull.Value;
            }
            if (num_12.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x24].Value = num_12.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x24].Value = DBNull.Value;
            }
            if (chk_11.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = chk_11.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = DBNull.Value;
            }
            if (txt_ramz == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x26].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x26].Value = txt_ramz;
            }
            if (guarantycom == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x27].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x27].Value = guarantycom;
            }
            this.Adapter.UpdateCommand.Parameters[40].Value = Original_ID;
            if (Original_Ctm_ID.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x29].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2a].Value = Original_Ctm_ID.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x29].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2a].Value = DBNull.Value;
            }
            if (Original_Reg_Time == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2c].Value = Original_Reg_Time;
            }
            if (Original_Reg_Date == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2e].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2e].Value = Original_Reg_Date;
            }
            if (Original_Mob_Type == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x30].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x30].Value = Original_Mob_Type;
            }
            if (Original_Brd_Serial == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x31].Value = 1;
                this.Adapter.UpdateCommand.Parameters[50].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x31].Value = 0;
                this.Adapter.UpdateCommand.Parameters[50].Value = Original_Brd_Serial;
            }
            if (Original_Repaired.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x33].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x34].Value = Original_Repaired.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x33].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x34].Value = DBNull.Value;
            }
            if (Original_Repaired_Date == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x35].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x36].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x35].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x36].Value = Original_Repaired_Date;
            }
            if (Original_Delivered.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x37].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x38].Value = Original_Delivered.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x37].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x38].Value = DBNull.Value;
            }
            if (Original_Delivered_Date == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x39].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x3a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x39].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x3a].Value = Original_Delivered_Date;
            }
            if (Original_Repairman_ID.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x3b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[60].Value = Original_Repairman_ID.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x3b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[60].Value = DBNull.Value;
            }
            if (Original_Ctm_FullName == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x3d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x3e].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x3d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x3e].Value = Original_Ctm_FullName;
            }
            if (Original_Repair_Cost.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x3f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x40].Value = Original_Repair_Cost.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x3f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x40].Value = DBNull.Value;
            }
            if (Original_Com_Cost.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x41].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x42].Value = Original_Com_Cost.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x41].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x42].Value = DBNull.Value;
            }
            if (Original_TotalCost.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x43].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x44].Value = Original_TotalCost.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x43].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x44].Value = DBNull.Value;
            }
            if (Original_ComTSPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x45].Value = 0;
                this.Adapter.UpdateCommand.Parameters[70].Value = Original_ComTSPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x45].Value = 1;
                this.Adapter.UpdateCommand.Parameters[70].Value = DBNull.Value;
            }
            if (Original_Place_1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x47].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x48].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x47].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x48].Value = Original_Place_1;
            }
            if (Original_Bestankaramount.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x49].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x4a].Value = Original_Bestankaramount.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x49].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x4a].Value = DBNull.Value;
            }
            if (Original_Settype == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x4b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x4c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x4b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x4c].Value = Original_Settype;
            }
            if (Original_Barcode == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x4d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x4e].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x4d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x4e].Value = Original_Barcode;
            }
            if (Original_Servicecost.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x4f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[80].Value = Original_Servicecost.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x4f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[80].Value = DBNull.Value;
            }
            if (Original_RCcost.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x51].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x52].Value = Original_RCcost.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x51].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x52].Value = DBNull.Value;
            }
            if (Original_Nashod.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x53].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x54].Value = Original_Nashod.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x53].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x54].Value = DBNull.Value;
            }
            if (Original_Mandeh.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x55].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x56].Value = Original_Mandeh.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x55].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x56].Value = DBNull.Value;
            }
            if (Original_Takhfif.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x57].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x58].Value = Original_Takhfif.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x57].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x58].Value = DBNull.Value;
            }
            if (Original_Maxsoodcom == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x59].Value = 1;
                this.Adapter.UpdateCommand.Parameters[90].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x59].Value = 0;
                this.Adapter.UpdateCommand.Parameters[90].Value = Original_Maxsoodcom;
            }
            if (Original_Orderback.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x5b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x5c].Value = Original_Orderback.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x5b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x5c].Value = DBNull.Value;
            }
            if (Original_codebestankar == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x5d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x5e].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x5d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x5e].Value = Original_codebestankar;
            }
            if (Original_txt_123 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x5f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x60].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x5f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x60].Value = Original_txt_123;
            }
            if (Original_num_11.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x61].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x62].Value = Original_num_11.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x61].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x62].Value = DBNull.Value;
            }
            if (Original_num_12.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x63].Value = 0;
                this.Adapter.UpdateCommand.Parameters[100].Value = Original_num_12.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x63].Value = 1;
                this.Adapter.UpdateCommand.Parameters[100].Value = DBNull.Value;
            }
            if (Original_chk_11.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x65].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x66].Value = Original_chk_11.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x65].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x66].Value = DBNull.Value;
            }
            this.Adapter.UpdateCommand.Parameters[0x67].Value = ID;
            ConnectionState state = this.Adapter.UpdateCommand.Connection.State;
            if ((this.Adapter.UpdateCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
            {
                this.Adapter.UpdateCommand.Connection.Open();
            }
            try
            {
                num2 = this.Adapter.UpdateCommand.ExecuteNonQuery();
            }
            finally
            {
                if (state == ConnectionState.Closed)
                {
                    this.Adapter.UpdateCommand.Connection.Close();
                }
            }
            return num2;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        protected internal SqlDataAdapter Adapter
        {
            get
            {
                if (this.sqlDataAdapter_0 == null)
                {
                    this.method_0();
                }
                return this.sqlDataAdapter_0;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public bool ClearBeforeFill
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

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        protected SqlCommand[] CommandCollection
        {
            get
            {
                if (this.sqlCommand_0 == null)
                {
                    this.method_2();
                }
                return this.sqlCommand_0;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        internal SqlConnection SqlConnection_0
        {
            get
            {
                if (this.sqlConnection_0 == null)
                {
                    this.method_1();
                }
                return this.sqlConnection_0;
            }
            set
            {
                this.sqlConnection_0 = value;
                if (this.Adapter.InsertCommand != null)
                {
                    this.Adapter.InsertCommand.Connection = value;
                }
                if (this.Adapter.DeleteCommand != null)
                {
                    this.Adapter.DeleteCommand.Connection = value;
                }
                if (this.Adapter.UpdateCommand != null)
                {
                    this.Adapter.UpdateCommand.Connection = value;
                }
                for (int i = 0; i < this.CommandCollection.Length; i++)
                {
                    if (this.CommandCollection[i] != null)
                    {
                        this.CommandCollection[i].Connection = value;
                    }
                }
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        internal SqlTransaction SqlTransaction_0
        {
            get
            {
                return this.sqlTransaction_0;
            }
            set
            {
                this.sqlTransaction_0 = value;
                for (int i = 0; i < this.CommandCollection.Length; i++)
                {
                    this.CommandCollection[i].Transaction = this.sqlTransaction_0;
                }
                if ((this.Adapter != null) && (this.Adapter.DeleteCommand != null))
                {
                    this.Adapter.DeleteCommand.Transaction = this.sqlTransaction_0;
                }
                if ((this.Adapter != null) && (this.Adapter.InsertCommand != null))
                {
                    this.Adapter.InsertCommand.Transaction = this.sqlTransaction_0;
                }
                if ((this.Adapter != null) && (this.Adapter.UpdateCommand != null))
                {
                    this.Adapter.UpdateCommand.Transaction = this.sqlTransaction_0;
                }
            }
        }
    }
}

