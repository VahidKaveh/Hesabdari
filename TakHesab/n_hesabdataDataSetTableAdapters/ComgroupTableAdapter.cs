namespace TakHesab.n_hesabdataDataSetTableAdapters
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

    [DataObject(true), HelpKeyword("vs.data.TableAdapter"), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), ToolboxItem(true), DesignerCategory("code")]
    public class ComgroupTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public ComgroupTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Delete, true)]
        public virtual int Delete(int Original_ID, int? Original_Firstid, string Original_Groupname, int? Original_Idfar, int? Original_Number1, string Original_Txtname1, int? Original_Number2, int? Original_Number3, string Original_Txtname2, int? Original_Number4, int? Original_Number5, int? Original_Number6, int? Original_Number7)
        {
            int num2;
            this.Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
            if (Original_Firstid.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 0;
                this.Adapter.DeleteCommand.Parameters[2].Value = Original_Firstid.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 1;
                this.Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Original_Groupname == null)
            {
                throw new ArgumentNullException("Original_Groupname");
            }
            this.Adapter.DeleteCommand.Parameters[3].Value = Original_Groupname;
            if (Original_Idfar.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[4].Value = 0;
                this.Adapter.DeleteCommand.Parameters[5].Value = Original_Idfar.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[4].Value = 1;
                this.Adapter.DeleteCommand.Parameters[5].Value = DBNull.Value;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[6].Value = 0;
                this.Adapter.DeleteCommand.Parameters[7].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[6].Value = 1;
                this.Adapter.DeleteCommand.Parameters[7].Value = DBNull.Value;
            }
            if (Original_Txtname1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[8].Value = 1;
                this.Adapter.DeleteCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[8].Value = 0;
                this.Adapter.DeleteCommand.Parameters[9].Value = Original_Txtname1;
            }
            if (Original_Number2.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[10].Value = 0;
                this.Adapter.DeleteCommand.Parameters[11].Value = Original_Number2.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[10].Value = 1;
                this.Adapter.DeleteCommand.Parameters[11].Value = DBNull.Value;
            }
            if (Original_Number3.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[12].Value = 0;
                this.Adapter.DeleteCommand.Parameters[13].Value = Original_Number3.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[12].Value = 1;
                this.Adapter.DeleteCommand.Parameters[13].Value = DBNull.Value;
            }
            if (Original_Txtname2 == null)
            {
                this.Adapter.DeleteCommand.Parameters[14].Value = 1;
                this.Adapter.DeleteCommand.Parameters[15].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[14].Value = 0;
                this.Adapter.DeleteCommand.Parameters[15].Value = Original_Txtname2;
            }
            if (Original_Number4.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x10].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x11].Value = Original_Number4.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x10].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x11].Value = DBNull.Value;
            }
            if (Original_Number5.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x12].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x13].Value = Original_Number5.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x12].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x13].Value = DBNull.Value;
            }
            if (Original_Number6.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[20].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x15].Value = Original_Number6.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[20].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x15].Value = DBNull.Value;
            }
            if (Original_Number7.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x16].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x17].Value = Original_Number7.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x16].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x17].Value = DBNull.Value;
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
        public virtual int Fill(n_hesabdataDataSet.ComgroupDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DataObjectMethod(DataObjectMethodType.Select, true), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual n_hesabdataDataSet.ComgroupDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            n_hesabdataDataSet.ComgroupDataTable dataTable = new n_hesabdataDataSet.ComgroupDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DataObjectMethod(DataObjectMethodType.Insert, true), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Insert(int? Firstid, string Groupname, int? Idfar, int? Number1, string Txtname1, int? Number2, int? Number3, string Txtname2, int? Number4, int? Number5, int? Number6, int? Number7)
        {
            int num2;
            if (Firstid.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0].Value = Firstid.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
            }
            if (Groupname == null)
            {
                throw new ArgumentNullException("Groupname");
            }
            this.Adapter.InsertCommand.Parameters[1].Value = Groupname;
            if (Idfar.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = Idfar.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Number1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = Number1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Txtname1 == null)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = Txtname1;
            }
            if (Number2.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = Number2.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            if (Number3.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = Number3.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Txtname2 == null)
            {
                this.Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[7].Value = Txtname2;
            }
            if (Number4.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[8].Value = Number4.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Number5.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[9].Value = Number5.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
            }
            if (Number6.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[10].Value = Number6.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Number7.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[11].Value = Number7.Value;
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
                DataSetTable = "Comgroup",
                ColumnMappings = { 
                    { 
                        "ID",
                        "ID"
                    },
                    { 
                        "Firstid",
                        "Firstid"
                    },
                    { 
                        "Groupname",
                        "Groupname"
                    },
                    { 
                        "Idfar",
                        "Idfar"
                    },
                    { 
                        "Number1",
                        "Number1"
                    },
                    { 
                        "Txtname1",
                        "Txtname1"
                    },
                    { 
                        "Number2",
                        "Number2"
                    },
                    { 
                        "Number3",
                        "Number3"
                    },
                    { 
                        "Txtname2",
                        "Txtname2"
                    },
                    { 
                        "Number4",
                        "Number4"
                    },
                    { 
                        "Number5",
                        "Number5"
                    },
                    { 
                        "Number6",
                        "Number6"
                    },
                    { 
                        "Number7",
                        "Number7"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[Comgroup] WHERE (([ID] = @Original_ID) AND ((@IsNull_Firstid = 1 AND [Firstid] IS NULL) OR ([Firstid] = @Original_Firstid)) AND ([Groupname] = @Original_Groupname) AND ((@IsNull_Idfar = 1 AND [Idfar] IS NULL) OR ([Idfar] = @Original_Idfar)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Txtname1 = 1 AND [Txtname1] IS NULL) OR ([Txtname1] = @Original_Txtname1)) AND ((@IsNull_Number2 = 1 AND [Number2] IS NULL) OR ([Number2] = @Original_Number2)) AND ((@IsNull_Number3 = 1 AND [Number3] IS NULL) OR ([Number3] = @Original_Number3)) AND ((@IsNull_Txtname2 = 1 AND [Txtname2] IS NULL) OR ([Txtname2] = @Original_Txtname2)) AND ((@IsNull_Number4 = 1 AND [Number4] IS NULL) OR ([Number4] = @Original_Number4)) AND ((@IsNull_Number5 = 1 AND [Number5] IS NULL) OR ([Number5] = @Original_Number5)) AND ((@IsNull_Number6 = 1 AND [Number6] IS NULL) OR ([Number6] = @Original_Number6)) AND ((@IsNull_Number7 = 1 AND [Number7] IS NULL) OR ([Number7] = @Original_Number7)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Firstid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Firstid", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Firstid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Firstid", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Groupname", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Groupname", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Idfar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Idfar", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Idfar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Idfar", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Txtname1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Txtname1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Txtname1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Txtname1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Txtname2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Txtname2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Txtname2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Txtname2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number6", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number6", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number7", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number7", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[Comgroup] ([Firstid], [Groupname], [Idfar], [Number1], [Txtname1], [Number2], [Number3], [Txtname2], [Number4], [Number5], [Number6], [Number7]) VALUES (@Firstid, @Groupname, @Idfar, @Number1, @Txtname1, @Number2, @Number3, @Txtname2, @Number4, @Number5, @Number6, @Number7);\r\nSELECT ID, Firstid, Groupname, Idfar, Number1, Txtname1, Number2, Number3, Txtname2, Number4, Number5, Number6, Number7 FROM Comgroup WHERE (Groupname = @Groupname)";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Firstid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Firstid", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Groupname", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Groupname", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Idfar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Idfar", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Txtname1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Txtname1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Txtname2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Txtname2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number6", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number7", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[Comgroup] SET [Firstid] = @Firstid, [Groupname] = @Groupname, [Idfar] = @Idfar, [Number1] = @Number1, [Txtname1] = @Txtname1, [Number2] = @Number2, [Number3] = @Number3, [Txtname2] = @Txtname2, [Number4] = @Number4, [Number5] = @Number5, [Number6] = @Number6, [Number7] = @Number7 WHERE (([ID] = @Original_ID) AND ((@IsNull_Firstid = 1 AND [Firstid] IS NULL) OR ([Firstid] = @Original_Firstid)) AND ([Groupname] = @Original_Groupname) AND ((@IsNull_Idfar = 1 AND [Idfar] IS NULL) OR ([Idfar] = @Original_Idfar)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Txtname1 = 1 AND [Txtname1] IS NULL) OR ([Txtname1] = @Original_Txtname1)) AND ((@IsNull_Number2 = 1 AND [Number2] IS NULL) OR ([Number2] = @Original_Number2)) AND ((@IsNull_Number3 = 1 AND [Number3] IS NULL) OR ([Number3] = @Original_Number3)) AND ((@IsNull_Txtname2 = 1 AND [Txtname2] IS NULL) OR ([Txtname2] = @Original_Txtname2)) AND ((@IsNull_Number4 = 1 AND [Number4] IS NULL) OR ([Number4] = @Original_Number4)) AND ((@IsNull_Number5 = 1 AND [Number5] IS NULL) OR ([Number5] = @Original_Number5)) AND ((@IsNull_Number6 = 1 AND [Number6] IS NULL) OR ([Number6] = @Original_Number6)) AND ((@IsNull_Number7 = 1 AND [Number7] IS NULL) OR ([Number7] = @Original_Number7)));\r\nSELECT ID, Firstid, Groupname, Idfar, Number1, Txtname1, Number2, Number3, Txtname2, Number4, Number5, Number6, Number7 FROM Comgroup WHERE (Groupname = @Groupname)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Firstid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Firstid", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Groupname", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Groupname", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Idfar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Idfar", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Txtname1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Txtname1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Txtname2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Txtname2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number6", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number7", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Firstid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Firstid", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Firstid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Firstid", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Groupname", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Groupname", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Idfar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Idfar", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Idfar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Idfar", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Txtname1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Txtname1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Txtname1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Txtname1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Txtname2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Txtname2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Txtname2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Txtname2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number6", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number6", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number7", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number7", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlCommand_0 = new SqlCommand[] { new SqlCommand() };
            this.sqlCommand_0[0].Connection = this.SqlConnection_0;
            this.sqlCommand_0[0].CommandText = "SELECT ID, Firstid, Groupname, Idfar, Number1, Txtname1, Number2, Number3, Txtname2, Number4, Number5, Number6, Number7 FROM dbo.Comgroup";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Update(n_hesabdataDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "Comgroup");
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(n_hesabdataDataSet.ComgroupDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [DataObjectMethod(DataObjectMethodType.Update, true), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(int? Firstid, int? Idfar, int? Number1, string Txtname1, int? Number2, int? Number3, string Txtname2, int? Number4, int? Number5, int? Number6, int? Number7, int Original_ID, int? Original_Firstid, string Original_Groupname, int? Original_Idfar, int? Original_Number1, string Original_Txtname1, int? Original_Number2, int? Original_Number3, string Original_Txtname2, int? Original_Number4, int? Original_Number5, int? Original_Number6, int? Original_Number7)
        {
            return this.Update(Firstid, Original_Groupname, Idfar, Number1, Txtname1, Number2, Number3, Txtname2, Number4, Number5, Number6, Number7, Original_ID, Original_Firstid, Original_Groupname, Original_Idfar, Original_Number1, Original_Txtname1, Original_Number2, Original_Number3, Original_Txtname2, Original_Number4, Original_Number5, Original_Number6, Original_Number7);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Update, true), DebuggerNonUserCode]
        public virtual int Update(int? Firstid, string Groupname, int? Idfar, int? Number1, string Txtname1, int? Number2, int? Number3, string Txtname2, int? Number4, int? Number5, int? Number6, int? Number7, int Original_ID, int? Original_Firstid, string Original_Groupname, int? Original_Idfar, int? Original_Number1, string Original_Txtname1, int? Original_Number2, int? Original_Number3, string Original_Txtname2, int? Original_Number4, int? Original_Number5, int? Original_Number6, int? Original_Number7)
        {
            int num2;
            if (Firstid.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = Firstid.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
            }
            if (Groupname == null)
            {
                throw new ArgumentNullException("Groupname");
            }
            this.Adapter.UpdateCommand.Parameters[1].Value = Groupname;
            if (Idfar.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = Idfar.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Txtname1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = Txtname1;
            }
            if (Number2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = Number2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            if (Number3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = Number3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Txtname2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = Txtname2;
            }
            if (Number4.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = Number4.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Number5.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = Number5.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            if (Number6.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = Number6.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Number7.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = Number7.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            this.Adapter.UpdateCommand.Parameters[12].Value = Original_ID;
            if (Original_Firstid.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = 0;
                this.Adapter.UpdateCommand.Parameters[14].Value = Original_Firstid.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = 1;
                this.Adapter.UpdateCommand.Parameters[14].Value = DBNull.Value;
            }
            if (Original_Groupname == null)
            {
                throw new ArgumentNullException("Original_Groupname");
            }
            this.Adapter.UpdateCommand.Parameters[15].Value = Original_Groupname;
            if (Original_Idfar.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x11].Value = Original_Idfar.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x11].Value = DBNull.Value;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x13].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x13].Value = DBNull.Value;
            }
            if (Original_Txtname1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x15].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x15].Value = Original_Txtname1;
            }
            if (Original_Number2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x17].Value = Original_Number2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x17].Value = DBNull.Value;
            }
            if (Original_Number3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x19].Value = Original_Number3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x19].Value = DBNull.Value;
            }
            if (Original_Txtname2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = Original_Txtname2;
            }
            if (Original_Number4.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = Original_Number4.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = DBNull.Value;
            }
            if (Original_Number5.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[30].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = Original_Number5.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[30].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = DBNull.Value;
            }
            if (Original_Number6.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x20].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x21].Value = Original_Number6.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x20].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x21].Value = DBNull.Value;
            }
            if (Original_Number7.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x22].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x23].Value = Original_Number7.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x22].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x23].Value = DBNull.Value;
            }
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

