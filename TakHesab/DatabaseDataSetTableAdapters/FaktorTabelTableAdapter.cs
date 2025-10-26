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

    [DesignerCategory("code"), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), HelpKeyword("vs.data.TableAdapter"), ToolboxItem(true), DataObject(true)]
    public class FaktorTabelTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public FaktorTabelTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Delete(int Original_ID, int? Original_IDFaktor, int? Original_Radif, int? Original_Com_ID, string Original_ComName, int? Original_Com_Count, double? Original_Com_PPrice, double? Original_Com_TPPrice, double? Original_Com_SPrice, double? Original_Com_TSPrice, double? Original_FPrice, string Original_PaymentDate, string Original_SalesDate, string Original_IDFakalone, string Original_text1, string Original_Text2, int? Original_Number1, bool? Original_Tick1, bool? Original_Tick2, string Original_Text3)
        {
            int num2;
            this.Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
            if (Original_IDFaktor.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 0;
                this.Adapter.DeleteCommand.Parameters[2].Value = Original_IDFaktor.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 1;
                this.Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Original_Radif.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 0;
                this.Adapter.DeleteCommand.Parameters[4].Value = Original_Radif.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 1;
                this.Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Original_Com_ID.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_Com_ID.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Original_ComName == null)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_ComName;
            }
            if (Original_Com_Count.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_Com_Count.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Original_Com_PPrice.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_Com_PPrice.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
            }
            if (Original_Com_TPPrice.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[14].Value = Original_Com_TPPrice.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
            }
            if (Original_Com_SPrice.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = Original_Com_SPrice.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (Original_Com_TSPrice.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = Original_Com_TSPrice.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = DBNull.Value;
            }
            if (Original_FPrice.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[20].Value = Original_FPrice.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Original_PaymentDate == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = Original_PaymentDate;
            }
            if (Original_SalesDate == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = Original_SalesDate;
            }
            if (Original_IDFakalone == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = Original_IDFakalone;
            }
            if (Original_text1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x1b].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1b].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x1c].Value = Original_text1;
            }
            if (Original_Text2 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x1d].Value = 1;
                this.Adapter.DeleteCommand.Parameters[30].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1d].Value = 0;
                this.Adapter.DeleteCommand.Parameters[30].Value = Original_Text2;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x1f].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x20].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1f].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x20].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x21].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x22].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x21].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x22].Value = DBNull.Value;
            }
            if (Original_Tick2.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x23].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x24].Value = Original_Tick2.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x23].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x24].Value = DBNull.Value;
            }
            if (Original_Text3 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x25].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x26].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x25].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x26].Value = Original_Text3;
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

        [DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Fill, true), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Fill(DatabaseDataSet.FaktorTabelDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DataObjectMethod(DataObjectMethodType.Select, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual DatabaseDataSet.FaktorTabelDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            DatabaseDataSet.FaktorTabelDataTable dataTable = new DatabaseDataSet.FaktorTabelDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Insert, true), DebuggerNonUserCode]
        public virtual int Insert(int? IDFaktor, int? Radif, int? Com_ID, string ComName, int? Com_Count, double? Com_PPrice, double? Com_TPPrice, double? Com_SPrice, double? Com_TSPrice, double? FPrice, string PaymentDate, string SalesDate, string string_0, string text1, string Text2, int? Number1, bool? Tick1, bool? Tick2, string Richtext1, string Text3)
        {
            int num2;
            if (IDFaktor.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0].Value = IDFaktor.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
            }
            if (Radif.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = Radif.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            if (Com_ID.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = Com_ID.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            if (ComName == null)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = ComName;
            }
            if (Com_Count.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = Com_Count.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Com_PPrice.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = Com_PPrice.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            if (Com_TPPrice.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = Com_TPPrice.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Com_SPrice.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[7].Value = Com_SPrice.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
            }
            if (Com_TSPrice.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[8].Value = Com_TSPrice.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
            }
            if (FPrice.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[9].Value = FPrice.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
            }
            if (PaymentDate == null)
            {
                this.Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[10].Value = PaymentDate;
            }
            if (SalesDate == null)
            {
                this.Adapter.InsertCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[11].Value = SalesDate;
            }
            if (string_0 == null)
            {
                this.Adapter.InsertCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[12].Value = string_0;
            }
            if (text1 == null)
            {
                this.Adapter.InsertCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[13].Value = text1;
            }
            if (Text2 == null)
            {
                this.Adapter.InsertCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[14].Value = Text2;
            }
            if (Number1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[15].Value = Number1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[15].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x10].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (Tick2.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x11].Value = Tick2.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x11].Value = DBNull.Value;
            }
            if (Richtext1 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x12].Value = Richtext1;
            }
            if (Text3 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x13].Value = Text3;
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
                DataSetTable = "FaktorTabel",
                ColumnMappings = { 
                    { 
                        "ID",
                        "ID"
                    },
                    { 
                        "IDFaktor",
                        "IDFaktor"
                    },
                    { 
                        "Radif",
                        "Radif"
                    },
                    { 
                        "Com_ID",
                        "Com_ID"
                    },
                    { 
                        "ComName",
                        "ComName"
                    },
                    { 
                        "Com_Count",
                        "Com_Count"
                    },
                    { 
                        "Com_PPrice",
                        "Com_PPrice"
                    },
                    { 
                        "Com_TPPrice",
                        "Com_TPPrice"
                    },
                    { 
                        "Com_SPrice",
                        "Com_SPrice"
                    },
                    { 
                        "Com_TSPrice",
                        "Com_TSPrice"
                    },
                    { 
                        "FPrice",
                        "FPrice"
                    },
                    { 
                        "PaymentDate",
                        "PaymentDate"
                    },
                    { 
                        "SalesDate",
                        "SalesDate"
                    },
                    { 
                        "IDFakalone",
                        "IDFakalone"
                    },
                    { 
                        "text1",
                        "text1"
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
                    },
                    { 
                        "Tick2",
                        "Tick2"
                    },
                    { 
                        "Richtext1",
                        "Richtext1"
                    },
                    { 
                        "Text3",
                        "Text3"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[FaktorTabel] WHERE (([ID] = @Original_ID) AND ((@IsNull_IDFaktor = 1 AND [IDFaktor] IS NULL) OR ([IDFaktor] = @Original_IDFaktor)) AND ((@IsNull_Radif = 1 AND [Radif] IS NULL) OR ([Radif] = @Original_Radif)) AND ((@IsNull_Com_ID = 1 AND [Com_ID] IS NULL) OR ([Com_ID] = @Original_Com_ID)) AND ((@IsNull_ComName = 1 AND [ComName] IS NULL) OR ([ComName] = @Original_ComName)) AND ((@IsNull_Com_Count = 1 AND [Com_Count] IS NULL) OR ([Com_Count] = @Original_Com_Count)) AND ((@IsNull_Com_PPrice = 1 AND [Com_PPrice] IS NULL) OR ([Com_PPrice] = @Original_Com_PPrice)) AND ((@IsNull_Com_TPPrice = 1 AND [Com_TPPrice] IS NULL) OR ([Com_TPPrice] = @Original_Com_TPPrice)) AND ((@IsNull_Com_SPrice = 1 AND [Com_SPrice] IS NULL) OR ([Com_SPrice] = @Original_Com_SPrice)) AND ((@IsNull_Com_TSPrice = 1 AND [Com_TSPrice] IS NULL) OR ([Com_TSPrice] = @Original_Com_TSPrice)) AND ((@IsNull_FPrice = 1 AND [FPrice] IS NULL) OR ([FPrice] = @Original_FPrice)) AND ((@IsNull_PaymentDate = 1 AND [PaymentDate] IS NULL) OR ([PaymentDate] = @Original_PaymentDate)) AND ((@IsNull_SalesDate = 1 AND [SalesDate] IS NULL) OR ([SalesDate] = @Original_SalesDate)) AND ((@IsNull_IDFakalone = 1 AND [IDFakalone] IS NULL) OR ([IDFakalone] = @Original_IDFakalone)) AND ((@IsNull_text1 = 1 AND [text1] IS NULL) OR ([text1] = @Original_text1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Tick2 = 1 AND [Tick2] IS NULL) OR ([Tick2] = @Original_Tick2)) AND ((@IsNull_Text3 = 1 AND [Text3] IS NULL) OR ([Text3] = @Original_Text3)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_IDFaktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "IDFaktor", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_IDFaktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "IDFaktor", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Radif", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Radif", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Radif", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Radif", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_ComName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ComName", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ComName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ComName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_Count", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Count", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_Count", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Count", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_PPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_PPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_PPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_PPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_TPPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_TPPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_TPPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_TPPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_SPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_SPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_SPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_SPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_TSPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_TSPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_TSPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_TSPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_FPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "FPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_FPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "FPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_PaymentDate", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "PaymentDate", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_PaymentDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "PaymentDate", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_SalesDate", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "SalesDate", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_SalesDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "SalesDate", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_IDFakalone", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "IDFakalone", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_IDFakalone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "IDFakalone", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[FaktorTabel] ([IDFaktor], [Radif], [Com_ID], [ComName], [Com_Count], [Com_PPrice], [Com_TPPrice], [Com_SPrice], [Com_TSPrice], [FPrice], [PaymentDate], [SalesDate], [IDFakalone], [text1], [Text2], [Number1], [Tick1], [Tick2], [Richtext1], [Text3]) VALUES (@IDFaktor, @Radif, @Com_ID, @ComName, @Com_Count, @Com_PPrice, @Com_TPPrice, @Com_SPrice, @Com_TSPrice, @FPrice, @PaymentDate, @SalesDate, @IDFakalone, @text1, @Text2, @Number1, @Tick1, @Tick2, @Richtext1, @Text3);\r\nSELECT ID, IDFaktor, Radif, Com_ID, ComName, Com_Count, Com_PPrice, Com_TPPrice, Com_SPrice, Com_TSPrice, FPrice, PaymentDate, SalesDate, IDFakalone, text1, Text2, Number1, Tick1, Tick2, Richtext1, Text3 FROM dbo.FaktorTabel WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@IDFaktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "IDFaktor", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Radif", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Radif", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@ComName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ComName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_Count", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Count", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_PPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_PPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_TPPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_TPPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_SPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_SPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_TSPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_TSPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@FPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "FPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@PaymentDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "PaymentDate", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@SalesDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "SalesDate", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@IDFakalone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "IDFakalone", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Richtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[FaktorTabel] SET [IDFaktor] = @IDFaktor, [Radif] = @Radif, [Com_ID] = @Com_ID, [ComName] = @ComName, [Com_Count] = @Com_Count, [Com_PPrice] = @Com_PPrice, [Com_TPPrice] = @Com_TPPrice, [Com_SPrice] = @Com_SPrice, [Com_TSPrice] = @Com_TSPrice, [FPrice] = @FPrice, [PaymentDate] = @PaymentDate, [SalesDate] = @SalesDate, [IDFakalone] = @IDFakalone, [text1] = @text1, [Text2] = @Text2, [Number1] = @Number1, [Tick1] = @Tick1, [Tick2] = @Tick2, [Richtext1] = @Richtext1, [Text3] = @Text3 WHERE (([ID] = @Original_ID) AND ((@IsNull_IDFaktor = 1 AND [IDFaktor] IS NULL) OR ([IDFaktor] = @Original_IDFaktor)) AND ((@IsNull_Radif = 1 AND [Radif] IS NULL) OR ([Radif] = @Original_Radif)) AND ((@IsNull_Com_ID = 1 AND [Com_ID] IS NULL) OR ([Com_ID] = @Original_Com_ID)) AND ((@IsNull_ComName = 1 AND [ComName] IS NULL) OR ([ComName] = @Original_ComName)) AND ((@IsNull_Com_Count = 1 AND [Com_Count] IS NULL) OR ([Com_Count] = @Original_Com_Count)) AND ((@IsNull_Com_PPrice = 1 AND [Com_PPrice] IS NULL) OR ([Com_PPrice] = @Original_Com_PPrice)) AND ((@IsNull_Com_TPPrice = 1 AND [Com_TPPrice] IS NULL) OR ([Com_TPPrice] = @Original_Com_TPPrice)) AND ((@IsNull_Com_SPrice = 1 AND [Com_SPrice] IS NULL) OR ([Com_SPrice] = @Original_Com_SPrice)) AND ((@IsNull_Com_TSPrice = 1 AND [Com_TSPrice] IS NULL) OR ([Com_TSPrice] = @Original_Com_TSPrice)) AND ((@IsNull_FPrice = 1 AND [FPrice] IS NULL) OR ([FPrice] = @Original_FPrice)) AND ((@IsNull_PaymentDate = 1 AND [PaymentDate] IS NULL) OR ([PaymentDate] = @Original_PaymentDate)) AND ((@IsNull_SalesDate = 1 AND [SalesDate] IS NULL) OR ([SalesDate] = @Original_SalesDate)) AND ((@IsNull_IDFakalone = 1 AND [IDFakalone] IS NULL) OR ([IDFakalone] = @Original_IDFakalone)) AND ((@IsNull_text1 = 1 AND [text1] IS NULL) OR ([text1] = @Original_text1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Tick2 = 1 AND [Tick2] IS NULL) OR ([Tick2] = @Original_Tick2)) AND ((@IsNull_Text3 = 1 AND [Text3] IS NULL) OR ([Text3] = @Original_Text3)));\r\nSELECT ID, IDFaktor, Radif, Com_ID, ComName, Com_Count, Com_PPrice, Com_TPPrice, Com_SPrice, Com_TSPrice, FPrice, PaymentDate, SalesDate, IDFakalone, text1, Text2, Number1, Tick1, Tick2, Richtext1, Text3 FROM dbo.FaktorTabel WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IDFaktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "IDFaktor", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Radif", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Radif", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ComName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ComName", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_Count", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Count", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_PPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_PPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_TPPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_TPPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_SPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_SPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_TSPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_TSPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@FPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "FPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@PaymentDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "PaymentDate", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@SalesDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "SalesDate", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IDFakalone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "IDFakalone", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Richtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_IDFaktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "IDFaktor", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_IDFaktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "IDFaktor", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Radif", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Radif", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Radif", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Radif", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_ComName", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ComName", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ComName", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ComName", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_Count", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Count", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_Count", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_Count", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_PPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_PPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_PPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_PPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_TPPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_TPPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_TPPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_TPPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_SPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_SPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_SPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_SPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_TSPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_TSPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_TSPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_TSPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_FPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "FPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_FPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "FPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_PaymentDate", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "PaymentDate", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_PaymentDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "PaymentDate", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_SalesDate", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "SalesDate", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_SalesDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "SalesDate", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_IDFakalone", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "IDFakalone", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_IDFakalone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "IDFakalone", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlCommand_0 = new SqlCommand[] { new SqlCommand() };
            this.sqlCommand_0[0].Connection = this.SqlConnection_0;
            this.sqlCommand_0[0].CommandText = "SELECT ID, IDFaktor, Radif, Com_ID, ComName, Com_Count, Com_PPrice, Com_TPPrice, Com_SPrice, Com_TSPrice, FPrice, PaymentDate, SalesDate, IDFakalone, text1, Text2, Number1, Tick1, Tick2, Richtext1, Text3 FROM dbo.FaktorTabel";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(DatabaseDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "FaktorTabel");
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(DatabaseDataSet.FaktorTabelDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Update, true), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(int? IDFaktor, int? Radif, int? Com_ID, string ComName, int? Com_Count, double? Com_PPrice, double? Com_TPPrice, double? Com_SPrice, double? Com_TSPrice, double? FPrice, string PaymentDate, string SalesDate, string string_0, string text1, string Text2, int? Number1, bool? Tick1, bool? Tick2, string Richtext1, string Text3, int Original_ID, int? Original_IDFaktor, int? Original_Radif, int? Original_Com_ID, string Original_ComName, int? Original_Com_Count, double? Original_Com_PPrice, double? Original_Com_TPPrice, double? Original_Com_SPrice, double? Original_Com_TSPrice, double? Original_FPrice, string Original_PaymentDate, string Original_SalesDate, string Original_IDFakalone, string Original_text1, string Original_Text2, int? Original_Number1, bool? Original_Tick1, bool? Original_Tick2, string Original_Text3)
        {
            return this.Update(IDFaktor, Radif, Com_ID, ComName, Com_Count, Com_PPrice, Com_TPPrice, Com_SPrice, Com_TSPrice, FPrice, PaymentDate, SalesDate, string_0, text1, Text2, Number1, Tick1, Tick2, Richtext1, Text3, Original_ID, Original_IDFaktor, Original_Radif, Original_Com_ID, Original_ComName, Original_Com_Count, Original_Com_PPrice, Original_Com_TPPrice, Original_Com_SPrice, Original_Com_TSPrice, Original_FPrice, Original_PaymentDate, Original_SalesDate, Original_IDFakalone, Original_text1, Original_Text2, Original_Number1, Original_Tick1, Original_Tick2, Original_Text3, Original_ID);
        }

        [DataObjectMethod(DataObjectMethodType.Update, true), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(int? IDFaktor, int? Radif, int? Com_ID, string ComName, int? Com_Count, double? Com_PPrice, double? Com_TPPrice, double? Com_SPrice, double? Com_TSPrice, double? FPrice, string PaymentDate, string SalesDate, string string_0, string text1, string Text2, int? Number1, bool? Tick1, bool? Tick2, string Richtext1, string Text3, int Original_ID, int? Original_IDFaktor, int? Original_Radif, int? Original_Com_ID, string Original_ComName, int? Original_Com_Count, double? Original_Com_PPrice, double? Original_Com_TPPrice, double? Original_Com_SPrice, double? Original_Com_TSPrice, double? Original_FPrice, string Original_PaymentDate, string Original_SalesDate, string Original_IDFakalone, string Original_text1, string Original_Text2, int? Original_Number1, bool? Original_Tick1, bool? Original_Tick2, string Original_Text3, int ID)
        {
            int num2;
            if (IDFaktor.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = IDFaktor.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
            }
            if (Radif.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = Radif.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            if (Com_ID.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = Com_ID.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            if (ComName == null)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = ComName;
            }
            if (Com_Count.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = Com_Count.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Com_PPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = Com_PPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            if (Com_TPPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = Com_TPPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Com_SPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = Com_SPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
            }
            if (Com_TSPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = Com_TSPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
            }
            if (FPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = FPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            if (PaymentDate == null)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = PaymentDate;
            }
            if (SalesDate == null)
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = SalesDate;
            }
            if (string_0 == null)
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = string_0;
            }
            if (text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = text1;
            }
            if (Text2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = Text2;
            }
            if (Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (Tick2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = Tick2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = DBNull.Value;
            }
            if (Richtext1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = Richtext1;
            }
            if (Text3 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = Text3;
            }
            this.Adapter.UpdateCommand.Parameters[20].Value = Original_ID;
            if (Original_IDFaktor.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x16].Value = Original_IDFaktor.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x16].Value = DBNull.Value;
            }
            if (Original_Radif.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x18].Value = Original_Radif.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x18].Value = DBNull.Value;
            }
            if (Original_Com_ID.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = Original_Com_ID.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            if (Original_ComName == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = Original_ComName;
            }
            if (Original_Com_Count.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[30].Value = Original_Com_Count.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[30].Value = DBNull.Value;
            }
            if (Original_Com_PPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = Original_Com_PPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = DBNull.Value;
            }
            if (Original_Com_TPPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = Original_Com_TPPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = DBNull.Value;
            }
            if (Original_Com_SPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = Original_Com_SPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = DBNull.Value;
            }
            if (Original_Com_TSPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x26].Value = Original_Com_TSPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x26].Value = DBNull.Value;
            }
            if (Original_FPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x27].Value = 0;
                this.Adapter.UpdateCommand.Parameters[40].Value = Original_FPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x27].Value = 1;
                this.Adapter.UpdateCommand.Parameters[40].Value = DBNull.Value;
            }
            if (Original_PaymentDate == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x29].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x29].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2a].Value = Original_PaymentDate;
            }
            if (Original_SalesDate == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2c].Value = Original_SalesDate;
            }
            if (Original_IDFakalone == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2e].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2e].Value = Original_IDFakalone;
            }
            if (Original_text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x30].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x30].Value = Original_text1;
            }
            if (Original_Text2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x31].Value = 1;
                this.Adapter.UpdateCommand.Parameters[50].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x31].Value = 0;
                this.Adapter.UpdateCommand.Parameters[50].Value = Original_Text2;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x33].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x34].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x33].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x34].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x35].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x36].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x35].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x36].Value = DBNull.Value;
            }
            if (Original_Tick2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x37].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x38].Value = Original_Tick2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x37].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x38].Value = DBNull.Value;
            }
            if (Original_Text3 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x39].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x3a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x39].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x3a].Value = Original_Text3;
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

