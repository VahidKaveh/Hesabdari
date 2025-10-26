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

    [DataObject(true), DesignerCategory("code"), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), HelpKeyword("vs.data.TableAdapter"), ToolboxItem(true)]
    public class ComponentTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public ComponentTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, true), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Delete(int Original_ID, string Original_Com_Name, int? Original_Com_Count, string Original_Com_Shop, string Original_Com_PDate, double? Original_Com_PPrice, double? Original_Com_SPrice, double? Original_ComPPrice_Sum, double? Original_ComSPrice_Sum, string Original_Barcode, int? Original_Number1, bool? Original_Tick1, string Original_Text1)
        {
            int num2;
            this.Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
            if (Original_Com_Name == null)
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 1;
                this.Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 0;
                this.Adapter.DeleteCommand.Parameters[2].Value = Original_Com_Name;
            }
            if (Original_Com_Count.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 0;
                this.Adapter.DeleteCommand.Parameters[4].Value = Original_Com_Count.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 1;
                this.Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Original_Com_Shop == null)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_Com_Shop;
            }
            if (Original_Com_PDate == null)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_Com_PDate;
            }
            if (Original_Com_PPrice.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_Com_PPrice.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Original_Com_SPrice.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_Com_SPrice.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
            }
            if (Original_ComPPrice_Sum.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[14].Value = Original_ComPPrice_Sum.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
            }
            if (Original_ComSPrice_Sum.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = Original_ComSPrice_Sum.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (Original_Barcode == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = Original_Barcode;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[20].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = DBNull.Value;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = Original_Text1;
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

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Fill, true), DebuggerNonUserCode]
        public virtual int Fill(DatabaseDataSet.ComponentDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Select, true)]
        public virtual DatabaseDataSet.ComponentDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            DatabaseDataSet.ComponentDataTable dataTable = new DatabaseDataSet.ComponentDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DataObjectMethod(DataObjectMethodType.Insert, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Insert(string Com_Name, int? Com_Count, string Com_Shop, string Com_PDate, double? Com_PPrice, double? Com_SPrice, double? ComPPrice_Sum, double? ComSPrice_Sum, string Barcode, int? Number1, bool? Tick1, string Text1, string Richtext1)
        {
            int num2;
            if (Com_Name == null)
            {
                this.Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0].Value = Com_Name;
            }
            if (Com_Count.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = Com_Count.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            if (Com_Shop == null)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = Com_Shop;
            }
            if (Com_PDate == null)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = Com_PDate;
            }
            if (Com_PPrice.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = Com_PPrice.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Com_SPrice.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = Com_SPrice.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            if (ComPPrice_Sum.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = ComPPrice_Sum.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
            }
            if (ComSPrice_Sum.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[7].Value = ComSPrice_Sum.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
            }
            if (Barcode == null)
            {
                this.Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[8].Value = Barcode;
            }
            if (Number1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[9].Value = Number1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[10].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Text1 == null)
            {
                this.Adapter.InsertCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[11].Value = Text1;
            }
            if (Richtext1 == null)
            {
                this.Adapter.InsertCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[12].Value = Richtext1;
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
                DataSetTable = "Component",
                ColumnMappings = { 
                    { 
                        "ID",
                        "ID"
                    },
                    { 
                        "Com_Name",
                        "Com_Name"
                    },
                    { 
                        "Com_Count",
                        "Com_Count"
                    },
                    { 
                        "Com_Shop",
                        "Com_Shop"
                    },
                    { 
                        "Com_PDate",
                        "Com_PDate"
                    },
                    { 
                        "Com_PPrice",
                        "Com_PPrice"
                    },
                    { 
                        "Com_SPrice",
                        "Com_SPrice"
                    },
                    { 
                        "ComPPrice_Sum",
                        "ComPPrice_Sum"
                    },
                    { 
                        "ComSPrice_Sum",
                        "ComSPrice_Sum"
                    },
                    { 
                        "Barcode",
                        "Barcode"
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
                    },
                    { 
                        "Richtext1",
                        "Richtext1"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[Component] WHERE (([ID] = @Original_ID) AND ((@IsNull_Com_Name = 1 AND [Com_Name] IS NULL) OR ([Com_Name] = @Original_Com_Name)) AND ((@IsNull_Com_Count = 1 AND [Com_Count] IS NULL) OR ([Com_Count] = @Original_Com_Count)) AND ((@IsNull_Com_Shop = 1 AND [Com_Shop] IS NULL) OR ([Com_Shop] = @Original_Com_Shop)) AND ((@IsNull_Com_PDate = 1 AND [Com_PDate] IS NULL) OR ([Com_PDate] = @Original_Com_PDate)) AND ((@IsNull_Com_PPrice = 1 AND [Com_PPrice] IS NULL) OR ([Com_PPrice] = @Original_Com_PPrice)) AND ((@IsNull_Com_SPrice = 1 AND [Com_SPrice] IS NULL) OR ([Com_SPrice] = @Original_Com_SPrice)) AND ((@IsNull_ComPPrice_Sum = 1 AND [ComPPrice_Sum] IS NULL) OR ([ComPPrice_Sum] = @Original_ComPPrice_Sum)) AND ((@IsNull_ComSPrice_Sum = 1 AND [ComSPrice_Sum] IS NULL) OR ([ComSPrice_Sum] = @Original_ComSPrice_Sum)) AND ((@IsNull_Barcode = 1 AND [Barcode] IS NULL) OR ([Barcode] = @Original_Barcode)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_Name", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Name", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_Name", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_Count", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Count", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_Count", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Count", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_Shop", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Shop", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_Shop", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_Shop", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_PDate", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_PDate", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_PDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_PDate", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_PPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_PPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_PPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_PPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_SPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_SPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_SPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_SPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_ComPPrice_Sum", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ComPPrice_Sum", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ComPPrice_Sum", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "ComPPrice_Sum", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_ComSPrice_Sum", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ComSPrice_Sum", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ComSPrice_Sum", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "ComSPrice_Sum", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Barcode", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Barcode", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Barcode", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Barcode", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[Component] ([Com_Name], [Com_Count], [Com_Shop], [Com_PDate], [Com_PPrice], [Com_SPrice], [ComPPrice_Sum], [ComSPrice_Sum], [Barcode], [Number1], [Tick1], [Text1], [Richtext1]) VALUES (@Com_Name, @Com_Count, @Com_Shop, @Com_PDate, @Com_PPrice, @Com_SPrice, @ComPPrice_Sum, @ComSPrice_Sum, @Barcode, @Number1, @Tick1, @Text1, @Richtext1);\r\nSELECT ID, Com_Name, Com_Count, Com_Shop, Com_PDate, Com_PPrice, Com_SPrice, ComPPrice_Sum, ComSPrice_Sum, Barcode, Number1, Tick1, Text1, Richtext1 FROM dbo.Component WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_Name", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_Count", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Count", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_Shop", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_Shop", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_PDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_PDate", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_PPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_PPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_SPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_SPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@ComPPrice_Sum", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "ComPPrice_Sum", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@ComSPrice_Sum", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "ComSPrice_Sum", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Barcode", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Barcode", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Richtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[Component] SET [Com_Name] = @Com_Name, [Com_Count] = @Com_Count, [Com_Shop] = @Com_Shop, [Com_PDate] = @Com_PDate, [Com_PPrice] = @Com_PPrice, [Com_SPrice] = @Com_SPrice, [ComPPrice_Sum] = @ComPPrice_Sum, [ComSPrice_Sum] = @ComSPrice_Sum, [Barcode] = @Barcode, [Number1] = @Number1, [Tick1] = @Tick1, [Text1] = @Text1, [Richtext1] = @Richtext1 WHERE (([ID] = @Original_ID) AND ((@IsNull_Com_Name = 1 AND [Com_Name] IS NULL) OR ([Com_Name] = @Original_Com_Name)) AND ((@IsNull_Com_Count = 1 AND [Com_Count] IS NULL) OR ([Com_Count] = @Original_Com_Count)) AND ((@IsNull_Com_Shop = 1 AND [Com_Shop] IS NULL) OR ([Com_Shop] = @Original_Com_Shop)) AND ((@IsNull_Com_PDate = 1 AND [Com_PDate] IS NULL) OR ([Com_PDate] = @Original_Com_PDate)) AND ((@IsNull_Com_PPrice = 1 AND [Com_PPrice] IS NULL) OR ([Com_PPrice] = @Original_Com_PPrice)) AND ((@IsNull_Com_SPrice = 1 AND [Com_SPrice] IS NULL) OR ([Com_SPrice] = @Original_Com_SPrice)) AND ((@IsNull_ComPPrice_Sum = 1 AND [ComPPrice_Sum] IS NULL) OR ([ComPPrice_Sum] = @Original_ComPPrice_Sum)) AND ((@IsNull_ComSPrice_Sum = 1 AND [ComSPrice_Sum] IS NULL) OR ([ComSPrice_Sum] = @Original_ComSPrice_Sum)) AND ((@IsNull_Barcode = 1 AND [Barcode] IS NULL) OR ([Barcode] = @Original_Barcode)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)));\r\nSELECT ID, Com_Name, Com_Count, Com_Shop, Com_PDate, Com_PPrice, Com_SPrice, ComPPrice_Sum, ComSPrice_Sum, Barcode, Number1, Tick1, Text1, Richtext1 FROM dbo.Component WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_Name", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_Count", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Count", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_Shop", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_Shop", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_PDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_PDate", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_PPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_PPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_SPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_SPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ComPPrice_Sum", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "ComPPrice_Sum", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ComSPrice_Sum", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "ComSPrice_Sum", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Barcode", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Barcode", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Richtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_Name", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Name", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_Name", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_Count", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Count", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_Count", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Count", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_Shop", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Shop", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_Shop", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_Shop", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_PDate", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_PDate", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_PDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_PDate", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_PPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_PPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_PPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_PPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_SPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_SPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_SPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_SPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_ComPPrice_Sum", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ComPPrice_Sum", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ComPPrice_Sum", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "ComPPrice_Sum", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_ComSPrice_Sum", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ComSPrice_Sum", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ComSPrice_Sum", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "ComSPrice_Sum", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Barcode", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Barcode", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Barcode", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Barcode", DataRowVersion.Original, false, null, "", "", ""));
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

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        private void method_2()
        {
            this.sqlCommand_0 = new SqlCommand[] { new SqlCommand() };
            this.sqlCommand_0[0].Connection = this.SqlConnection_0;
            this.sqlCommand_0[0].CommandText = "SELECT ID, Com_Name, Com_Count, Com_Shop, Com_PDate, Com_PPrice, Com_SPrice, ComPPrice_Sum, ComSPrice_Sum, Barcode, Number1, Tick1, Text1, Richtext1 FROM dbo.Component";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Update(DatabaseDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "Component");
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DatabaseDataSet.ComponentDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Update, true), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(string Com_Name, int? Com_Count, string Com_Shop, string Com_PDate, double? Com_PPrice, double? Com_SPrice, double? ComPPrice_Sum, double? ComSPrice_Sum, string Barcode, int? Number1, bool? Tick1, string Text1, string Richtext1, int Original_ID, string Original_Com_Name, int? Original_Com_Count, string Original_Com_Shop, string Original_Com_PDate, double? Original_Com_PPrice, double? Original_Com_SPrice, double? Original_ComPPrice_Sum, double? Original_ComSPrice_Sum, string Original_Barcode, int? Original_Number1, bool? Original_Tick1, string Original_Text1)
        {
            return this.Update(Com_Name, Com_Count, Com_Shop, Com_PDate, Com_PPrice, Com_SPrice, ComPPrice_Sum, ComSPrice_Sum, Barcode, Number1, Tick1, Text1, Richtext1, Original_ID, Original_Com_Name, Original_Com_Count, Original_Com_Shop, Original_Com_PDate, Original_Com_PPrice, Original_Com_SPrice, Original_ComPPrice_Sum, Original_ComSPrice_Sum, Original_Barcode, Original_Number1, Original_Tick1, Original_Text1, Original_ID);
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Update, true)]
        public virtual int Update(string Com_Name, int? Com_Count, string Com_Shop, string Com_PDate, double? Com_PPrice, double? Com_SPrice, double? ComPPrice_Sum, double? ComSPrice_Sum, string Barcode, int? Number1, bool? Tick1, string Text1, string Richtext1, int Original_ID, string Original_Com_Name, int? Original_Com_Count, string Original_Com_Shop, string Original_Com_PDate, double? Original_Com_PPrice, double? Original_Com_SPrice, double? Original_ComPPrice_Sum, double? Original_ComSPrice_Sum, string Original_Barcode, int? Original_Number1, bool? Original_Tick1, string Original_Text1, int ID)
        {
            int num2;
            if (Com_Name == null)
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = Com_Name;
            }
            if (Com_Count.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = Com_Count.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            if (Com_Shop == null)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = Com_Shop;
            }
            if (Com_PDate == null)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = Com_PDate;
            }
            if (Com_PPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = Com_PPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Com_SPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = Com_SPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            if (ComPPrice_Sum.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = ComPPrice_Sum.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            if (ComSPrice_Sum.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = ComSPrice_Sum.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
            }
            if (Barcode == null)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = Barcode;
            }
            if (Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = Text1;
            }
            if (Richtext1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = Richtext1;
            }
            this.Adapter.UpdateCommand.Parameters[13].Value = Original_ID;
            if (Original_Com_Name == null)
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = 1;
                this.Adapter.UpdateCommand.Parameters[15].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = 0;
                this.Adapter.UpdateCommand.Parameters[15].Value = Original_Com_Name;
            }
            if (Original_Com_Count.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x11].Value = Original_Com_Count.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x11].Value = DBNull.Value;
            }
            if (Original_Com_Shop == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x13].Value = Original_Com_Shop;
            }
            if (Original_Com_PDate == null)
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x15].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x15].Value = Original_Com_PDate;
            }
            if (Original_Com_PPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x17].Value = Original_Com_PPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x17].Value = DBNull.Value;
            }
            if (Original_Com_SPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x19].Value = Original_Com_SPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x19].Value = DBNull.Value;
            }
            if (Original_ComPPrice_Sum.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = Original_ComPPrice_Sum.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = DBNull.Value;
            }
            if (Original_ComSPrice_Sum.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = Original_ComSPrice_Sum.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = DBNull.Value;
            }
            if (Original_Barcode == null)
            {
                this.Adapter.UpdateCommand.Parameters[30].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[30].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = Original_Barcode;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x20].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x21].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x20].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x21].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x22].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x23].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x22].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x23].Value = DBNull.Value;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x24].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x25].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x24].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x25].Value = Original_Text1;
            }
            this.Adapter.UpdateCommand.Parameters[0x26].Value = ID;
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

