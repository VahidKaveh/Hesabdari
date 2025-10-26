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

    [Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), ToolboxItem(true), HelpKeyword("vs.data.TableAdapter"), DesignerCategory("code"), DataObject(true)]
    public class shfaktorTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public shfaktorTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Delete, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Delete(int Original_ID, int? Original_id_faktor, string Original_sh_faktor, string Original_ctm_name, int? Original_ctmid, string Original_Com_PDate, double? Original_Com_JPrice, int? Original_Number1, bool? Original_Tick1, bool? Original_Tick2, string Original_Text1, string Original_Text2, int? Original_Number3)
        {
            int num2;
            this.Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
            if (Original_id_faktor.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 0;
                this.Adapter.DeleteCommand.Parameters[2].Value = Original_id_faktor.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 1;
                this.Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Original_sh_faktor == null)
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 1;
                this.Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 0;
                this.Adapter.DeleteCommand.Parameters[4].Value = Original_sh_faktor;
            }
            if (Original_ctm_name == null)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_ctm_name;
            }
            if (Original_ctmid.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_ctmid.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Original_Com_PDate == null)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_Com_PDate;
            }
            if (Original_Com_JPrice.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_Com_JPrice.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[14].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (Original_Tick2.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = Original_Tick2.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = DBNull.Value;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[20].Value = Original_Text1;
            }
            if (Original_Text2 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = Original_Text2;
            }
            if (Original_Number3.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = Original_Number3.Value;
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

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Fill, true)]
        public virtual int Fill(n_hesabdataDataSet.shfaktorDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Select, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual n_hesabdataDataSet.shfaktorDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            n_hesabdataDataSet.shfaktorDataTable dataTable = new n_hesabdataDataSet.shfaktorDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Insert, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Insert(int? id_faktor, string sh_faktor, string ctm_name, int? ctmid, string Com_PDate, double? Com_JPrice, int? Number1, bool? Tick1, bool? Tick2, string Text1, string Richtext1, string Text2, int? Number3, string Richtext2)
        {
            int num2;
            if (id_faktor.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0].Value = id_faktor.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
            }
            if (sh_faktor == null)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = sh_faktor;
            }
            if (ctm_name == null)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = ctm_name;
            }
            if (ctmid.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = ctmid.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Com_PDate == null)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = Com_PDate;
            }
            if (Com_JPrice.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = Com_JPrice.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            if (Number1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = Number1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[7].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
            }
            if (Tick2.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[8].Value = Tick2.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Text1 == null)
            {
                this.Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[9].Value = Text1;
            }
            if (Richtext1 == null)
            {
                this.Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[10].Value = Richtext1;
            }
            if (Text2 == null)
            {
                this.Adapter.InsertCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[11].Value = Text2;
            }
            if (Number3.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[12].Value = Number3.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[12].Value = DBNull.Value;
            }
            if (Richtext2 == null)
            {
                this.Adapter.InsertCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[13].Value = Richtext2;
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
                DataSetTable = "shfaktor",
                ColumnMappings = { 
                    { 
                        "ID",
                        "ID"
                    },
                    { 
                        "id_faktor",
                        "id_faktor"
                    },
                    { 
                        "sh_faktor",
                        "sh_faktor"
                    },
                    { 
                        "ctm_name",
                        "ctm_name"
                    },
                    { 
                        "ctmid",
                        "ctmid"
                    },
                    { 
                        "Com_PDate",
                        "Com_PDate"
                    },
                    { 
                        "Com_JPrice",
                        "Com_JPrice"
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
                        "Text1",
                        "Text1"
                    },
                    { 
                        "Richtext1",
                        "Richtext1"
                    },
                    { 
                        "Text2",
                        "Text2"
                    },
                    { 
                        "Number3",
                        "Number3"
                    },
                    { 
                        "Richtext2",
                        "Richtext2"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[shfaktor] WHERE (([ID] = @Original_ID) AND ((@IsNull_id_faktor = 1 AND [id_faktor] IS NULL) OR ([id_faktor] = @Original_id_faktor)) AND ((@IsNull_sh_faktor = 1 AND [sh_faktor] IS NULL) OR ([sh_faktor] = @Original_sh_faktor)) AND ((@IsNull_ctm_name = 1 AND [ctm_name] IS NULL) OR ([ctm_name] = @Original_ctm_name)) AND ((@IsNull_ctmid = 1 AND [ctmid] IS NULL) OR ([ctmid] = @Original_ctmid)) AND ((@IsNull_Com_PDate = 1 AND [Com_PDate] IS NULL) OR ([Com_PDate] = @Original_Com_PDate)) AND ((@IsNull_Com_JPrice = 1 AND [Com_JPrice] IS NULL) OR ([Com_JPrice] = @Original_Com_JPrice)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Tick2 = 1 AND [Tick2] IS NULL) OR ([Tick2] = @Original_Tick2)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Number3 = 1 AND [Number3] IS NULL) OR ([Number3] = @Original_Number3)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_id_faktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_faktor", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_id_faktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_faktor", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_sh_faktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sh_faktor", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_sh_faktor", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sh_faktor", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_ctm_name", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ctm_name", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ctm_name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ctm_name", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_ctmid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ctmid", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ctmid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ctmid", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_PDate", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_PDate", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_PDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_PDate", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Com_JPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_JPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Com_JPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_JPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[shfaktor] ([id_faktor], [sh_faktor], [ctm_name], [ctmid], [Com_PDate], [Com_JPrice], [Number1], [Tick1], [Tick2], [Text1], [Richtext1], [Text2], [Number3], [Richtext2]) VALUES (@id_faktor, @sh_faktor, @ctm_name, @ctmid, @Com_PDate, @Com_JPrice, @Number1, @Tick1, @Tick2, @Text1, @Richtext1, @Text2, @Number3, @Richtext2);\r\nSELECT ID, id_faktor, sh_faktor, ctm_name, ctmid, Com_PDate, Com_JPrice, Number1, Tick1, Tick2, Text1, Richtext1, Text2, Number3, Richtext2 FROM shfaktor WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@id_faktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_faktor", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@sh_faktor", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sh_faktor", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@ctm_name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ctm_name", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@ctmid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ctmid", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_PDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_PDate", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Com_JPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_JPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Richtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Richtext2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[shfaktor] SET [id_faktor] = @id_faktor, [sh_faktor] = @sh_faktor, [ctm_name] = @ctm_name, [ctmid] = @ctmid, [Com_PDate] = @Com_PDate, [Com_JPrice] = @Com_JPrice, [Number1] = @Number1, [Tick1] = @Tick1, [Tick2] = @Tick2, [Text1] = @Text1, [Richtext1] = @Richtext1, [Text2] = @Text2, [Number3] = @Number3, [Richtext2] = @Richtext2 WHERE (([ID] = @Original_ID) AND ((@IsNull_id_faktor = 1 AND [id_faktor] IS NULL) OR ([id_faktor] = @Original_id_faktor)) AND ((@IsNull_sh_faktor = 1 AND [sh_faktor] IS NULL) OR ([sh_faktor] = @Original_sh_faktor)) AND ((@IsNull_ctm_name = 1 AND [ctm_name] IS NULL) OR ([ctm_name] = @Original_ctm_name)) AND ((@IsNull_ctmid = 1 AND [ctmid] IS NULL) OR ([ctmid] = @Original_ctmid)) AND ((@IsNull_Com_PDate = 1 AND [Com_PDate] IS NULL) OR ([Com_PDate] = @Original_Com_PDate)) AND ((@IsNull_Com_JPrice = 1 AND [Com_JPrice] IS NULL) OR ([Com_JPrice] = @Original_Com_JPrice)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Tick2 = 1 AND [Tick2] IS NULL) OR ([Tick2] = @Original_Tick2)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Number3 = 1 AND [Number3] IS NULL) OR ([Number3] = @Original_Number3)));\r\nSELECT ID, id_faktor, sh_faktor, ctm_name, ctmid, Com_PDate, Com_JPrice, Number1, Tick1, Tick2, Text1, Richtext1, Text2, Number3, Richtext2 FROM shfaktor WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@id_faktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_faktor", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@sh_faktor", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sh_faktor", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ctm_name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ctm_name", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ctmid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ctmid", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_PDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_PDate", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Com_JPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_JPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Richtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Richtext2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_id_faktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_faktor", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_id_faktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "id_faktor", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_sh_faktor", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "sh_faktor", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_sh_faktor", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "sh_faktor", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_ctm_name", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ctm_name", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ctm_name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ctm_name", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_ctmid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ctmid", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ctmid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ctmid", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_PDate", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_PDate", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_PDate", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Com_PDate", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Com_JPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Com_JPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Com_JPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Com_JPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlCommand_0[0].CommandText = "SELECT ID, id_faktor, sh_faktor, ctm_name, ctmid, Com_PDate, Com_JPrice, Number1, Tick1, Tick2, Text1, Richtext1, Text2, Number3, Richtext2 FROM dbo.shfaktor";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(n_hesabdataDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "shfaktor");
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Update(n_hesabdataDataSet.shfaktorDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Update, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(int? id_faktor, string sh_faktor, string ctm_name, int? ctmid, string Com_PDate, double? Com_JPrice, int? Number1, bool? Tick1, bool? Tick2, string Text1, string Richtext1, string Text2, int? Number3, string Richtext2, int Original_ID, int? Original_id_faktor, string Original_sh_faktor, string Original_ctm_name, int? Original_ctmid, string Original_Com_PDate, double? Original_Com_JPrice, int? Original_Number1, bool? Original_Tick1, bool? Original_Tick2, string Original_Text1, string Original_Text2, int? Original_Number3)
        {
            return this.Update(id_faktor, sh_faktor, ctm_name, ctmid, Com_PDate, Com_JPrice, Number1, Tick1, Tick2, Text1, Richtext1, Text2, Number3, Richtext2, Original_ID, Original_id_faktor, Original_sh_faktor, Original_ctm_name, Original_ctmid, Original_Com_PDate, Original_Com_JPrice, Original_Number1, Original_Tick1, Original_Tick2, Original_Text1, Original_Text2, Original_Number3, Original_ID);
        }

        [DataObjectMethod(DataObjectMethodType.Update, true), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(int? id_faktor, string sh_faktor, string ctm_name, int? ctmid, string Com_PDate, double? Com_JPrice, int? Number1, bool? Tick1, bool? Tick2, string Text1, string Richtext1, string Text2, int? Number3, string Richtext2, int Original_ID, int? Original_id_faktor, string Original_sh_faktor, string Original_ctm_name, int? Original_ctmid, string Original_Com_PDate, double? Original_Com_JPrice, int? Original_Number1, bool? Original_Tick1, bool? Original_Tick2, string Original_Text1, string Original_Text2, int? Original_Number3, int ID)
        {
            int num2;
            if (id_faktor.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = id_faktor.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
            }
            if (sh_faktor == null)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = sh_faktor;
            }
            if (ctm_name == null)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = ctm_name;
            }
            if (ctmid.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = ctmid.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Com_PDate == null)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = Com_PDate;
            }
            if (Com_JPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = Com_JPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            if (Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
            }
            if (Tick2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = Tick2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = Text1;
            }
            if (Richtext1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = Richtext1;
            }
            if (Text2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = Text2;
            }
            if (Number3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = Number3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = DBNull.Value;
            }
            if (Richtext2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = Richtext2;
            }
            this.Adapter.UpdateCommand.Parameters[14].Value = Original_ID;
            if (Original_id_faktor.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x10].Value = Original_id_faktor.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x10].Value = DBNull.Value;
            }
            if (Original_sh_faktor == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x12].Value = Original_sh_faktor;
            }
            if (Original_ctm_name == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = 1;
                this.Adapter.UpdateCommand.Parameters[20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = 0;
                this.Adapter.UpdateCommand.Parameters[20].Value = Original_ctm_name;
            }
            if (Original_ctmid.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x16].Value = Original_ctmid.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x16].Value = DBNull.Value;
            }
            if (Original_Com_PDate == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x18].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x18].Value = Original_Com_PDate;
            }
            if (Original_Com_JPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = Original_Com_JPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[30].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[30].Value = DBNull.Value;
            }
            if (Original_Tick2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = Original_Tick2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = DBNull.Value;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = Original_Text1;
            }
            if (Original_Text2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = Original_Text2;
            }
            if (Original_Number3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x26].Value = Original_Number3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x26].Value = DBNull.Value;
            }
            this.Adapter.UpdateCommand.Parameters[0x27].Value = ID;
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

