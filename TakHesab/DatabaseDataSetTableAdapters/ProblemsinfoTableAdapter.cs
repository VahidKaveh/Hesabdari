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

    [HelpKeyword("vs.data.TableAdapter"), DesignerCategory("code"), DataObject(true), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), ToolboxItem(true)]
    public class ProblemsinfoTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public ProblemsinfoTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Delete, true), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Delete(int Original_ID, double? Original_Problems)
        {
            int num2;
            this.Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
            if (Original_Problems.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 0;
                this.Adapter.DeleteCommand.Parameters[2].Value = Original_Problems.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 1;
                this.Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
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

        [DataObjectMethod(DataObjectMethodType.Fill, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Fill(DatabaseDataSet.ProblemsinfoDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Select, true)]
        public virtual DatabaseDataSet.ProblemsinfoDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            DatabaseDataSet.ProblemsinfoDataTable dataTable = new DatabaseDataSet.ProblemsinfoDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Insert, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Insert(double? Problems, string Otherservices, string Accessories)
        {
            int num2;
            if (Problems.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0].Value = Problems.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
            }
            if (Otherservices == null)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = Otherservices;
            }
            if (Accessories == null)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = Accessories;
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
                DataSetTable = "Problemsinfo",
                ColumnMappings = { 
                    { 
                        "ID",
                        "ID"
                    },
                    { 
                        "Problems",
                        "Problems"
                    },
                    { 
                        "Otherservices",
                        "Otherservices"
                    },
                    { 
                        "Accessories",
                        "Accessories"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[Problemsinfo] WHERE (([ID] = @Original_ID) AND ((@IsNull_Problems = 1 AND [Problems] IS NULL) OR ([Problems] = @Original_Problems)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Problems", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Problems", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Problems", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Problems", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[Problemsinfo] ([Problems], [Otherservices], [Accessories]) VALUES (@Problems, @Otherservices, @Accessories);\r\nSELECT ID, Problems, Otherservices, Accessories FROM Problemsinfo WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Problems", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Problems", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Otherservices", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Otherservices", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Accessories", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Accessories", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[Problemsinfo] SET [Problems] = @Problems, [Otherservices] = @Otherservices, [Accessories] = @Accessories WHERE (([ID] = @Original_ID) AND ((@IsNull_Problems = 1 AND [Problems] IS NULL) OR ([Problems] = @Original_Problems)));\r\nSELECT ID, Problems, Otherservices, Accessories FROM Problemsinfo WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Problems", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Problems", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Otherservices", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Otherservices", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Accessories", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Accessories", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Problems", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Problems", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Problems", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Problems", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlCommand_0 = new SqlCommand[] { new SqlCommand() };
            this.sqlCommand_0[0].Connection = this.SqlConnection_0;
            this.sqlCommand_0[0].CommandText = "SELECT ID, Problems, Otherservices, Accessories FROM dbo.Problemsinfo";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DatabaseDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "Problemsinfo");
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(DatabaseDataSet.ProblemsinfoDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Update, true)]
        public virtual int Update(double? Problems, string Otherservices, string Accessories, int Original_ID, double? Original_Problems)
        {
            return this.Update(Problems, Otherservices, Accessories, Original_ID, Original_Problems, Original_ID);
        }

        [DataObjectMethod(DataObjectMethodType.Update, true), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(double? Problems, string Otherservices, string Accessories, int Original_ID, double? Original_Problems, int ID)
        {
            int num2;
            if (Problems.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = Problems.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
            }
            if (Otherservices == null)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = Otherservices;
            }
            if (Accessories == null)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = Accessories;
            }
            this.Adapter.UpdateCommand.Parameters[3].Value = Original_ID;
            if (Original_Problems.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = 0;
                this.Adapter.UpdateCommand.Parameters[5].Value = Original_Problems.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = 1;
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            this.Adapter.UpdateCommand.Parameters[6].Value = ID;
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

