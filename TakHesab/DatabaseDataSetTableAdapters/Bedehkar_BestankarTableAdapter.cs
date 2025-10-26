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

    [DataObject(true), DesignerCategory("code"), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), ToolboxItem(true), HelpKeyword("vs.data.TableAdapter")]
    public class Bedehkar_BestankarTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public Bedehkar_BestankarTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Delete, true)]
        public virtual int Delete(int Original_ID, int? Original_Ctm_ID, string Original_Ctm_Name, double? Original_Amount, bool? Original_Bedehkar, bool? Original_Bestankar, string Original_Date_1, int? Original_Order_ID, bool? Original_Vosool, string Original_Date_2, int? Original_ID_Essential, int? Original_Number1, bool? Original_Tick1, string Original_Text1)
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
            if (Original_Ctm_Name == null)
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 1;
                this.Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 0;
                this.Adapter.DeleteCommand.Parameters[4].Value = Original_Ctm_Name;
            }
            if (Original_Amount.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_Amount.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Original_Bedehkar.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_Bedehkar.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Original_Bestankar.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_Bestankar.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Original_Date_1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_Date_1;
            }
            if (Original_Order_ID.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[14].Value = Original_Order_ID.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
            }
            if (Original_Vosool.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = Original_Vosool.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (Original_Date_2 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = Original_Date_2;
            }
            if (Original_ID_Essential.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[20].Value = Original_ID_Essential.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = DBNull.Value;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = Original_Text1;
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

        [DataObjectMethod(DataObjectMethodType.Fill, true), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Fill(DatabaseDataSet.Bedehkar_BestankarDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Fill, false)]
        public virtual int FillBybed(DatabaseDataSet.Bedehkar_BestankarDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[1];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Fill, false), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int FillBybes(DatabaseDataSet.Bedehkar_BestankarDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[2];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Select, true), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual DatabaseDataSet.Bedehkar_BestankarDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            DatabaseDataSet.Bedehkar_BestankarDataTable dataTable = new DatabaseDataSet.Bedehkar_BestankarDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Select, false), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual DatabaseDataSet.Bedehkar_BestankarDataTable GetDataBy()
        {
            this.Adapter.SelectCommand = this.CommandCollection[1];
            DatabaseDataSet.Bedehkar_BestankarDataTable dataTable = new DatabaseDataSet.Bedehkar_BestankarDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Select, false), DebuggerNonUserCode]
        public virtual DatabaseDataSet.Bedehkar_BestankarDataTable GetDataBy1()
        {
            this.Adapter.SelectCommand = this.CommandCollection[2];
            DatabaseDataSet.Bedehkar_BestankarDataTable dataTable = new DatabaseDataSet.Bedehkar_BestankarDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Insert, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Insert(int? Ctm_ID, string Ctm_Name, double? Amount, bool? Bedehkar, bool? Bestankar, string Date_1, string ForB, int? Order_ID, bool? Vosool, string Date_2, int? ID_Essential, int? Number1, bool? Tick1, string Text1)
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
            if (Ctm_Name == null)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = Ctm_Name;
            }
            if (Amount.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = Amount.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Bedehkar.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = Bedehkar.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Bestankar.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = Bestankar.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Date_1 == null)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = Date_1;
            }
            if (ForB == null)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = ForB;
            }
            if (Order_ID.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[7].Value = Order_ID.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
            }
            if (Vosool.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[8].Value = Vosool.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Date_2 == null)
            {
                this.Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[9].Value = Date_2;
            }
            if (ID_Essential.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[10].Value = ID_Essential.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Number1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[11].Value = Number1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[11].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[12].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[12].Value = DBNull.Value;
            }
            if (Text1 == null)
            {
                this.Adapter.InsertCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[13].Value = Text1;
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

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private void method_0()
        {
            this.sqlDataAdapter_0 = new SqlDataAdapter();
            DataTableMapping mapping = new DataTableMapping {
                SourceTable = "Table",
                DataSetTable = "Bedehkar_Bestankar",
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
                        "Ctm_Name",
                        "Ctm_Name"
                    },
                    { 
                        "Amount",
                        "Amount"
                    },
                    { 
                        "Bedehkar",
                        "Bedehkar"
                    },
                    { 
                        "Bestankar",
                        "Bestankar"
                    },
                    { 
                        "Date_1",
                        "Date_1"
                    },
                    { 
                        "ForB",
                        "ForB"
                    },
                    { 
                        "Order_ID",
                        "Order_ID"
                    },
                    { 
                        "Vosool",
                        "Vosool"
                    },
                    { 
                        "Date_2",
                        "Date_2"
                    },
                    { 
                        "ID_Essential",
                        "ID_Essential"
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
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[Bedehkar_Bestankar] WHERE (([ID] = @Original_ID) AND ((@IsNull_Ctm_ID = 1 AND [Ctm_ID] IS NULL) OR ([Ctm_ID] = @Original_Ctm_ID)) AND ((@IsNull_Ctm_Name = 1 AND [Ctm_Name] IS NULL) OR ([Ctm_Name] = @Original_Ctm_Name)) AND ((@IsNull_Amount = 1 AND [Amount] IS NULL) OR ([Amount] = @Original_Amount)) AND ((@IsNull_Bedehkar = 1 AND [Bedehkar] IS NULL) OR ([Bedehkar] = @Original_Bedehkar)) AND ((@IsNull_Bestankar = 1 AND [Bestankar] IS NULL) OR ([Bestankar] = @Original_Bestankar)) AND ((@IsNull_Date_1 = 1 AND [Date_1] IS NULL) OR ([Date_1] = @Original_Date_1)) AND ((@IsNull_Order_ID = 1 AND [Order_ID] IS NULL) OR ([Order_ID] = @Original_Order_ID)) AND ((@IsNull_Vosool = 1 AND [Vosool] IS NULL) OR ([Vosool] = @Original_Vosool)) AND ((@IsNull_Date_2 = 1 AND [Date_2] IS NULL) OR ([Date_2] = @Original_Date_2)) AND ((@IsNull_ID_Essential = 1 AND [ID_Essential] IS NULL) OR ([ID_Essential] = @Original_ID_Essential)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_Name", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_Name", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Ctm_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_Name", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Amount", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Amount", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Amount", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Amount", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Bedehkar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Bedehkar", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Bedehkar", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Bedehkar", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Bestankar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Bestankar", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Bestankar", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Bestankar", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Date_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Date_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Date_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Order_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Order_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Order_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Order_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Vosool", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Vosool", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Vosool", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Vosool", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Date_2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Date_2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Date_2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_ID_Essential", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID_Essential", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID_Essential", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID_Essential", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[Bedehkar_Bestankar] ([Ctm_ID], [Ctm_Name], [Amount], [Bedehkar], [Bestankar], [Date_1], [ForB], [Order_ID], [Vosool], [Date_2], [ID_Essential], [Number1], [Tick1], [Text1]) VALUES (@Ctm_ID, @Ctm_Name, @Amount, @Bedehkar, @Bestankar, @Date_1, @ForB, @Order_ID, @Vosool, @Date_2, @ID_Essential, @Number1, @Tick1, @Text1);\r\nSELECT ID, Ctm_ID, Ctm_Name, Amount, Bedehkar, Bestankar, Date_1, ForB, Order_ID, Vosool, Date_2, ID_Essential, Number1, Tick1, Text1 FROM dbo.Bedehkar_Bestankar WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Ctm_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_Name", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Amount", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Amount", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Bedehkar", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Bedehkar", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Bestankar", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Bestankar", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Date_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@ForB", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ForB", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Order_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Order_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Vosool", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Vosool", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Date_2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@ID_Essential", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID_Essential", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[Bedehkar_Bestankar] SET [Ctm_ID] = @Ctm_ID, [Ctm_Name] = @Ctm_Name, [Amount] = @Amount, [Bedehkar] = @Bedehkar, [Bestankar] = @Bestankar, [Date_1] = @Date_1, [ForB] = @ForB, [Order_ID] = @Order_ID, [Vosool] = @Vosool, [Date_2] = @Date_2, [ID_Essential] = @ID_Essential, [Number1] = @Number1, [Tick1] = @Tick1, [Text1] = @Text1 WHERE (([ID] = @Original_ID) AND ((@IsNull_Ctm_ID = 1 AND [Ctm_ID] IS NULL) OR ([Ctm_ID] = @Original_Ctm_ID)) AND ((@IsNull_Ctm_Name = 1 AND [Ctm_Name] IS NULL) OR ([Ctm_Name] = @Original_Ctm_Name)) AND ((@IsNull_Amount = 1 AND [Amount] IS NULL) OR ([Amount] = @Original_Amount)) AND ((@IsNull_Bedehkar = 1 AND [Bedehkar] IS NULL) OR ([Bedehkar] = @Original_Bedehkar)) AND ((@IsNull_Bestankar = 1 AND [Bestankar] IS NULL) OR ([Bestankar] = @Original_Bestankar)) AND ((@IsNull_Date_1 = 1 AND [Date_1] IS NULL) OR ([Date_1] = @Original_Date_1)) AND ((@IsNull_Order_ID = 1 AND [Order_ID] IS NULL) OR ([Order_ID] = @Original_Order_ID)) AND ((@IsNull_Vosool = 1 AND [Vosool] IS NULL) OR ([Vosool] = @Original_Vosool)) AND ((@IsNull_Date_2 = 1 AND [Date_2] IS NULL) OR ([Date_2] = @Original_Date_2)) AND ((@IsNull_ID_Essential = 1 AND [ID_Essential] IS NULL) OR ([ID_Essential] = @Original_ID_Essential)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)));\r\nSELECT ID, Ctm_ID, Ctm_Name, Amount, Bedehkar, Bestankar, Date_1, ForB, Order_ID, Vosool, Date_2, ID_Essential, Number1, Tick1, Text1 FROM dbo.Bedehkar_Bestankar WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Ctm_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_Name", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Amount", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Amount", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Bedehkar", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Bedehkar", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Bestankar", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Bestankar", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Date_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ForB", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ForB", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Order_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Order_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Vosool", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Vosool", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Date_2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ID_Essential", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID_Essential", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_Name", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_Name", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Ctm_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_Name", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Amount", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Amount", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Amount", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Amount", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Bedehkar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Bedehkar", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Bedehkar", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Bedehkar", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Bestankar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Bestankar", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Bestankar", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Bestankar", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Date_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Date_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Date_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Order_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Order_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Order_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Order_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Vosool", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Vosool", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Vosool", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Vosool", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Date_2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Date_2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Date_2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Date_2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_ID_Essential", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID_Essential", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID_Essential", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID_Essential", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Current, false, null, "", "", ""));
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        private void method_1()
        {
            this.sqlConnection_0 = new SqlConnection();
            this.sqlConnection_0.ConnectionString = Class2.string_1;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private void method_2()
        {
            this.sqlCommand_0 = new SqlCommand[3];
            this.sqlCommand_0[0] = new SqlCommand();
            this.sqlCommand_0[0].Connection = this.SqlConnection_0;
            this.sqlCommand_0[0].CommandText = "SELECT ID, Ctm_ID, Ctm_Name, Amount, Bedehkar, Bestankar, Date_1, ForB, Order_ID, Vosool, Date_2, ID_Essential, Number1, Tick1, Text1 FROM dbo.Bedehkar_Bestankar";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
            this.sqlCommand_0[1] = new SqlCommand();
            this.sqlCommand_0[1].Connection = this.SqlConnection_0;
            this.sqlCommand_0[1].CommandText = "SELECT ID, Ctm_ID, Ctm_Name, Amount, Bedehkar, Bestankar, Date_1, ForB, Order_ID, Vosool, Date_2, ID_Essential, Number1, Tick1, Text1 FROM dbo.Bedehkar_Bestankar WHERE (Bedehkar = 1) AND (Vosool = 0)";
            this.sqlCommand_0[1].CommandType = CommandType.Text;
            this.sqlCommand_0[2] = new SqlCommand();
            this.sqlCommand_0[2].Connection = this.SqlConnection_0;
            this.sqlCommand_0[2].CommandText = "SELECT ID, Ctm_ID, Ctm_Name, Amount, Bedehkar, Bestankar, Date_1, ForB, Order_ID, Vosool, Date_2, ID_Essential, Number1, Tick1, Text1 FROM dbo.Bedehkar_Bestankar  WHERE (Bestankar = 1) AND (Vosool = 0)";
            this.sqlCommand_0[2].CommandType = CommandType.Text;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DatabaseDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "Bedehkar_Bestankar");
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DatabaseDataSet.Bedehkar_BestankarDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [DataObjectMethod(DataObjectMethodType.Update, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Update(int? Ctm_ID, string Ctm_Name, double? Amount, bool? Bedehkar, bool? Bestankar, string Date_1, string ForB, int? Order_ID, bool? Vosool, string Date_2, int? ID_Essential, int? Number1, bool? Tick1, string Text1, int Original_ID, int? Original_Ctm_ID, string Original_Ctm_Name, double? Original_Amount, bool? Original_Bedehkar, bool? Original_Bestankar, string Original_Date_1, int? Original_Order_ID, bool? Original_Vosool, string Original_Date_2, int? Original_ID_Essential, int? Original_Number1, bool? Original_Tick1, string Original_Text1)
        {
            return this.Update(Ctm_ID, Ctm_Name, Amount, Bedehkar, Bestankar, Date_1, ForB, Order_ID, Vosool, Date_2, ID_Essential, Number1, Tick1, Text1, Original_ID, Original_Ctm_ID, Original_Ctm_Name, Original_Amount, Original_Bedehkar, Original_Bestankar, Original_Date_1, Original_Order_ID, Original_Vosool, Original_Date_2, Original_ID_Essential, Original_Number1, Original_Tick1, Original_Text1, Original_ID);
        }

        [HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Update, true), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(int? Ctm_ID, string Ctm_Name, double? Amount, bool? Bedehkar, bool? Bestankar, string Date_1, string ForB, int? Order_ID, bool? Vosool, string Date_2, int? ID_Essential, int? Number1, bool? Tick1, string Text1, int Original_ID, int? Original_Ctm_ID, string Original_Ctm_Name, double? Original_Amount, bool? Original_Bedehkar, bool? Original_Bestankar, string Original_Date_1, int? Original_Order_ID, bool? Original_Vosool, string Original_Date_2, int? Original_ID_Essential, int? Original_Number1, bool? Original_Tick1, string Original_Text1, int ID)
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
            if (Ctm_Name == null)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = Ctm_Name;
            }
            if (Amount.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = Amount.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Bedehkar.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = Bedehkar.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Bestankar.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = Bestankar.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Date_1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = Date_1;
            }
            if (ForB == null)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = ForB;
            }
            if (Order_ID.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = Order_ID.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
            }
            if (Vosool.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = Vosool.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Date_2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = Date_2;
            }
            if (ID_Essential.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = ID_Essential.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = DBNull.Value;
            }
            if (Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = Text1;
            }
            this.Adapter.UpdateCommand.Parameters[14].Value = Original_ID;
            if (Original_Ctm_ID.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x10].Value = Original_Ctm_ID.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (Original_Ctm_Name == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x12].Value = Original_Ctm_Name;
            }
            if (Original_Amount.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = 0;
                this.Adapter.UpdateCommand.Parameters[20].Value = Original_Amount.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = 1;
                this.Adapter.UpdateCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Original_Bedehkar.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x16].Value = Original_Bedehkar.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x16].Value = DBNull.Value;
            }
            if (Original_Bestankar.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x18].Value = Original_Bestankar.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x18].Value = DBNull.Value;
            }
            if (Original_Date_1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = Original_Date_1;
            }
            if (Original_Order_ID.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = Original_Order_ID.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            if (Original_Vosool.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[30].Value = Original_Vosool.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[30].Value = DBNull.Value;
            }
            if (Original_Date_2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = Original_Date_2;
            }
            if (Original_ID_Essential.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = Original_ID_Essential.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = DBNull.Value;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x26].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x26].Value = DBNull.Value;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x27].Value = 1;
                this.Adapter.UpdateCommand.Parameters[40].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x27].Value = 0;
                this.Adapter.UpdateCommand.Parameters[40].Value = Original_Text1;
            }
            this.Adapter.UpdateCommand.Parameters[0x29].Value = ID;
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

