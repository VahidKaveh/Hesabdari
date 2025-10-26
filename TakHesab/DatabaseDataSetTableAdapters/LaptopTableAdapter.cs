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

    [DataObject(true), ToolboxItem(true), HelpKeyword("vs.data.TableAdapter"), DesignerCategory("code"), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
    public class LaptopTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public LaptopTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Delete, true), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Delete(int Original_ID, string Original_Namemodel, string Original_Text1, string Original_Text2, double? Original_Number1, bool? Original_Tick1, string Original_Text3, bool? Original_Tick2, string Original_ctmid, string Original_txt_11, int? Original_num_1, double? Original_num_2, double? Original_num_3)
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
            if (Original_Text1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 1;
                this.Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 0;
                this.Adapter.DeleteCommand.Parameters[4].Value = Original_Text1;
            }
            if (Original_Text2 == null)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_Text2;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Original_Text3 == null)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_Text3;
            }
            if (Original_Tick2.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[14].Value = Original_Tick2.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
            }
            if (Original_ctmid == null)
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = Original_ctmid;
            }
            if (Original_txt_11 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = Original_txt_11;
            }
            if (Original_num_1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[20].Value = Original_num_1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Original_num_2.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = Original_num_2.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = DBNull.Value;
            }
            if (Original_num_3.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = Original_num_3.Value;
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

        [DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Fill, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Fill(DatabaseDataSet.LaptopDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Select, true)]
        public virtual DatabaseDataSet.LaptopDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            DatabaseDataSet.LaptopDataTable dataTable = new DatabaseDataSet.LaptopDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DataObjectMethod(DataObjectMethodType.Insert, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Insert(string Namemodel, string Text1, string Text2, double? Number1, bool? Tick1, string Longtext1, string Text3, bool? Tick2, string ctmid, string txt_11, string txt_12, string txt_13, int? num_1, double? num_2, double? num_3)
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
            if (Text1 == null)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = Text1;
            }
            if (Text2 == null)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = Text2;
            }
            if (Number1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = Number1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Longtext1 == null)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = Longtext1;
            }
            if (Text3 == null)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = Text3;
            }
            if (Tick2.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[7].Value = Tick2.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
            }
            if (ctmid == null)
            {
                this.Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[8].Value = ctmid;
            }
            if (txt_11 == null)
            {
                this.Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[9].Value = txt_11;
            }
            if (txt_12 == null)
            {
                this.Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[10].Value = txt_12;
            }
            if (txt_13 == null)
            {
                this.Adapter.InsertCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[11].Value = txt_13;
            }
            if (num_1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[12].Value = num_1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[12].Value = DBNull.Value;
            }
            if (num_2.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[13].Value = num_2.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[13].Value = DBNull.Value;
            }
            if (num_3.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[14].Value = num_3.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[14].Value = DBNull.Value;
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
                DataSetTable = "Laptop",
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
                    },
                    { 
                        "Longtext1",
                        "Longtext1"
                    },
                    { 
                        "Text3",
                        "Text3"
                    },
                    { 
                        "Tick2",
                        "Tick2"
                    },
                    { 
                        "ctmid",
                        "ctmid"
                    },
                    { 
                        "txt_11",
                        "txt_11"
                    },
                    { 
                        "txt_12",
                        "txt_12"
                    },
                    { 
                        "txt_13",
                        "txt_13"
                    },
                    { 
                        "num_1",
                        "num_1"
                    },
                    { 
                        "num_2",
                        "num_2"
                    },
                    { 
                        "num_3",
                        "num_3"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[Laptop] WHERE (([ID] = @Original_ID) AND ((@IsNull_Namemodel = 1 AND [Namemodel] IS NULL) OR ([Namemodel] = @Original_Namemodel)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Text3 = 1 AND [Text3] IS NULL) OR ([Text3] = @Original_Text3)) AND ((@IsNull_Tick2 = 1 AND [Tick2] IS NULL) OR ([Tick2] = @Original_Tick2)) AND ((@IsNull_ctmid = 1 AND [ctmid] IS NULL) OR ([ctmid] = @Original_ctmid)) AND ((@IsNull_txt_11 = 1 AND [txt_11] IS NULL) OR ([txt_11] = @Original_txt_11)) AND ((@IsNull_num_1 = 1 AND [num_1] IS NULL) OR ([num_1] = @Original_num_1)) AND ((@IsNull_num_2 = 1 AND [num_2] IS NULL) OR ([num_2] = @Original_num_2)) AND ((@IsNull_num_3 = 1 AND [num_3] IS NULL) OR ([num_3] = @Original_num_3)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Namemodel", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Namemodel", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_ctmid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ctmid", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ctmid", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ctmid", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_txt_11", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "txt_11", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_txt_11", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_11", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_num_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_num_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_num_2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_num_2", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "num_2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_num_3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_num_3", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "num_3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[Laptop] ([Namemodel], [Text1], [Text2], [Number1], [Tick1], [Longtext1], [Text3], [Tick2], [ctmid], [txt_11], [txt_12], [txt_13], [num_1], [num_2], [num_3]) VALUES (@Namemodel, @Text1, @Text2, @Number1, @Tick1, @Longtext1, @Text3, @Tick2, @ctmid, @txt_11, @txt_12, @txt_13, @num_1, @num_2, @num_3);\r\nSELECT ID, Namemodel, Text1, Text2, Number1, Tick1, Longtext1, Text3, Tick2, ctmid, txt_11, txt_12, txt_13, num_1, num_2, num_3 FROM Laptop WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Namemodel", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Longtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Longtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@ctmid", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ctmid", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@txt_11", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_11", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@txt_12", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_12", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@txt_13", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_13", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@num_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@num_2", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "num_2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@num_3", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "num_3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[Laptop] SET [Namemodel] = @Namemodel, [Text1] = @Text1, [Text2] = @Text2, [Number1] = @Number1, [Tick1] = @Tick1, [Longtext1] = @Longtext1, [Text3] = @Text3, [Tick2] = @Tick2, [ctmid] = @ctmid, [txt_11] = @txt_11, [txt_12] = @txt_12, [txt_13] = @txt_13, [num_1] = @num_1, [num_2] = @num_2, [num_3] = @num_3 WHERE (([ID] = @Original_ID) AND ((@IsNull_Namemodel = 1 AND [Namemodel] IS NULL) OR ([Namemodel] = @Original_Namemodel)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Text3 = 1 AND [Text3] IS NULL) OR ([Text3] = @Original_Text3)) AND ((@IsNull_Tick2 = 1 AND [Tick2] IS NULL) OR ([Tick2] = @Original_Tick2)) AND ((@IsNull_ctmid = 1 AND [ctmid] IS NULL) OR ([ctmid] = @Original_ctmid)) AND ((@IsNull_txt_11 = 1 AND [txt_11] IS NULL) OR ([txt_11] = @Original_txt_11)) AND ((@IsNull_num_1 = 1 AND [num_1] IS NULL) OR ([num_1] = @Original_num_1)) AND ((@IsNull_num_2 = 1 AND [num_2] IS NULL) OR ([num_2] = @Original_num_2)) AND ((@IsNull_num_3 = 1 AND [num_3] IS NULL) OR ([num_3] = @Original_num_3)));\r\nSELECT ID, Namemodel, Text1, Text2, Number1, Tick1, Longtext1, Text3, Tick2, ctmid, txt_11, txt_12, txt_13, num_1, num_2, num_3 FROM Laptop WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Namemodel", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Longtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Longtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@ctmid", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ctmid", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@txt_11", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_11", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@txt_12", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_12", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@txt_13", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_13", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@num_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@num_2", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "num_2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@num_3", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "num_3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Namemodel", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Namemodel", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_ctmid", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ctmid", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ctmid", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "ctmid", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_txt_11", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "txt_11", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_txt_11", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "txt_11", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_num_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_num_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_num_2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_num_2", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "num_2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_num_3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "num_3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_num_3", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "num_3", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlCommand_0[0].CommandText = "SELECT ID, Namemodel, Text1, Text2, Number1, Tick1, Longtext1, Text3, Tick2, ctmid, txt_11, txt_12, txt_13, num_1, num_2, num_3 FROM dbo.Laptop";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DatabaseDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "Laptop");
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Update(DatabaseDataSet.LaptopDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Update, true), DebuggerNonUserCode]
        public virtual int Update(string Namemodel, string Text1, string Text2, double? Number1, bool? Tick1, string Longtext1, string Text3, bool? Tick2, string ctmid, string txt_11, string txt_12, string txt_13, int? num_1, double? num_2, double? num_3, int Original_ID, string Original_Namemodel, string Original_Text1, string Original_Text2, double? Original_Number1, bool? Original_Tick1, string Original_Text3, bool? Original_Tick2, string Original_ctmid, string Original_txt_11, int? Original_num_1, double? Original_num_2, double? Original_num_3)
        {
            return this.Update(Namemodel, Text1, Text2, Number1, Tick1, Longtext1, Text3, Tick2, ctmid, txt_11, txt_12, txt_13, num_1, num_2, num_3, Original_ID, Original_Namemodel, Original_Text1, Original_Text2, Original_Number1, Original_Tick1, Original_Text3, Original_Tick2, Original_ctmid, Original_txt_11, Original_num_1, Original_num_2, Original_num_3, Original_ID);
        }

        [DataObjectMethod(DataObjectMethodType.Update, true), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(string Namemodel, string Text1, string Text2, double? Number1, bool? Tick1, string Longtext1, string Text3, bool? Tick2, string ctmid, string txt_11, string txt_12, string txt_13, int? num_1, double? num_2, double? num_3, int Original_ID, string Original_Namemodel, string Original_Text1, string Original_Text2, double? Original_Number1, bool? Original_Tick1, string Original_Text3, bool? Original_Tick2, string Original_ctmid, string Original_txt_11, int? Original_num_1, double? Original_num_2, double? Original_num_3, int ID)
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
            if (Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = Text1;
            }
            if (Text2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = Text2;
            }
            if (Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Longtext1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = Longtext1;
            }
            if (Text3 == null)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = Text3;
            }
            if (Tick2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = Tick2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
            }
            if (ctmid == null)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = ctmid;
            }
            if (txt_11 == null)
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = txt_11;
            }
            if (txt_12 == null)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = txt_12;
            }
            if (txt_13 == null)
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = txt_13;
            }
            if (num_1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = num_1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = DBNull.Value;
            }
            if (num_2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = num_2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
            }
            if (num_3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = num_3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = DBNull.Value;
            }
            this.Adapter.UpdateCommand.Parameters[15].Value = Original_ID;
            if (Original_Namemodel == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x11].Value = Original_Namemodel;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x13].Value = Original_Text1;
            }
            if (Original_Text2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x15].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x15].Value = Original_Text2;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x17].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x17].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x19].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x19].Value = DBNull.Value;
            }
            if (Original_Text3 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = Original_Text3;
            }
            if (Original_Tick2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = Original_Tick2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = DBNull.Value;
            }
            if (Original_ctmid == null)
            {
                this.Adapter.UpdateCommand.Parameters[30].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[30].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = Original_ctmid;
            }
            if (Original_txt_11 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x20].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x21].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x20].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x21].Value = Original_txt_11;
            }
            if (Original_num_1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x22].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x23].Value = Original_num_1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x22].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x23].Value = DBNull.Value;
            }
            if (Original_num_2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x24].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x25].Value = Original_num_2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x24].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x25].Value = DBNull.Value;
            }
            if (Original_num_3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x26].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x27].Value = Original_num_3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x26].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x27].Value = DBNull.Value;
            }
            this.Adapter.UpdateCommand.Parameters[40].Value = ID;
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

