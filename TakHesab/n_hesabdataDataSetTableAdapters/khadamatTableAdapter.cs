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

    [ToolboxItem(true), HelpKeyword("vs.data.TableAdapter"), DataObject(true), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), DesignerCategory("code")]
    public class khadamatTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public khadamatTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, true), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Delete(int Original_ID, int? Original_id_khadamat, int? Original_id_order, int? Original_quantity1, double? Original_price, double? Original_sumprice, bool? Original_chk_1, string Original_Txtname2, int? Original_Number4, int? Original_Number5, double? Original_Number6, double? Original_Number7)
        {
            int num2;
            this.Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
            if (Original_id_khadamat.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 0;
                this.Adapter.DeleteCommand.Parameters[2].Value = Original_id_khadamat.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 1;
                this.Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Original_id_order.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 0;
                this.Adapter.DeleteCommand.Parameters[4].Value = Original_id_order.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 1;
                this.Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Original_quantity1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_quantity1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Original_price.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_price.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Original_sumprice.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_sumprice.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Original_chk_1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_chk_1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
            }
            if (Original_Txtname2 == null)
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[14].Value = Original_Txtname2;
            }
            if (Original_Number4.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = Original_Number4.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (Original_Number5.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = Original_Number5.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = DBNull.Value;
            }
            if (Original_Number6.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[20].Value = Original_Number6.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Original_Number7.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = Original_Number7.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = DBNull.Value;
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

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Fill, true)]
        public virtual int Fill(n_hesabdataDataSet.khadamatDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Select, true)]
        public virtual n_hesabdataDataSet.khadamatDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            n_hesabdataDataSet.khadamatDataTable dataTable = new n_hesabdataDataSet.khadamatDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Insert, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Insert(int? id_khadamat, string khadamatname, int? id_order, int? quantity1, double? price, double? sumprice, bool? chk_1, string Txtname2, int? Number4, int? Number5, double? Number6, double? Number7)
        {
            int num2;
            if (id_khadamat.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0].Value = id_khadamat.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
            }
            if (khadamatname == null)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = khadamatname;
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
            if (chk_1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = chk_1.Value;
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

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        private void method_0()
        {
            this.sqlDataAdapter_0 = new SqlDataAdapter();
            DataTableMapping mapping = new DataTableMapping {
                SourceTable = "Table",
                DataSetTable = "khadamat",
                ColumnMappings = { 
                    { 
                        "ID",
                        "ID"
                    },
                    { 
                        "id_khadamat",
                        "id_khadamat"
                    },
                    { 
                        "khadamatname",
                        "khadamatname"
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
                        "chk_1",
                        "chk_1"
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
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[khadamat] WHERE (([ID] = @Original_ID) AND ((@IsNull_id_khadamat = 1 AND [id_khadamat] IS NULL) OR ([id_khadamat] = @Original_id_khadamat)) AND ((@IsNull_id_order = 1 AND [id_order] IS NULL) OR ([id_order] = @Original_id_order)) AND ((@IsNull_quantity1 = 1 AND [quantity1] IS NULL) OR ([quantity1] = @Original_quantity1)) AND ((@IsNull_price = 1 AND [price] IS NULL) OR ([price] = @Original_price)) AND ((@IsNull_sumprice = 1 AND [sumprice] IS NULL) OR ([sumprice] = @Original_sumprice)) AND ((@IsNull_chk_1 = 1 AND [chk_1] IS NULL) OR ([chk_1] = @Original_chk_1)) AND ((@IsNull_Txtname2 = 1 AND [Txtname2] IS NULL) OR ([Txtname2] = @Original_Txtname2)) AND ((@IsNull_Number4 = 1 AND [Number4] IS NULL) OR ([Number4] = @Original_Number4)) AND ((@IsNull_Number5 = 1 AND [Number5] IS NULL) OR ([Number5] = @Original_Number5)) AND ((@IsNull_Number6 = 1 AND [Number6] IS NULL) OR ([Number6] = @Original_Number6)) AND ((@IsNull_Number7 = 1 AND [Number7] IS NULL) OR ([Number7] = @Original_Number7)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_id_khadamat", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_khadamat", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_id_khadamat", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_khadamat", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_id_order", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_order", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_id_order", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_order", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_quantity1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "quantity1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_quantity1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "quantity1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_price", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "price", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_price", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "price", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sumprice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sumprice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sumprice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "sumprice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_chk_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "chk_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_chk_1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "chk_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Txtname2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Txtname2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Txtname2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Txtname2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number6", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number6", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number6", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number7", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number7", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number7", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[khadamat] ([id_khadamat], [khadamatname], [id_order], [quantity1], [price], [sumprice], [chk_1], [Txtname2], [Number4], [Number5], [Number6], [Number7]) VALUES (@id_khadamat, @khadamatname, @id_order, @quantity1, @price, @sumprice, @chk_1, @Txtname2, @Number4, @Number5, @Number6, @Number7);\r\nSELECT ID, id_khadamat, khadamatname, id_order, quantity1, price, sumprice, chk_1, Txtname2, Number4, Number5, Number6, Number7 FROM khadamat WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@id_khadamat", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_khadamat", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@khadamatname", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "khadamatname", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@id_order", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_order", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@quantity1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "quantity1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@price", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "price", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@sumprice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "sumprice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@chk_1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "chk_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Txtname2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Txtname2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number6", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number6", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number7", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number7", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[khadamat] SET [id_khadamat] = @id_khadamat, [khadamatname] = @khadamatname, [id_order] = @id_order, [quantity1] = @quantity1, [price] = @price, [sumprice] = @sumprice, [chk_1] = @chk_1, [Txtname2] = @Txtname2, [Number4] = @Number4, [Number5] = @Number5, [Number6] = @Number6, [Number7] = @Number7 WHERE (([ID] = @Original_ID) AND ((@IsNull_id_khadamat = 1 AND [id_khadamat] IS NULL) OR ([id_khadamat] = @Original_id_khadamat)) AND ((@IsNull_id_order = 1 AND [id_order] IS NULL) OR ([id_order] = @Original_id_order)) AND ((@IsNull_quantity1 = 1 AND [quantity1] IS NULL) OR ([quantity1] = @Original_quantity1)) AND ((@IsNull_price = 1 AND [price] IS NULL) OR ([price] = @Original_price)) AND ((@IsNull_sumprice = 1 AND [sumprice] IS NULL) OR ([sumprice] = @Original_sumprice)) AND ((@IsNull_chk_1 = 1 AND [chk_1] IS NULL) OR ([chk_1] = @Original_chk_1)) AND ((@IsNull_Txtname2 = 1 AND [Txtname2] IS NULL) OR ([Txtname2] = @Original_Txtname2)) AND ((@IsNull_Number4 = 1 AND [Number4] IS NULL) OR ([Number4] = @Original_Number4)) AND ((@IsNull_Number5 = 1 AND [Number5] IS NULL) OR ([Number5] = @Original_Number5)) AND ((@IsNull_Number6 = 1 AND [Number6] IS NULL) OR ([Number6] = @Original_Number6)) AND ((@IsNull_Number7 = 1 AND [Number7] IS NULL) OR ([Number7] = @Original_Number7)));\r\nSELECT ID, id_khadamat, khadamatname, id_order, quantity1, price, sumprice, chk_1, Txtname2, Number4, Number5, Number6, Number7 FROM khadamat WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@id_khadamat", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_khadamat", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@khadamatname", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "khadamatname", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@id_order", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_order", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@quantity1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "quantity1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@price", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "price", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@sumprice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "sumprice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@chk_1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "chk_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Txtname2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Txtname2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number6", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number6", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number7", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number7", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_id_khadamat", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_khadamat", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_id_khadamat", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_khadamat", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_id_order", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_order", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_id_order", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_order", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_quantity1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "quantity1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_quantity1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "quantity1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_price", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "price", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_price", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "price", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sumprice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sumprice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sumprice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "sumprice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_chk_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "chk_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_chk_1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "chk_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Txtname2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Txtname2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Txtname2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Txtname2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number6", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number6", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number6", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number7", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number7", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number7", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlCommand_0[0].CommandText = "SELECT ID, id_khadamat, khadamatname, id_order, quantity1, price, sumprice, chk_1, Txtname2, Number4, Number5, Number6, Number7 FROM dbo.khadamat";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Update(n_hesabdataDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "khadamat");
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(n_hesabdataDataSet.khadamatDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Update, true)]
        public virtual int Update(int? id_khadamat, string khadamatname, int? id_order, int? quantity1, double? price, double? sumprice, bool? chk_1, string Txtname2, int? Number4, int? Number5, double? Number6, double? Number7, int Original_ID, int? Original_id_khadamat, int? Original_id_order, int? Original_quantity1, double? Original_price, double? Original_sumprice, bool? Original_chk_1, string Original_Txtname2, int? Original_Number4, int? Original_Number5, double? Original_Number6, double? Original_Number7)
        {
            return this.Update(id_khadamat, khadamatname, id_order, quantity1, price, sumprice, chk_1, Txtname2, Number4, Number5, Number6, Number7, Original_ID, Original_id_khadamat, Original_id_order, Original_quantity1, Original_price, Original_sumprice, Original_chk_1, Original_Txtname2, Original_Number4, Original_Number5, Original_Number6, Original_Number7, Original_ID);
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Update, true)]
        public virtual int Update(int? id_khadamat, string khadamatname, int? id_order, int? quantity1, double? price, double? sumprice, bool? chk_1, string Txtname2, int? Number4, int? Number5, double? Number6, double? Number7, int Original_ID, int? Original_id_khadamat, int? Original_id_order, int? Original_quantity1, double? Original_price, double? Original_sumprice, bool? Original_chk_1, string Original_Txtname2, int? Original_Number4, int? Original_Number5, double? Original_Number6, double? Original_Number7, int ID)
        {
            int num2;
            if (id_khadamat.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = id_khadamat.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
            }
            if (khadamatname == null)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = khadamatname;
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
            if (chk_1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = chk_1.Value;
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
            if (Original_id_khadamat.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = 0;
                this.Adapter.UpdateCommand.Parameters[14].Value = Original_id_khadamat.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = 1;
                this.Adapter.UpdateCommand.Parameters[14].Value = DBNull.Value;
            }
            if (Original_id_order.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x10].Value = Original_id_order.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (Original_quantity1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x12].Value = Original_quantity1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x12].Value = DBNull.Value;
            }
            if (Original_price.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = 0;
                this.Adapter.UpdateCommand.Parameters[20].Value = Original_price.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = 1;
                this.Adapter.UpdateCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Original_sumprice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x16].Value = Original_sumprice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x16].Value = DBNull.Value;
            }
            if (Original_chk_1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x18].Value = Original_chk_1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x18].Value = DBNull.Value;
            }
            if (Original_Txtname2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = Original_Txtname2;
            }
            if (Original_Number4.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = Original_Number4.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            if (Original_Number5.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[30].Value = Original_Number5.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[30].Value = DBNull.Value;
            }
            if (Original_Number6.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = Original_Number6.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = DBNull.Value;
            }
            if (Original_Number7.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = Original_Number7.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = DBNull.Value;
            }
            this.Adapter.UpdateCommand.Parameters[0x23].Value = ID;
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

