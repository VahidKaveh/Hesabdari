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

    [DataObject(true), DesignerCategory("code"), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), ToolboxItem(true), HelpKeyword("vs.data.TableAdapter")]
    public class usersettingTableAdapter : Component
    {
        private bool MatcOwvul0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public usersettingTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Delete(int Original_ID, int Original_OrderIndex, string Original_OrderName, int Original_Orderidasli, int Original_TahvilIndex, string Original_TahvilName, int Original_Tahvilidasli, int Original_TamirIndex, string Original_TamirName, int Original_Tamiridasli, int Original_UserIndex1, int Original_UserIndex2, int Original_UserIndex3, int Original_UserIndex4, int Original_UserIndex5, int Original_UserIndex6, int Original_UserIndex7, int Original_UserIndex8, int Original_UserIndex9)
        {
            int num2;
            this.Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
            this.Adapter.DeleteCommand.Parameters[1].Value = Original_OrderIndex;
            if (Original_OrderName == null)
            {
                throw new ArgumentNullException("Original_OrderName");
            }
            this.Adapter.DeleteCommand.Parameters[2].Value = Original_OrderName;
            this.Adapter.DeleteCommand.Parameters[3].Value = Original_Orderidasli;
            this.Adapter.DeleteCommand.Parameters[4].Value = Original_TahvilIndex;
            if (Original_TahvilName == null)
            {
                throw new ArgumentNullException("Original_TahvilName");
            }
            this.Adapter.DeleteCommand.Parameters[5].Value = Original_TahvilName;
            this.Adapter.DeleteCommand.Parameters[6].Value = Original_Tahvilidasli;
            this.Adapter.DeleteCommand.Parameters[7].Value = Original_TamirIndex;
            if (Original_TamirName == null)
            {
                throw new ArgumentNullException("Original_TamirName");
            }
            this.Adapter.DeleteCommand.Parameters[8].Value = Original_TamirName;
            this.Adapter.DeleteCommand.Parameters[9].Value = Original_Tamiridasli;
            this.Adapter.DeleteCommand.Parameters[10].Value = Original_UserIndex1;
            this.Adapter.DeleteCommand.Parameters[11].Value = Original_UserIndex2;
            this.Adapter.DeleteCommand.Parameters[12].Value = Original_UserIndex3;
            this.Adapter.DeleteCommand.Parameters[13].Value = Original_UserIndex4;
            this.Adapter.DeleteCommand.Parameters[14].Value = Original_UserIndex5;
            this.Adapter.DeleteCommand.Parameters[15].Value = Original_UserIndex6;
            this.Adapter.DeleteCommand.Parameters[0x10].Value = Original_UserIndex7;
            this.Adapter.DeleteCommand.Parameters[0x11].Value = Original_UserIndex8;
            this.Adapter.DeleteCommand.Parameters[0x12].Value = Original_UserIndex9;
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

        [DataObjectMethod(DataObjectMethodType.Fill, true), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Fill(n_hesabdataDataSet.usersettingDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Select, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual n_hesabdataDataSet.usersettingDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            n_hesabdataDataSet.usersettingDataTable dataTable = new n_hesabdataDataSet.usersettingDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Insert, true), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Insert(int OrderIndex, string OrderName, int Orderidasli, int TahvilIndex, string TahvilName, int Tahvilidasli, int TamirIndex, string TamirName, int Tamiridasli, int UserIndex1, int UserIndex2, int UserIndex3, int UserIndex4, int UserIndex5, int UserIndex6, int UserIndex7, int UserIndex8, int UserIndex9)
        {
            int num2;
            this.Adapter.InsertCommand.Parameters[0].Value = OrderIndex;
            if (OrderName == null)
            {
                throw new ArgumentNullException("OrderName");
            }
            this.Adapter.InsertCommand.Parameters[1].Value = OrderName;
            this.Adapter.InsertCommand.Parameters[2].Value = Orderidasli;
            this.Adapter.InsertCommand.Parameters[3].Value = TahvilIndex;
            if (TahvilName == null)
            {
                throw new ArgumentNullException("TahvilName");
            }
            this.Adapter.InsertCommand.Parameters[4].Value = TahvilName;
            this.Adapter.InsertCommand.Parameters[5].Value = Tahvilidasli;
            this.Adapter.InsertCommand.Parameters[6].Value = TamirIndex;
            if (TamirName == null)
            {
                throw new ArgumentNullException("TamirName");
            }
            this.Adapter.InsertCommand.Parameters[7].Value = TamirName;
            this.Adapter.InsertCommand.Parameters[8].Value = Tamiridasli;
            this.Adapter.InsertCommand.Parameters[9].Value = UserIndex1;
            this.Adapter.InsertCommand.Parameters[10].Value = UserIndex2;
            this.Adapter.InsertCommand.Parameters[11].Value = UserIndex3;
            this.Adapter.InsertCommand.Parameters[12].Value = UserIndex4;
            this.Adapter.InsertCommand.Parameters[13].Value = UserIndex5;
            this.Adapter.InsertCommand.Parameters[14].Value = UserIndex6;
            this.Adapter.InsertCommand.Parameters[15].Value = UserIndex7;
            this.Adapter.InsertCommand.Parameters[0x10].Value = UserIndex8;
            this.Adapter.InsertCommand.Parameters[0x11].Value = UserIndex9;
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
                DataSetTable = "usersetting",
                ColumnMappings = { 
                    { 
                        "ID",
                        "ID"
                    },
                    { 
                        "OrderIndex",
                        "OrderIndex"
                    },
                    { 
                        "OrderName",
                        "OrderName"
                    },
                    { 
                        "Orderidasli",
                        "Orderidasli"
                    },
                    { 
                        "TahvilIndex",
                        "TahvilIndex"
                    },
                    { 
                        "TahvilName",
                        "TahvilName"
                    },
                    { 
                        "Tahvilidasli",
                        "Tahvilidasli"
                    },
                    { 
                        "TamirIndex",
                        "TamirIndex"
                    },
                    { 
                        "TamirName",
                        "TamirName"
                    },
                    { 
                        "Tamiridasli",
                        "Tamiridasli"
                    },
                    { 
                        "UserIndex1",
                        "UserIndex1"
                    },
                    { 
                        "UserIndex2",
                        "UserIndex2"
                    },
                    { 
                        "UserIndex3",
                        "UserIndex3"
                    },
                    { 
                        "UserIndex4",
                        "UserIndex4"
                    },
                    { 
                        "UserIndex5",
                        "UserIndex5"
                    },
                    { 
                        "UserIndex6",
                        "UserIndex6"
                    },
                    { 
                        "UserIndex7",
                        "UserIndex7"
                    },
                    { 
                        "UserIndex8",
                        "UserIndex8"
                    },
                    { 
                        "UserIndex9",
                        "UserIndex9"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[usersetting] WHERE (([ID] = @Original_ID) AND ([OrderIndex] = @Original_OrderIndex) AND ([OrderName] = @Original_OrderName) AND ([Orderidasli] = @Original_Orderidasli) AND ([TahvilIndex] = @Original_TahvilIndex) AND ([TahvilName] = @Original_TahvilName) AND ([Tahvilidasli] = @Original_Tahvilidasli) AND ([TamirIndex] = @Original_TamirIndex) AND ([TamirName] = @Original_TamirName) AND ([Tamiridasli] = @Original_Tamiridasli) AND ([UserIndex1] = @Original_UserIndex1) AND ([UserIndex2] = @Original_UserIndex2) AND ([UserIndex3] = @Original_UserIndex3) AND ([UserIndex4] = @Original_UserIndex4) AND ([UserIndex5] = @Original_UserIndex5) AND ([UserIndex6] = @Original_UserIndex6) AND ([UserIndex7] = @Original_UserIndex7) AND ([UserIndex8] = @Original_UserIndex8) AND ([UserIndex9] = @Original_UserIndex9))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_OrderIndex", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "OrderIndex", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_OrderName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "OrderName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Orderidasli", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Orderidasli", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_TahvilIndex", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TahvilIndex", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_TahvilName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "TahvilName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tahvilidasli", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tahvilidasli", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_TamirIndex", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TamirIndex", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_TamirName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "TamirName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tamiridasli", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tamiridasli", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_UserIndex1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_UserIndex2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_UserIndex3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_UserIndex4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex4", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_UserIndex5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex5", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_UserIndex6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex6", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_UserIndex7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex7", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_UserIndex8", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex8", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_UserIndex9", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex9", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[usersetting] ([OrderIndex], [OrderName], [Orderidasli], [TahvilIndex], [TahvilName], [Tahvilidasli], [TamirIndex], [TamirName], [Tamiridasli], [UserIndex1], [UserIndex2], [UserIndex3], [UserIndex4], [UserIndex5], [UserIndex6], [UserIndex7], [UserIndex8], [UserIndex9]) VALUES (@OrderIndex, @OrderName, @Orderidasli, @TahvilIndex, @TahvilName, @Tahvilidasli, @TamirIndex, @TamirName, @Tamiridasli, @UserIndex1, @UserIndex2, @UserIndex3, @UserIndex4, @UserIndex5, @UserIndex6, @UserIndex7, @UserIndex8, @UserIndex9);\r\nSELECT ID, OrderIndex, OrderName, Orderidasli, TahvilIndex, TahvilName, Tahvilidasli, TamirIndex, TamirName, Tamiridasli, UserIndex1, UserIndex2, UserIndex3, UserIndex4, UserIndex5, UserIndex6, UserIndex7, UserIndex8, UserIndex9 FROM usersetting WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@OrderIndex", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "OrderIndex", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@OrderName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "OrderName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Orderidasli", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Orderidasli", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@TahvilIndex", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TahvilIndex", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@TahvilName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "TahvilName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tahvilidasli", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tahvilidasli", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@TamirIndex", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TamirIndex", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@TamirName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "TamirName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tamiridasli", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tamiridasli", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@UserIndex1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@UserIndex2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@UserIndex3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@UserIndex4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@UserIndex5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@UserIndex6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex6", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@UserIndex7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex7", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@UserIndex8", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex8", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@UserIndex9", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex9", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[usersetting] SET [OrderIndex] = @OrderIndex, [OrderName] = @OrderName, [Orderidasli] = @Orderidasli, [TahvilIndex] = @TahvilIndex, [TahvilName] = @TahvilName, [Tahvilidasli] = @Tahvilidasli, [TamirIndex] = @TamirIndex, [TamirName] = @TamirName, [Tamiridasli] = @Tamiridasli, [UserIndex1] = @UserIndex1, [UserIndex2] = @UserIndex2, [UserIndex3] = @UserIndex3, [UserIndex4] = @UserIndex4, [UserIndex5] = @UserIndex5, [UserIndex6] = @UserIndex6, [UserIndex7] = @UserIndex7, [UserIndex8] = @UserIndex8, [UserIndex9] = @UserIndex9 WHERE (([ID] = @Original_ID) AND ([OrderIndex] = @Original_OrderIndex) AND ([OrderName] = @Original_OrderName) AND ([Orderidasli] = @Original_Orderidasli) AND ([TahvilIndex] = @Original_TahvilIndex) AND ([TahvilName] = @Original_TahvilName) AND ([Tahvilidasli] = @Original_Tahvilidasli) AND ([TamirIndex] = @Original_TamirIndex) AND ([TamirName] = @Original_TamirName) AND ([Tamiridasli] = @Original_Tamiridasli) AND ([UserIndex1] = @Original_UserIndex1) AND ([UserIndex2] = @Original_UserIndex2) AND ([UserIndex3] = @Original_UserIndex3) AND ([UserIndex4] = @Original_UserIndex4) AND ([UserIndex5] = @Original_UserIndex5) AND ([UserIndex6] = @Original_UserIndex6) AND ([UserIndex7] = @Original_UserIndex7) AND ([UserIndex8] = @Original_UserIndex8) AND ([UserIndex9] = @Original_UserIndex9));\r\nSELECT ID, OrderIndex, OrderName, Orderidasli, TahvilIndex, TahvilName, Tahvilidasli, TamirIndex, TamirName, Tamiridasli, UserIndex1, UserIndex2, UserIndex3, UserIndex4, UserIndex5, UserIndex6, UserIndex7, UserIndex8, UserIndex9 FROM usersetting WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@OrderIndex", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "OrderIndex", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@OrderName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "OrderName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Orderidasli", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Orderidasli", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@TahvilIndex", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TahvilIndex", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@TahvilName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "TahvilName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tahvilidasli", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tahvilidasli", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@TamirIndex", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TamirIndex", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@TamirName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "TamirName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tamiridasli", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tamiridasli", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@UserIndex1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@UserIndex2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@UserIndex3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@UserIndex4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@UserIndex5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@UserIndex6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex6", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@UserIndex7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex7", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@UserIndex8", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex8", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@UserIndex9", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex9", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_OrderIndex", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "OrderIndex", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_OrderName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "OrderName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Orderidasli", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Orderidasli", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_TahvilIndex", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TahvilIndex", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_TahvilName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "TahvilName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tahvilidasli", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tahvilidasli", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_TamirIndex", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "TamirIndex", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_TamirName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "TamirName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tamiridasli", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tamiridasli", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_UserIndex1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_UserIndex2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_UserIndex3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_UserIndex4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex4", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_UserIndex5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex5", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_UserIndex6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex6", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_UserIndex7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex7", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_UserIndex8", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex8", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_UserIndex9", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "UserIndex9", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ID", SqlDbType.Int, 4, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Current, false, null, "", "", ""));
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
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
            this.sqlCommand_0[0].CommandText = "SELECT ID, OrderIndex, OrderName, Orderidasli, TahvilIndex, TahvilName, Tahvilidasli, TamirIndex, TamirName, Tamiridasli, UserIndex1, UserIndex2, UserIndex3, UserIndex4, UserIndex5, UserIndex6, UserIndex7, UserIndex8, UserIndex9 FROM dbo.usersetting";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(n_hesabdataDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "usersetting");
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(n_hesabdataDataSet.usersettingDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [DataObjectMethod(DataObjectMethodType.Update, true), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(int OrderIndex, string OrderName, int Orderidasli, int TahvilIndex, string TahvilName, int Tahvilidasli, int TamirIndex, string TamirName, int Tamiridasli, int UserIndex1, int UserIndex2, int UserIndex3, int UserIndex4, int UserIndex5, int UserIndex6, int UserIndex7, int UserIndex8, int UserIndex9, int Original_ID, int Original_OrderIndex, string Original_OrderName, int Original_Orderidasli, int Original_TahvilIndex, string Original_TahvilName, int Original_Tahvilidasli, int Original_TamirIndex, string Original_TamirName, int Original_Tamiridasli, int Original_UserIndex1, int Original_UserIndex2, int Original_UserIndex3, int Original_UserIndex4, int Original_UserIndex5, int Original_UserIndex6, int Original_UserIndex7, int Original_UserIndex8, int Original_UserIndex9)
        {
            return this.Update(OrderIndex, OrderName, Orderidasli, TahvilIndex, TahvilName, Tahvilidasli, TamirIndex, TamirName, Tamiridasli, UserIndex1, UserIndex2, UserIndex3, UserIndex4, UserIndex5, UserIndex6, UserIndex7, UserIndex8, UserIndex9, Original_ID, Original_OrderIndex, Original_OrderName, Original_Orderidasli, Original_TahvilIndex, Original_TahvilName, Original_Tahvilidasli, Original_TamirIndex, Original_TamirName, Original_Tamiridasli, Original_UserIndex1, Original_UserIndex2, Original_UserIndex3, Original_UserIndex4, Original_UserIndex5, Original_UserIndex6, Original_UserIndex7, Original_UserIndex8, Original_UserIndex9, Original_ID);
        }

        [DataObjectMethod(DataObjectMethodType.Update, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(int OrderIndex, string OrderName, int Orderidasli, int TahvilIndex, string TahvilName, int Tahvilidasli, int TamirIndex, string TamirName, int Tamiridasli, int UserIndex1, int UserIndex2, int UserIndex3, int UserIndex4, int UserIndex5, int UserIndex6, int UserIndex7, int UserIndex8, int UserIndex9, int Original_ID, int Original_OrderIndex, string Original_OrderName, int Original_Orderidasli, int Original_TahvilIndex, string Original_TahvilName, int Original_Tahvilidasli, int Original_TamirIndex, string Original_TamirName, int Original_Tamiridasli, int Original_UserIndex1, int Original_UserIndex2, int Original_UserIndex3, int Original_UserIndex4, int Original_UserIndex5, int Original_UserIndex6, int Original_UserIndex7, int Original_UserIndex8, int Original_UserIndex9, int ID)
        {
            int num2;
            this.Adapter.UpdateCommand.Parameters[0].Value = OrderIndex;
            if (OrderName == null)
            {
                throw new ArgumentNullException("OrderName");
            }
            this.Adapter.UpdateCommand.Parameters[1].Value = OrderName;
            this.Adapter.UpdateCommand.Parameters[2].Value = Orderidasli;
            this.Adapter.UpdateCommand.Parameters[3].Value = TahvilIndex;
            if (TahvilName == null)
            {
                throw new ArgumentNullException("TahvilName");
            }
            this.Adapter.UpdateCommand.Parameters[4].Value = TahvilName;
            this.Adapter.UpdateCommand.Parameters[5].Value = Tahvilidasli;
            this.Adapter.UpdateCommand.Parameters[6].Value = TamirIndex;
            if (TamirName == null)
            {
                throw new ArgumentNullException("TamirName");
            }
            this.Adapter.UpdateCommand.Parameters[7].Value = TamirName;
            this.Adapter.UpdateCommand.Parameters[8].Value = Tamiridasli;
            this.Adapter.UpdateCommand.Parameters[9].Value = UserIndex1;
            this.Adapter.UpdateCommand.Parameters[10].Value = UserIndex2;
            this.Adapter.UpdateCommand.Parameters[11].Value = UserIndex3;
            this.Adapter.UpdateCommand.Parameters[12].Value = UserIndex4;
            this.Adapter.UpdateCommand.Parameters[13].Value = UserIndex5;
            this.Adapter.UpdateCommand.Parameters[14].Value = UserIndex6;
            this.Adapter.UpdateCommand.Parameters[15].Value = UserIndex7;
            this.Adapter.UpdateCommand.Parameters[0x10].Value = UserIndex8;
            this.Adapter.UpdateCommand.Parameters[0x11].Value = UserIndex9;
            this.Adapter.UpdateCommand.Parameters[0x12].Value = Original_ID;
            this.Adapter.UpdateCommand.Parameters[0x13].Value = Original_OrderIndex;
            if (Original_OrderName == null)
            {
                throw new ArgumentNullException("Original_OrderName");
            }
            this.Adapter.UpdateCommand.Parameters[20].Value = Original_OrderName;
            this.Adapter.UpdateCommand.Parameters[0x15].Value = Original_Orderidasli;
            this.Adapter.UpdateCommand.Parameters[0x16].Value = Original_TahvilIndex;
            if (Original_TahvilName == null)
            {
                throw new ArgumentNullException("Original_TahvilName");
            }
            this.Adapter.UpdateCommand.Parameters[0x17].Value = Original_TahvilName;
            this.Adapter.UpdateCommand.Parameters[0x18].Value = Original_Tahvilidasli;
            this.Adapter.UpdateCommand.Parameters[0x19].Value = Original_TamirIndex;
            if (Original_TamirName == null)
            {
                throw new ArgumentNullException("Original_TamirName");
            }
            this.Adapter.UpdateCommand.Parameters[0x1a].Value = Original_TamirName;
            this.Adapter.UpdateCommand.Parameters[0x1b].Value = Original_Tamiridasli;
            this.Adapter.UpdateCommand.Parameters[0x1c].Value = Original_UserIndex1;
            this.Adapter.UpdateCommand.Parameters[0x1d].Value = Original_UserIndex2;
            this.Adapter.UpdateCommand.Parameters[30].Value = Original_UserIndex3;
            this.Adapter.UpdateCommand.Parameters[0x1f].Value = Original_UserIndex4;
            this.Adapter.UpdateCommand.Parameters[0x20].Value = Original_UserIndex5;
            this.Adapter.UpdateCommand.Parameters[0x21].Value = Original_UserIndex6;
            this.Adapter.UpdateCommand.Parameters[0x22].Value = Original_UserIndex7;
            this.Adapter.UpdateCommand.Parameters[0x23].Value = Original_UserIndex8;
            this.Adapter.UpdateCommand.Parameters[0x24].Value = Original_UserIndex9;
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

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public bool ClearBeforeFill
        {
            get
            {
                return this.MatcOwvul0;
            }
            set
            {
                this.MatcOwvul0 = value;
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

