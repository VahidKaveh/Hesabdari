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

    [DataObject(true), HelpKeyword("vs.data.TableAdapter"), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), DesignerCategory("code"), ToolboxItem(true)]
    public class RepairmanTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public RepairmanTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Delete, true), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Delete(int Original_ID, string Original_FName, string Original_LName, string Original_TPhone, string Original_MPhone, string Original_Address, int? Original_Cash1, string Original_Darsad, bool? Original_Delete1, string Original_Text1, string Original_Text2, int? Original_Number1, bool? Original_Tick1)
        {
            int num2;
            this.Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
            if (Original_FName == null)
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 1;
                this.Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 0;
                this.Adapter.DeleteCommand.Parameters[2].Value = Original_FName;
            }
            if (Original_LName == null)
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 1;
                this.Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 0;
                this.Adapter.DeleteCommand.Parameters[4].Value = Original_LName;
            }
            if (Original_TPhone == null)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_TPhone;
            }
            if (Original_MPhone == null)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_MPhone;
            }
            if (Original_Address == null)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_Address;
            }
            if (Original_Cash1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_Cash1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
            }
            if (Original_Darsad == null)
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[14].Value = Original_Darsad;
            }
            if (Original_Delete1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = Original_Delete1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = Original_Text1;
            }
            if (Original_Text2 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[20].Value = Original_Text2;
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

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Fill, true)]
        public virtual int Fill(DatabaseDataSet.RepairmanDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DataObjectMethod(DataObjectMethodType.Select, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual DatabaseDataSet.RepairmanDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            DatabaseDataSet.RepairmanDataTable dataTable = new DatabaseDataSet.RepairmanDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Insert, true), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Insert(string FName, string LName, string TPhone, string MPhone, string Address, int? Cash1, string Darsad, bool? Delete1, string Text1, string Text2, int? Number1, bool? Tick1)
        {
            int num2;
            if (FName == null)
            {
                this.Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0].Value = FName;
            }
            if (LName == null)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = LName;
            }
            if (TPhone == null)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = TPhone;
            }
            if (MPhone == null)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = MPhone;
            }
            if (Address == null)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = Address;
            }
            if (Cash1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = Cash1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            if (Darsad == null)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = Darsad;
            }
            if (Delete1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[7].Value = Delete1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
            }
            if (Text1 == null)
            {
                this.Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[8].Value = Text1;
            }
            if (Text2 == null)
            {
                this.Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[9].Value = Text2;
            }
            if (Number1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[10].Value = Number1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[11].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[11].Value = DBNull.Value;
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
                DataSetTable = "Repairman",
                ColumnMappings = { 
                    { 
                        "ID",
                        "ID"
                    },
                    { 
                        "FName",
                        "FName"
                    },
                    { 
                        "LName",
                        "LName"
                    },
                    { 
                        "TPhone",
                        "TPhone"
                    },
                    { 
                        "MPhone",
                        "MPhone"
                    },
                    { 
                        "Address",
                        "Address"
                    },
                    { 
                        "Cash1",
                        "Cash1"
                    },
                    { 
                        "Darsad",
                        "Darsad"
                    },
                    { 
                        "Delete1",
                        "Delete1"
                    },
                    { 
                        "Text1",
                        "Text1"
                    },
                    { 
                        "Text2",
                        "Text2"
                    },
                    { 
                        "Number1",
                        "Number1"
                    },
                    { 
                        "Tick1",
                        "Tick1"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[Repairman] WHERE (([ID] = @Original_ID) AND ((@IsNull_FName = 1 AND [FName] IS NULL) OR ([FName] = @Original_FName)) AND ((@IsNull_LName = 1 AND [LName] IS NULL) OR ([LName] = @Original_LName)) AND ((@IsNull_TPhone = 1 AND [TPhone] IS NULL) OR ([TPhone] = @Original_TPhone)) AND ((@IsNull_MPhone = 1 AND [MPhone] IS NULL) OR ([MPhone] = @Original_MPhone)) AND ((@IsNull_Address = 1 AND [Address] IS NULL) OR ([Address] = @Original_Address)) AND ((@IsNull_Cash1 = 1 AND [Cash1] IS NULL) OR ([Cash1] = @Original_Cash1)) AND ((@IsNull_Darsad = 1 AND [Darsad] IS NULL) OR ([Darsad] = @Original_Darsad)) AND ((@IsNull_Delete1 = 1 AND [Delete1] IS NULL) OR ([Delete1] = @Original_Delete1)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_FName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "FName", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_FName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "FName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_LName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "LName", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_LName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "LName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_TPhone", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TPhone", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_TPhone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "TPhone", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_MPhone", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "MPhone", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_MPhone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "MPhone", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Address", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Address", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Address", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Address", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Cash1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Cash1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Cash1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Cash1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Darsad", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Darsad", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Darsad", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Darsad", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Delete1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Delete1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Delete1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Delete1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[Repairman] ([FName], [LName], [TPhone], [MPhone], [Address], [Cash1], [Darsad], [Delete1], [Text1], [Text2], [Number1], [Tick1]) VALUES (@FName, @LName, @TPhone, @MPhone, @Address, @Cash1, @Darsad, @Delete1, @Text1, @Text2, @Number1, @Tick1);\r\nSELECT ID, FName, LName, TPhone, MPhone, Address, Cash1, Darsad, Delete1, Text1, Text2, Number1, Tick1 FROM dbo.Repairman WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@FName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "FName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@LName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "LName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@TPhone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "TPhone", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@MPhone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "MPhone", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Address", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Address", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Cash1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Cash1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Darsad", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Darsad", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Delete1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Delete1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[Repairman] SET [FName] = @FName, [LName] = @LName, [TPhone] = @TPhone, [MPhone] = @MPhone, [Address] = @Address, [Cash1] = @Cash1, [Darsad] = @Darsad, [Delete1] = @Delete1, [Text1] = @Text1, [Text2] = @Text2, [Number1] = @Number1, [Tick1] = @Tick1 WHERE (([ID] = @Original_ID) AND ((@IsNull_FName = 1 AND [FName] IS NULL) OR ([FName] = @Original_FName)) AND ((@IsNull_LName = 1 AND [LName] IS NULL) OR ([LName] = @Original_LName)) AND ((@IsNull_TPhone = 1 AND [TPhone] IS NULL) OR ([TPhone] = @Original_TPhone)) AND ((@IsNull_MPhone = 1 AND [MPhone] IS NULL) OR ([MPhone] = @Original_MPhone)) AND ((@IsNull_Address = 1 AND [Address] IS NULL) OR ([Address] = @Original_Address)) AND ((@IsNull_Cash1 = 1 AND [Cash1] IS NULL) OR ([Cash1] = @Original_Cash1)) AND ((@IsNull_Darsad = 1 AND [Darsad] IS NULL) OR ([Darsad] = @Original_Darsad)) AND ((@IsNull_Delete1 = 1 AND [Delete1] IS NULL) OR ([Delete1] = @Original_Delete1)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)));\r\nSELECT ID, FName, LName, TPhone, MPhone, Address, Cash1, Darsad, Delete1, Text1, Text2, Number1, Tick1 FROM dbo.Repairman WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@FName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "FName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@LName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "LName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@TPhone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "TPhone", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@MPhone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "MPhone", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Address", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Address", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Cash1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Cash1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Darsad", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Darsad", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Delete1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Delete1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_FName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "FName", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_FName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "FName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_LName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "LName", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_LName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "LName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_TPhone", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TPhone", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_TPhone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "TPhone", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_MPhone", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "MPhone", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_MPhone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "MPhone", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Address", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Address", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Address", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Address", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Cash1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Cash1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Cash1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Cash1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Darsad", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Darsad", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Darsad", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Darsad", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Delete1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Delete1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Delete1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Delete1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlCommand_0 = new SqlCommand[] { new SqlCommand() };
            this.sqlCommand_0[0].Connection = this.SqlConnection_0;
            this.sqlCommand_0[0].CommandText = "SELECT ID, FName, LName, TPhone, MPhone, Address, Cash1, Darsad, Delete1, Text1, Text2, Number1, Tick1 FROM dbo.Repairman";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(DatabaseDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "Repairman");
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(DatabaseDataSet.RepairmanDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Update, true), DebuggerNonUserCode]
        public virtual int Update(string FName, string LName, string TPhone, string MPhone, string Address, int? Cash1, string Darsad, bool? Delete1, string Text1, string Text2, int? Number1, bool? Tick1, int Original_ID, string Original_FName, string Original_LName, string Original_TPhone, string Original_MPhone, string Original_Address, int? Original_Cash1, string Original_Darsad, bool? Original_Delete1, string Original_Text1, string Original_Text2, int? Original_Number1, bool? Original_Tick1)
        {
            return this.Update(FName, LName, TPhone, MPhone, Address, Cash1, Darsad, Delete1, Text1, Text2, Number1, Tick1, Original_ID, Original_FName, Original_LName, Original_TPhone, Original_MPhone, Original_Address, Original_Cash1, Original_Darsad, Original_Delete1, Original_Text1, Original_Text2, Original_Number1, Original_Tick1, Original_ID);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Update, true)]
        public virtual int Update(string FName, string LName, string TPhone, string MPhone, string Address, int? Cash1, string Darsad, bool? Delete1, string Text1, string Text2, int? Number1, bool? Tick1, int Original_ID, string Original_FName, string Original_LName, string Original_TPhone, string Original_MPhone, string Original_Address, int? Original_Cash1, string Original_Darsad, bool? Original_Delete1, string Original_Text1, string Original_Text2, int? Original_Number1, bool? Original_Tick1, int ID)
        {
            int num2;
            if (FName == null)
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = FName;
            }
            if (LName == null)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = LName;
            }
            if (TPhone == null)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = TPhone;
            }
            if (MPhone == null)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = MPhone;
            }
            if (Address == null)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = Address;
            }
            if (Cash1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = Cash1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            if (Darsad == null)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = Darsad;
            }
            if (Delete1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = Delete1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
            }
            if (Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = Text1;
            }
            if (Text2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = Text2;
            }
            if (Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            this.Adapter.UpdateCommand.Parameters[12].Value = Original_ID;
            if (Original_FName == null)
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = 1;
                this.Adapter.UpdateCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = 0;
                this.Adapter.UpdateCommand.Parameters[14].Value = Original_FName;
            }
            if (Original_LName == null)
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x10].Value = Original_LName;
            }
            if (Original_TPhone == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x12].Value = Original_TPhone;
            }
            if (Original_MPhone == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = 1;
                this.Adapter.UpdateCommand.Parameters[20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = 0;
                this.Adapter.UpdateCommand.Parameters[20].Value = Original_MPhone;
            }
            if (Original_Address == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x16].Value = Original_Address;
            }
            if (Original_Cash1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x18].Value = Original_Cash1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x18].Value = DBNull.Value;
            }
            if (Original_Darsad == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = Original_Darsad;
            }
            if (Original_Delete1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = Original_Delete1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[30].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[30].Value = Original_Text1;
            }
            if (Original_Text2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = Original_Text2;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = DBNull.Value;
            }
            this.Adapter.UpdateCommand.Parameters[0x25].Value = ID;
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

