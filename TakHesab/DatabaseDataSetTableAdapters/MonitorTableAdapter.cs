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

    [Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), ToolboxItem(true), HelpKeyword("vs.data.TableAdapter"), DataObject(true), DesignerCategory("code")]
    public class MonitorTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public MonitorTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Delete, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Delete(int Original_ID, string Original_Namemodel, int? Original_id_com, int? Original_id_order, int? Original_quantity1, double? Original_price, double? Original_sumprice, int? Original_id_rprman)
        {
            int num2;
            this.Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
            if (Original_Namemodel == null)
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 1;
                this.Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 0;
                this.Adapter.DeleteCommand.Parameters[2].Value = Original_Namemodel;
            }
            if (Original_id_com.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 0;
                this.Adapter.DeleteCommand.Parameters[4].Value = Original_id_com.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 1;
                this.Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Original_id_order.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_id_order.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Original_quantity1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_quantity1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Original_price.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_price.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Original_sumprice.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_sumprice.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
            }
            if (Original_id_rprman.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[14].Value = Original_id_rprman.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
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

        [DataObjectMethod(DataObjectMethodType.Fill, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Fill(DatabaseDataSet.MonitorDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DataObjectMethod(DataObjectMethodType.Select, true), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual DatabaseDataSet.MonitorDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            DatabaseDataSet.MonitorDataTable dataTable = new DatabaseDataSet.MonitorDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Insert, true), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Insert(string Namemodel, int? id_com, int? id_order, int? quantity1, double? price, double? sumprice, int? id_rprman)
        {
            int num2;
            if (Namemodel == null)
            {
                this.Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0].Value = Namemodel;
            }
            if (id_com.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = id_com.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            if (id_order.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = id_order.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            if (quantity1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = quantity1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            if (price.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = price.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            if (sumprice.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = sumprice.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            if (id_rprman.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = id_rprman.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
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
                DataSetTable = "Monitor",
                ColumnMappings = { 
                    { 
                        "ID",
                        "ID"
                    },
                    { 
                        "Namemodel",
                        "Namemodel"
                    },
                    { 
                        "id_com",
                        "id_com"
                    },
                    { 
                        "id_order",
                        "id_order"
                    },
                    { 
                        "quantity1",
                        "quantity1"
                    },
                    { 
                        "price",
                        "price"
                    },
                    { 
                        "sumprice",
                        "sumprice"
                    },
                    { 
                        "id_rprman",
                        "id_rprman"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[Monitor] WHERE (([ID] = @Original_ID) AND ((@IsNull_Namemodel = 1 AND [Namemodel] IS NULL) OR ([Namemodel] = @Original_Namemodel)) AND ((@IsNull_id_com = 1 AND [id_com] IS NULL) OR ([id_com] = @Original_id_com)) AND ((@IsNull_id_order = 1 AND [id_order] IS NULL) OR ([id_order] = @Original_id_order)) AND ((@IsNull_quantity1 = 1 AND [quantity1] IS NULL) OR ([quantity1] = @Original_quantity1)) AND ((@IsNull_price = 1 AND [price] IS NULL) OR ([price] = @Original_price)) AND ((@IsNull_sumprice = 1 AND [sumprice] IS NULL) OR ([sumprice] = @Original_sumprice)) AND ((@IsNull_id_rprman = 1 AND [id_rprman] IS NULL) OR ([id_rprman] = @Original_id_rprman)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Namemodel", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Namemodel", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_id_com", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_com", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_id_com", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_com", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_id_order", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_order", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_id_order", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_order", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_quantity1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "quantity1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_quantity1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "quantity1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_price", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "price", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_price", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "price", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sumprice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sumprice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sumprice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "sumprice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_id_rprman", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_rprman", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_id_rprman", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_rprman", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[Monitor] ([Namemodel], [id_com], [id_order], [quantity1], [price], [sumprice], [id_rprman]) VALUES (@Namemodel, @id_com, @id_order, @quantity1, @price, @sumprice, @id_rprman);\r\nSELECT ID, Namemodel, id_com, id_order, quantity1, price, sumprice, id_rprman FROM Monitor WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Namemodel", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@id_com", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_com", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@id_order", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_order", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@quantity1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "quantity1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@price", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "price", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@sumprice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "sumprice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@id_rprman", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_rprman", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[Monitor] SET [Namemodel] = @Namemodel, [id_com] = @id_com, [id_order] = @id_order, [quantity1] = @quantity1, [price] = @price, [sumprice] = @sumprice, [id_rprman] = @id_rprman WHERE (([ID] = @Original_ID) AND ((@IsNull_Namemodel = 1 AND [Namemodel] IS NULL) OR ([Namemodel] = @Original_Namemodel)) AND ((@IsNull_id_com = 1 AND [id_com] IS NULL) OR ([id_com] = @Original_id_com)) AND ((@IsNull_id_order = 1 AND [id_order] IS NULL) OR ([id_order] = @Original_id_order)) AND ((@IsNull_quantity1 = 1 AND [quantity1] IS NULL) OR ([quantity1] = @Original_quantity1)) AND ((@IsNull_price = 1 AND [price] IS NULL) OR ([price] = @Original_price)) AND ((@IsNull_sumprice = 1 AND [sumprice] IS NULL) OR ([sumprice] = @Original_sumprice)) AND ((@IsNull_id_rprman = 1 AND [id_rprman] IS NULL) OR ([id_rprman] = @Original_id_rprman)));\r\nSELECT ID, Namemodel, id_com, id_order, quantity1, price, sumprice, id_rprman FROM Monitor WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Namemodel", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@id_com", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_com", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@id_order", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_order", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@quantity1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "quantity1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@price", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "price", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@sumprice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "sumprice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@id_rprman", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_rprman", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Namemodel", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Namemodel", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_id_com", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_com", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_id_com", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_com", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_id_order", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_order", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_id_order", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_order", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_quantity1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "quantity1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_quantity1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "quantity1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_price", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "price", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_price", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "price", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sumprice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sumprice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sumprice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "sumprice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_id_rprman", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_rprman", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_id_rprman", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_rprman", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlCommand_0[0].CommandText = "SELECT ID, Namemodel, id_com, id_order, quantity1, price, sumprice, id_rprman FROM dbo.Monitor";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DatabaseDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "Monitor");
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DatabaseDataSet.MonitorDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Update, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(string Namemodel, int? id_com, int? id_order, int? quantity1, double? price, double? sumprice, int? id_rprman, int Original_ID, string Original_Namemodel, int? Original_id_com, int? Original_id_order, int? Original_quantity1, double? Original_price, double? Original_sumprice, int? Original_id_rprman)
        {
            return this.Update(Namemodel, id_com, id_order, quantity1, price, sumprice, id_rprman, Original_ID, Original_Namemodel, Original_id_com, Original_id_order, Original_quantity1, Original_price, Original_sumprice, Original_id_rprman, Original_ID);
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Update, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(string Namemodel, int? id_com, int? id_order, int? quantity1, double? price, double? sumprice, int? id_rprman, int Original_ID, string Original_Namemodel, int? Original_id_com, int? Original_id_order, int? Original_quantity1, double? Original_price, double? Original_sumprice, int? Original_id_rprman, int ID)
        {
            int num2;
            if (Namemodel == null)
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = Namemodel;
            }
            if (id_com.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = id_com.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            if (id_order.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = id_order.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            if (quantity1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = quantity1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            if (price.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = price.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            if (sumprice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = sumprice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            if (id_rprman.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = id_rprman.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            this.Adapter.UpdateCommand.Parameters[7].Value = Original_ID;
            if (Original_Namemodel == null)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = 1;
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = 0;
                this.Adapter.UpdateCommand.Parameters[9].Value = Original_Namemodel;
            }
            if (Original_id_com.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = 0;
                this.Adapter.UpdateCommand.Parameters[11].Value = Original_id_com.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = 1;
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            if (Original_id_order.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = 0;
                this.Adapter.UpdateCommand.Parameters[13].Value = Original_id_order.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = 1;
                this.Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
            }
            if (Original_quantity1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = 0;
                this.Adapter.UpdateCommand.Parameters[15].Value = Original_quantity1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = 1;
                this.Adapter.UpdateCommand.Parameters[15].Value = DBNull.Value;
            }
            if (Original_price.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x11].Value = Original_price.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x11].Value = DBNull.Value;
            }
            if (Original_sumprice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x13].Value = Original_sumprice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x13].Value = DBNull.Value;
            }
            if (Original_id_rprman.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x15].Value = Original_id_rprman.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x15].Value = DBNull.Value;
            }
            this.Adapter.UpdateCommand.Parameters[0x16].Value = ID;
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

