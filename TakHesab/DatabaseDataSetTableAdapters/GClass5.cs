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

    [DataObject(true), ToolboxItem(true), HelpKeyword("vs.data.TableAdapter"), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), DesignerCategory("code")]
    public class GClass5 : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public GClass5()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Delete, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Delete(int Original_ID, int? Original_Ctm_ID, string Original_Bank, string Original_Account_Number, string Original_Recipient, string Original_Payer, string Original_Type, string Original_Date_1, string Original_Receipt_Date, string Original_Check_Number, bool? Original_Receipt, double? Original_Amount, string Original_Ctm_FullName, string Original_Date_2, string Original_Time_1, int? Original_ID_Essential, string Original_OrderId, int? Original_Number1, bool? Original_Tick1, string Original_Text1)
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
            if (Original_Bank == null)
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 1;
                this.Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 0;
                this.Adapter.DeleteCommand.Parameters[4].Value = Original_Bank;
            }
            if (Original_Account_Number == null)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_Account_Number;
            }
            if (Original_Recipient == null)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_Recipient;
            }
            if (Original_Payer == null)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_Payer;
            }
            if (Original_Type == null)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_Type;
            }
            if (Original_Date_1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[14].Value = Original_Date_1;
            }
            if (Original_Receipt_Date == null)
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = Original_Receipt_Date;
            }
            if (Original_Check_Number == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = Original_Check_Number;
            }
            if (Original_Receipt.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[20].Value = Original_Receipt.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Original_Amount.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = Original_Amount.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = DBNull.Value;
            }
            if (Original_Ctm_FullName == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = Original_Ctm_FullName;
            }
            if (Original_Date_2 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = Original_Date_2;
            }
            if (Original_Time_1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x1b].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1b].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x1c].Value = Original_Time_1;
            }
            if (Original_ID_Essential.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x1d].Value = 0;
                this.Adapter.DeleteCommand.Parameters[30].Value = Original_ID_Essential.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1d].Value = 1;
                this.Adapter.DeleteCommand.Parameters[30].Value = DBNull.Value;
            }
            if (Original_OrderId == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x1f].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1f].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x20].Value = Original_OrderId;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x21].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x22].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x21].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x22].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x23].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x24].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x23].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x24].Value = DBNull.Value;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x25].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x26].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x25].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x26].Value = Original_Text1;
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

        [DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Fill, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Fill(DatabaseDataSet.Check1DataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Fill, false)]
        public virtual int FillBydc(DatabaseDataSet.Check1DataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[1];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Fill, false)]
        public virtual int FillBydvc(DatabaseDataSet.Check1DataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[2];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Fill, false), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int FillBydvnc(DatabaseDataSet.Check1DataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[3];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Fill, false), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int FillBypc(DatabaseDataSet.Check1DataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[4];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Fill, false), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int FillBypnvc(DatabaseDataSet.Check1DataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[5];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Fill, false), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int FillBypvc(DatabaseDataSet.Check1DataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[6];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Fill, false), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int FillByvnc(DatabaseDataSet.Check1DataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[7];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Fill, false), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int FillByvt(DatabaseDataSet.Check1DataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[8];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Select, true), DebuggerNonUserCode]
        public virtual DatabaseDataSet.Check1DataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            DatabaseDataSet.Check1DataTable dataTable = new DatabaseDataSet.Check1DataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Select, false), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual DatabaseDataSet.Check1DataTable GetDataBy()
        {
            this.Adapter.SelectCommand = this.CommandCollection[1];
            DatabaseDataSet.Check1DataTable dataTable = new DatabaseDataSet.Check1DataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Select, false)]
        public virtual DatabaseDataSet.Check1DataTable GetDataBy1()
        {
            this.Adapter.SelectCommand = this.CommandCollection[2];
            DatabaseDataSet.Check1DataTable dataTable = new DatabaseDataSet.Check1DataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Select, false), DebuggerNonUserCode]
        public virtual DatabaseDataSet.Check1DataTable GetDataBy2()
        {
            this.Adapter.SelectCommand = this.CommandCollection[3];
            DatabaseDataSet.Check1DataTable dataTable = new DatabaseDataSet.Check1DataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DataObjectMethod(DataObjectMethodType.Select, false), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual DatabaseDataSet.Check1DataTable GetDataBy3()
        {
            this.Adapter.SelectCommand = this.CommandCollection[4];
            DatabaseDataSet.Check1DataTable dataTable = new DatabaseDataSet.Check1DataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Select, false), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual DatabaseDataSet.Check1DataTable GetDataBy4()
        {
            this.Adapter.SelectCommand = this.CommandCollection[5];
            DatabaseDataSet.Check1DataTable dataTable = new DatabaseDataSet.Check1DataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Select, false)]
        public virtual DatabaseDataSet.Check1DataTable GetDataBy5()
        {
            this.Adapter.SelectCommand = this.CommandCollection[6];
            DatabaseDataSet.Check1DataTable dataTable = new DatabaseDataSet.Check1DataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Select, false), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual DatabaseDataSet.Check1DataTable GetDataBy6()
        {
            this.Adapter.SelectCommand = this.CommandCollection[7];
            DatabaseDataSet.Check1DataTable dataTable = new DatabaseDataSet.Check1DataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Select, false), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual DatabaseDataSet.Check1DataTable GetDataBy7()
        {
            this.Adapter.SelectCommand = this.CommandCollection[8];
            DatabaseDataSet.Check1DataTable dataTable = new DatabaseDataSet.Check1DataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DataObjectMethod(DataObjectMethodType.Insert, true), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Insert(int? Ctm_ID, string Bank, string Account_Number, string Recipient, string Payer, string Type, string Date_1, string Receipt_Date, string Check_Number, bool? Receipt, double? Amount, string Ctm_FullName, string Date_2, string ForB, string Time_1, int? ID_Essential, string OrderId, int? Number1, bool? Tick1, string Text1)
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
            if (Bank == null)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = Bank;
            }
            if (Account_Number == null)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = Account_Number;
            }
            if (Recipient == null)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = Recipient;
            }
            if (Payer == null)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = Payer;
            }
            if (Type == null)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = Type;
            }
            if (Date_1 == null)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = Date_1;
            }
            if (Receipt_Date == null)
            {
                this.Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[7].Value = Receipt_Date;
            }
            if (Check_Number == null)
            {
                this.Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[8].Value = Check_Number;
            }
            if (Receipt.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[9].Value = Receipt.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
            }
            if (Amount.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[10].Value = Amount.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Ctm_FullName == null)
            {
                this.Adapter.InsertCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[11].Value = Ctm_FullName;
            }
            if (Date_2 == null)
            {
                this.Adapter.InsertCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[12].Value = Date_2;
            }
            if (ForB == null)
            {
                this.Adapter.InsertCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[13].Value = ForB;
            }
            if (Time_1 == null)
            {
                this.Adapter.InsertCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[14].Value = Time_1;
            }
            if (ID_Essential.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[15].Value = ID_Essential.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[15].Value = DBNull.Value;
            }
            if (OrderId == null)
            {
                this.Adapter.InsertCommand.Parameters[0x10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x10].Value = OrderId;
            }
            if (Number1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x11].Value = Number1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x11].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x12].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x12].Value = DBNull.Value;
            }
            if (Text1 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x13].Value = Text1;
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
                DataSetTable = "Check1",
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
                        "Bank",
                        "Bank"
                    },
                    { 
                        "Account_Number",
                        "Account_Number"
                    },
                    { 
                        "Recipient",
                        "Recipient"
                    },
                    { 
                        "Payer",
                        "Payer"
                    },
                    { 
                        "Type",
                        "Type"
                    },
                    { 
                        "Date_1",
                        "Date_1"
                    },
                    { 
                        "Receipt_Date",
                        "Receipt_Date"
                    },
                    { 
                        "Check_Number",
                        "Check_Number"
                    },
                    { 
                        "Receipt",
                        "Receipt"
                    },
                    { 
                        "Amount",
                        "Amount"
                    },
                    { 
                        "Ctm_FullName",
                        "Ctm_FullName"
                    },
                    { 
                        "Date_2",
                        "Date_2"
                    },
                    { 
                        "ForB",
                        "ForB"
                    },
                    { 
                        "Time_1",
                        "Time_1"
                    },
                    { 
                        "ID_Essential",
                        "ID_Essential"
                    },
                    { 
                        "OrderId",
                        "OrderId"
                    },
                    { 
                        "Number1",
                        "Number1"
                    },
                    { 
                        "Tick1",
                        "Tick1"
                    },
                    { 
                        "Text1",
                        "Text1"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[Check1] WHERE (([ID] = @Original_ID) AND ((@IsNull_Ctm_ID = 1 AND [Ctm_ID] IS NULL) OR ([Ctm_ID] = @Original_Ctm_ID)) AND ((@IsNull_Bank = 1 AND [Bank] IS NULL) OR ([Bank] = @Original_Bank)) AND ((@IsNull_Account_Number = 1 AND [Account_Number] IS NULL) OR ([Account_Number] = @Original_Account_Number)) AND ((@IsNull_Recipient = 1 AND [Recipient] IS NULL) OR ([Recipient] = @Original_Recipient)) AND ((@IsNull_Payer = 1 AND [Payer] IS NULL) OR ([Payer] = @Original_Payer)) AND ((@IsNull_Type = 1 AND [Type] IS NULL) OR ([Type] = @Original_Type)) AND ((@IsNull_Date_1 = 1 AND [Date_1] IS NULL) OR ([Date_1] = @Original_Date_1)) AND ((@IsNull_Receipt_Date = 1 AND [Receipt_Date] IS NULL) OR ([Receipt_Date] = @Original_Receipt_Date)) AND ((@IsNull_Check_Number = 1 AND [Check_Number] IS NULL) OR ([Check_Number] = @Original_Check_Number)) AND ((@IsNull_Receipt = 1 AND [Receipt] IS NULL) OR ([Receipt] = @Original_Receipt)) AND ((@IsNull_Amount = 1 AND [Amount] IS NULL) OR ([Amount] = @Original_Amount)) AND ((@IsNull_Ctm_FullName = 1 AND [Ctm_FullName] IS NULL) OR ([Ctm_FullName] = @Original_Ctm_FullName)) AND ((@IsNull_Date_2 = 1 AND [Date_2] IS NULL) OR ([Date_2] = @Original_Date_2)) AND ((@IsNull_Time_1 = 1 AND [Time_1] IS NULL) OR ([Time_1] = @Original_Time_1)) AND ((@IsNull_ID_Essential = 1 AND [ID_Essential] IS NULL) OR ([ID_Essential] = @Original_ID_Essential)) AND ((@IsNull_OrderId = 1 AND [OrderId] IS NULL) OR ([OrderId] = @Original_OrderId)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Bank", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Bank", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Bank", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Bank", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Account_Number", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Account_Number", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Account_Number", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Account_Number", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Recipient", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Recipient", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Recipient", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Recipient", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Payer", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Payer", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Payer", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Payer", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Type", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Type", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Type", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Type", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Date_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Date_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Date_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Receipt_Date", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Receipt_Date", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Receipt_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Receipt_Date", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Check_Number", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Check_Number", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Check_Number", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Check_Number", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Receipt", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Receipt", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Receipt", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Receipt", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Amount", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Amount", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Amount", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Amount", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_FullName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_FullName", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Ctm_FullName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_FullName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Date_2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Date_2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Date_2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Time_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Time_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Time_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Time_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_ID_Essential", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID_Essential", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID_Essential", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID_Essential", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_OrderId", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "OrderId", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_OrderId", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "OrderId", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[Check1] ([Ctm_ID], [Bank], [Account_Number], [Recipient], [Payer], [Type], [Date_1], [Receipt_Date], [Check_Number], [Receipt], [Amount], [Ctm_FullName], [Date_2], [ForB], [Time_1], [ID_Essential], [OrderId], [Number1], [Tick1], [Text1]) VALUES (@Ctm_ID, @Bank, @Account_Number, @Recipient, @Payer, @Type, @Date_1, @Receipt_Date, @Check_Number, @Receipt, @Amount, @Ctm_FullName, @Date_2, @ForB, @Time_1, @ID_Essential, @OrderId, @Number1, @Tick1, @Text1);\r\nSELECT ID, Ctm_ID, Bank, Account_Number, Recipient, Payer, Type, Date_1, Receipt_Date, Check_Number, Receipt, Amount, Ctm_FullName, Date_2, ForB, Time_1, ID_Essential, OrderId, Number1, Tick1, Text1 FROM dbo.Check1 WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Bank", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Bank", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Account_Number", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Account_Number", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Recipient", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Recipient", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Payer", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Payer", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Type", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Type", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Date_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Receipt_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Receipt_Date", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Check_Number", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Check_Number", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Receipt", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Receipt", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Amount", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Amount", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Ctm_FullName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_FullName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Date_2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@ForB", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ForB", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Time_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Time_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@ID_Essential", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID_Essential", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@OrderId", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "OrderId", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[Check1] SET [Ctm_ID] = @Ctm_ID, [Bank] = @Bank, [Account_Number] = @Account_Number, [Recipient] = @Recipient, [Payer] = @Payer, [Type] = @Type, [Date_1] = @Date_1, [Receipt_Date] = @Receipt_Date, [Check_Number] = @Check_Number, [Receipt] = @Receipt, [Amount] = @Amount, [Ctm_FullName] = @Ctm_FullName, [Date_2] = @Date_2, [ForB] = @ForB, [Time_1] = @Time_1, [ID_Essential] = @ID_Essential, [OrderId] = @OrderId, [Number1] = @Number1, [Tick1] = @Tick1, [Text1] = @Text1 WHERE (([ID] = @Original_ID) AND ((@IsNull_Ctm_ID = 1 AND [Ctm_ID] IS NULL) OR ([Ctm_ID] = @Original_Ctm_ID)) AND ((@IsNull_Bank = 1 AND [Bank] IS NULL) OR ([Bank] = @Original_Bank)) AND ((@IsNull_Account_Number = 1 AND [Account_Number] IS NULL) OR ([Account_Number] = @Original_Account_Number)) AND ((@IsNull_Recipient = 1 AND [Recipient] IS NULL) OR ([Recipient] = @Original_Recipient)) AND ((@IsNull_Payer = 1 AND [Payer] IS NULL) OR ([Payer] = @Original_Payer)) AND ((@IsNull_Type = 1 AND [Type] IS NULL) OR ([Type] = @Original_Type)) AND ((@IsNull_Date_1 = 1 AND [Date_1] IS NULL) OR ([Date_1] = @Original_Date_1)) AND ((@IsNull_Receipt_Date = 1 AND [Receipt_Date] IS NULL) OR ([Receipt_Date] = @Original_Receipt_Date)) AND ((@IsNull_Check_Number = 1 AND [Check_Number] IS NULL) OR ([Check_Number] = @Original_Check_Number)) AND ((@IsNull_Receipt = 1 AND [Receipt] IS NULL) OR ([Receipt] = @Original_Receipt)) AND ((@IsNull_Amount = 1 AND [Amount] IS NULL) OR ([Amount] = @Original_Amount)) AND ((@IsNull_Ctm_FullName = 1 AND [Ctm_FullName] IS NULL) OR ([Ctm_FullName] = @Original_Ctm_FullName)) AND ((@IsNull_Date_2 = 1 AND [Date_2] IS NULL) OR ([Date_2] = @Original_Date_2)) AND ((@IsNull_Time_1 = 1 AND [Time_1] IS NULL) OR ([Time_1] = @Original_Time_1)) AND ((@IsNull_ID_Essential = 1 AND [ID_Essential] IS NULL) OR ([ID_Essential] = @Original_ID_Essential)) AND ((@IsNull_OrderId = 1 AND [OrderId] IS NULL) OR ([OrderId] = @Original_OrderId)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)));\r\nSELECT ID, Ctm_ID, Bank, Account_Number, Recipient, Payer, Type, Date_1, Receipt_Date, Check_Number, Receipt, Amount, Ctm_FullName, Date_2, ForB, Time_1, ID_Essential, OrderId, Number1, Tick1, Text1 FROM dbo.Check1 WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Bank", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Bank", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Account_Number", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Account_Number", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Recipient", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Recipient", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Payer", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Payer", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Type", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Type", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Date_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Receipt_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Receipt_Date", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Check_Number", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Check_Number", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Receipt", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Receipt", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Amount", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Amount", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Ctm_FullName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_FullName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Date_2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ForB", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ForB", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Time_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Time_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ID_Essential", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID_Essential", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@OrderId", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "OrderId", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Bank", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Bank", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Bank", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Bank", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Account_Number", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Account_Number", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Account_Number", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Account_Number", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Recipient", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Recipient", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Recipient", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Recipient", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Payer", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Payer", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Payer", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Payer", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Type", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Type", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Type", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Type", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Date_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Date_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Date_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Receipt_Date", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Receipt_Date", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Receipt_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Receipt_Date", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Check_Number", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Check_Number", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Check_Number", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Check_Number", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Receipt", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Receipt", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Receipt", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Receipt", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Amount", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Amount", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Amount", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Amount", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_FullName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_FullName", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Ctm_FullName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_FullName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Date_2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Date_2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Date_2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Time_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Time_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Time_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Time_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_ID_Essential", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID_Essential", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID_Essential", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID_Essential", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_OrderId", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "OrderId", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_OrderId", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "OrderId", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Current, false, null, "", "", ""));
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private void method_1()
        {
            this.sqlConnection_0 = new SqlConnection();
            this.sqlConnection_0.ConnectionString = Class2.string_1;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private void method_2()
        {
            this.sqlCommand_0 = new SqlCommand[9];
            this.sqlCommand_0[0] = new SqlCommand();
            this.sqlCommand_0[0].Connection = this.SqlConnection_0;
            this.sqlCommand_0[0].CommandText = "SELECT ID, Ctm_ID, Bank, Account_Number, Recipient, Payer, Type, Date_1, Receipt_Date, Check_Number, Receipt, Amount, Ctm_FullName, Date_2, ForB, Time_1, ID_Essential, OrderId, Number1, Tick1, Text1 FROM dbo.Check1";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
            this.sqlCommand_0[1] = new SqlCommand();
            this.sqlCommand_0[1].Connection = this.SqlConnection_0;
            this.sqlCommand_0[1].CommandText = "SELECT ID, Ctm_ID, Bank, Account_Number, Recipient, Payer, Type, Date_1, Receipt_Date, Check_Number, Receipt, Amount, Ctm_FullName, Date_2, ForB, Time_1, ID_Essential, OrderId, Number1, Tick1, Text1 FROM dbo.Check1 WHERE (Type = '1')";
            this.sqlCommand_0[1].CommandType = CommandType.Text;
            this.sqlCommand_0[2] = new SqlCommand();
            this.sqlCommand_0[2].Connection = this.SqlConnection_0;
            this.sqlCommand_0[2].CommandText = "SELECT ID, Ctm_ID, Bank, Account_Number, Recipient, Payer, Type, Date_1, Receipt_Date, Check_Number, Receipt, Amount, Ctm_FullName, Date_2, ForB, Time_1, ID_Essential, OrderId, Number1, Tick1, Text1 FROM dbo.Check1 WHERE (Type = '1') AND (Receipt = 1)";
            this.sqlCommand_0[2].CommandType = CommandType.Text;
            this.sqlCommand_0[3] = new SqlCommand();
            this.sqlCommand_0[3].Connection = this.SqlConnection_0;
            this.sqlCommand_0[3].CommandText = "SELECT ID, Ctm_ID, Bank, Account_Number, Recipient, Payer, Type, Date_1, Receipt_Date, Check_Number, Receipt, Amount, Ctm_FullName, Date_2, ForB, Time_1, ID_Essential, OrderId, Number1, Tick1, Text1 FROM dbo.Check1 WHERE (Type = '1') AND (Receipt = 0)";
            this.sqlCommand_0[3].CommandType = CommandType.Text;
            this.sqlCommand_0[4] = new SqlCommand();
            this.sqlCommand_0[4].Connection = this.SqlConnection_0;
            this.sqlCommand_0[4].CommandText = "SELECT ID, Ctm_ID, Bank, Account_Number, Recipient, Payer, Type, Date_1, Receipt_Date, Check_Number, Receipt, Amount, Ctm_FullName, Date_2, ForB, Time_1, ID_Essential, OrderId, Number1, Tick1, Text1 FROM dbo.Check1 WHERE (Type = '2')";
            this.sqlCommand_0[4].CommandType = CommandType.Text;
            this.sqlCommand_0[5] = new SqlCommand();
            this.sqlCommand_0[5].Connection = this.SqlConnection_0;
            this.sqlCommand_0[5].CommandText = "SELECT ID, Ctm_ID, Bank, Account_Number, Recipient, Payer, Type, Date_1, Receipt_Date, Check_Number, Receipt, Amount, Ctm_FullName, Date_2, ForB, Time_1, ID_Essential, OrderId, Number1, Tick1, Text1 FROM dbo.Check1 WHERE (Type = '2') AND (Receipt = 0)";
            this.sqlCommand_0[5].CommandType = CommandType.Text;
            this.sqlCommand_0[6] = new SqlCommand();
            this.sqlCommand_0[6].Connection = this.SqlConnection_0;
            this.sqlCommand_0[6].CommandText = "SELECT ID, Ctm_ID, Bank, Account_Number, Recipient, Payer, Type, Date_1, Receipt_Date, Check_Number, Receipt, Amount, Ctm_FullName, Date_2, ForB, Time_1, ID_Essential, OrderId, Number1, Tick1, Text1 FROM dbo.Check1 WHERE (Type = '2') AND (Receipt = 1)";
            this.sqlCommand_0[6].CommandType = CommandType.Text;
            this.sqlCommand_0[7] = new SqlCommand();
            this.sqlCommand_0[7].Connection = this.SqlConnection_0;
            this.sqlCommand_0[7].CommandText = "SELECT ID, Ctm_ID, Bank, Account_Number, Recipient, Payer, Type, Date_1, Receipt_Date, Check_Number, Receipt, Amount, Ctm_FullName, Date_2, ForB, Time_1, ID_Essential, OrderId, Number1, Tick1, Text1 FROM dbo.Check1 WHERE (Receipt = 0)";
            this.sqlCommand_0[7].CommandType = CommandType.Text;
            this.sqlCommand_0[8] = new SqlCommand();
            this.sqlCommand_0[8].Connection = this.SqlConnection_0;
            this.sqlCommand_0[8].CommandText = "SELECT ID, Ctm_ID, Bank, Account_Number, Recipient, Payer, Type, Date_1, Receipt_Date, Check_Number, Receipt, Amount, Ctm_FullName, Date_2, ForB, Time_1, ID_Essential, OrderId, Number1, Tick1, Text1 FROM dbo.Check1  WHERE (Receipt = 1)";
            this.sqlCommand_0[8].CommandType = CommandType.Text;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DatabaseDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "Check1");
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DatabaseDataSet.Check1DataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [DataObjectMethod(DataObjectMethodType.Update, true), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(int? Ctm_ID, string Bank, string Account_Number, string Recipient, string Payer, string Type, string Date_1, string Receipt_Date, string Check_Number, bool? Receipt, double? Amount, string Ctm_FullName, string Date_2, string ForB, string Time_1, int? ID_Essential, string OrderId, int? Number1, bool? Tick1, string Text1, int Original_ID, int? Original_Ctm_ID, string Original_Bank, string Original_Account_Number, string Original_Recipient, string Original_Payer, string Original_Type, string Original_Date_1, string Original_Receipt_Date, string Original_Check_Number, bool? Original_Receipt, double? Original_Amount, string Original_Ctm_FullName, string Original_Date_2, string Original_Time_1, int? Original_ID_Essential, string Original_OrderId, int? Original_Number1, bool? Original_Tick1, string Original_Text1)
        {
            return this.Update(Ctm_ID, Bank, Account_Number, Recipient, Payer, Type, Date_1, Receipt_Date, Check_Number, Receipt, Amount, Ctm_FullName, Date_2, ForB, Time_1, ID_Essential, OrderId, Number1, Tick1, Text1, Original_ID, Original_Ctm_ID, Original_Bank, Original_Account_Number, Original_Recipient, Original_Payer, Original_Type, Original_Date_1, Original_Receipt_Date, Original_Check_Number, Original_Receipt, Original_Amount, Original_Ctm_FullName, Original_Date_2, Original_Time_1, Original_ID_Essential, Original_OrderId, Original_Number1, Original_Tick1, Original_Text1, Original_ID);
        }

        [DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Update, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(int? Ctm_ID, string Bank, string Account_Number, string Recipient, string Payer, string Type, string Date_1, string Receipt_Date, string Check_Number, bool? Receipt, double? Amount, string Ctm_FullName, string Date_2, string ForB, string Time_1, int? ID_Essential, string OrderId, int? Number1, bool? Tick1, string Text1, int Original_ID, int? Original_Ctm_ID, string Original_Bank, string Original_Account_Number, string Original_Recipient, string Original_Payer, string Original_Type, string Original_Date_1, string Original_Receipt_Date, string Original_Check_Number, bool? Original_Receipt, double? Original_Amount, string Original_Ctm_FullName, string Original_Date_2, string Original_Time_1, int? Original_ID_Essential, string Original_OrderId, int? Original_Number1, bool? Original_Tick1, string Original_Text1, int ID)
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
            if (Bank == null)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = Bank;
            }
            if (Account_Number == null)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = Account_Number;
            }
            if (Recipient == null)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = Recipient;
            }
            if (Payer == null)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = Payer;
            }
            if (Type == null)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = Type;
            }
            if (Date_1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = Date_1;
            }
            if (Receipt_Date == null)
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = Receipt_Date;
            }
            if (Check_Number == null)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = Check_Number;
            }
            if (Receipt.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = Receipt.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            if (Amount.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = Amount.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Ctm_FullName == null)
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = Ctm_FullName;
            }
            if (Date_2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = Date_2;
            }
            if (ForB == null)
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = ForB;
            }
            if (Time_1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = Time_1;
            }
            if (ID_Essential.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = ID_Essential.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = DBNull.Value;
            }
            if (OrderId == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = OrderId;
            }
            if (Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = DBNull.Value;
            }
            if (Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = Text1;
            }
            this.Adapter.UpdateCommand.Parameters[20].Value = Original_ID;
            if (Original_Ctm_ID.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x16].Value = Original_Ctm_ID.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x16].Value = DBNull.Value;
            }
            if (Original_Bank == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x18].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x18].Value = Original_Bank;
            }
            if (Original_Account_Number == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = Original_Account_Number;
            }
            if (Original_Recipient == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = Original_Recipient;
            }
            if (Original_Payer == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[30].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[30].Value = Original_Payer;
            }
            if (Original_Type == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = Original_Type;
            }
            if (Original_Date_1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = Original_Date_1;
            }
            if (Original_Receipt_Date == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = Original_Receipt_Date;
            }
            if (Original_Check_Number == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x26].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x26].Value = Original_Check_Number;
            }
            if (Original_Receipt.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x27].Value = 0;
                this.Adapter.UpdateCommand.Parameters[40].Value = Original_Receipt.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x27].Value = 1;
                this.Adapter.UpdateCommand.Parameters[40].Value = DBNull.Value;
            }
            if (Original_Amount.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x29].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2a].Value = Original_Amount.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x29].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2a].Value = DBNull.Value;
            }
            if (Original_Ctm_FullName == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2c].Value = Original_Ctm_FullName;
            }
            if (Original_Date_2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2e].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2e].Value = Original_Date_2;
            }
            if (Original_Time_1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x30].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x30].Value = Original_Time_1;
            }
            if (Original_ID_Essential.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x31].Value = 0;
                this.Adapter.UpdateCommand.Parameters[50].Value = Original_ID_Essential.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x31].Value = 1;
                this.Adapter.UpdateCommand.Parameters[50].Value = DBNull.Value;
            }
            if (Original_OrderId == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x33].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x34].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x33].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x34].Value = Original_OrderId;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x35].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x36].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x35].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x36].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x37].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x38].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x37].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x38].Value = DBNull.Value;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x39].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x3a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x39].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x3a].Value = Original_Text1;
            }
            this.Adapter.UpdateCommand.Parameters[0x3b].Value = ID;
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

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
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

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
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

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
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

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

