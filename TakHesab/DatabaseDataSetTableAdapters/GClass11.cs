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

    [DesignerCategory("code"), ToolboxItem(true), HelpKeyword("vs.data.TableAdapter"), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), DataObject(true)]
    public class GClass11 : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public GClass11()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, true), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Delete(int Original_ID, int? Original_Number1, int? Original_Number2, double? Original_Number3, double? Original_Number4, int? Original_Number5, string Original_Text1, string Original_Text2, string Original_Text3, string Original_Text4, string Original_Text5, string Original_Text6, string Original_Text7, string Original_Text8, string Original_Text9, string Original_Text10, string Original_Text11, string Original_Text12, bool? Original_Tick1, bool? Original_Tick2, bool? Original_Tick3, bool? Original_Tick4, bool? Original_Tick5)
        {
            int num2;
            this.Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
            if (Original_Number1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 0;
                this.Adapter.DeleteCommand.Parameters[2].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 1;
                this.Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Original_Number2.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 0;
                this.Adapter.DeleteCommand.Parameters[4].Value = Original_Number2.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 1;
                this.Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Original_Number3.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_Number3.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Original_Number4.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_Number4.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Original_Number5.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_Number5.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_Text1;
            }
            if (Original_Text2 == null)
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[14].Value = Original_Text2;
            }
            if (Original_Text3 == null)
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = Original_Text3;
            }
            if (Original_Text4 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = Original_Text4;
            }
            if (Original_Text5 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[20].Value = Original_Text5;
            }
            if (Original_Text6 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = Original_Text6;
            }
            if (Original_Text7 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = Original_Text7;
            }
            if (Original_Text8 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = Original_Text8;
            }
            if (Original_Text9 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x1b].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1b].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x1c].Value = Original_Text9;
            }
            if (Original_Text10 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x1d].Value = 1;
                this.Adapter.DeleteCommand.Parameters[30].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1d].Value = 0;
                this.Adapter.DeleteCommand.Parameters[30].Value = Original_Text10;
            }
            if (Original_Text11 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x1f].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1f].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x20].Value = Original_Text11;
            }
            if (Original_Text12 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x21].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x22].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x21].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x22].Value = Original_Text12;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x23].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x24].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x23].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x24].Value = DBNull.Value;
            }
            if (Original_Tick2.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x25].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x26].Value = Original_Tick2.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x25].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x26].Value = DBNull.Value;
            }
            if (Original_Tick3.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x27].Value = 0;
                this.Adapter.DeleteCommand.Parameters[40].Value = Original_Tick3.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x27].Value = 1;
                this.Adapter.DeleteCommand.Parameters[40].Value = DBNull.Value;
            }
            if (Original_Tick4.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x29].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x2a].Value = Original_Tick4.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x29].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x2a].Value = DBNull.Value;
            }
            if (Original_Tick5.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x2b].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x2c].Value = Original_Tick5.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x2b].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x2c].Value = DBNull.Value;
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

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Fill, true), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Fill(DatabaseDataSet.ZTabel4DataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DataObjectMethod(DataObjectMethodType.Select, true), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual DatabaseDataSet.ZTabel4DataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            DatabaseDataSet.ZTabel4DataTable dataTable = new DatabaseDataSet.ZTabel4DataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DataObjectMethod(DataObjectMethodType.Insert, true), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Insert(int? Number1, int? Number2, double? Number3, double? Number4, int? Number5, string Text1, string Text2, string Text3, string Text4, string Text5, string Text6, string Text7, string Text8, string Text9, string Text10, string Text11, string Text12, bool? Tick1, bool? Tick2, bool? Tick3, bool? Tick4, bool? Tick5, string Longtext1, string Longtext2, string Longtext3, string LongText4)
        {
            int num2;
            if (Number1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0].Value = Number1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
            }
            if (Number2.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = Number2.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            if (Number3.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = Number3.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Number4.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = Number4.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Number5.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = Number5.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Text1 == null)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = Text1;
            }
            if (Text2 == null)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = Text2;
            }
            if (Text3 == null)
            {
                this.Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[7].Value = Text3;
            }
            if (Text4 == null)
            {
                this.Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[8].Value = Text4;
            }
            if (Text5 == null)
            {
                this.Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[9].Value = Text5;
            }
            if (Text6 == null)
            {
                this.Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[10].Value = Text6;
            }
            if (Text7 == null)
            {
                this.Adapter.InsertCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[11].Value = Text7;
            }
            if (Text8 == null)
            {
                this.Adapter.InsertCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[12].Value = Text8;
            }
            if (Text9 == null)
            {
                this.Adapter.InsertCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[13].Value = Text9;
            }
            if (Text10 == null)
            {
                this.Adapter.InsertCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[14].Value = Text10;
            }
            if (Text11 == null)
            {
                this.Adapter.InsertCommand.Parameters[15].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[15].Value = Text11;
            }
            if (Text12 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x10].Value = Text12;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x11].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x11].Value = DBNull.Value;
            }
            if (Tick2.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x12].Value = Tick2.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x12].Value = DBNull.Value;
            }
            if (Tick3.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x13].Value = Tick3.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x13].Value = DBNull.Value;
            }
            if (Tick4.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[20].Value = Tick4.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Tick5.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x15].Value = Tick5.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x15].Value = DBNull.Value;
            }
            if (Longtext1 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x16].Value = Longtext1;
            }
            if (Longtext2 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x17].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x17].Value = Longtext2;
            }
            if (Longtext3 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x18].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x18].Value = Longtext3;
            }
            if (LongText4 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x19].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x19].Value = LongText4;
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
                DataSetTable = "ZTabel4",
                ColumnMappings = { 
                    { 
                        "ID",
                        "ID"
                    },
                    { 
                        "Number1",
                        "Number1"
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
                        "Number4",
                        "Number4"
                    },
                    { 
                        "Number5",
                        "Number5"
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
                        "Text3",
                        "Text3"
                    },
                    { 
                        "Text4",
                        "Text4"
                    },
                    { 
                        "Text5",
                        "Text5"
                    },
                    { 
                        "Text6",
                        "Text6"
                    },
                    { 
                        "Text7",
                        "Text7"
                    },
                    { 
                        "Text8",
                        "Text8"
                    },
                    { 
                        "Text9",
                        "Text9"
                    },
                    { 
                        "Text10",
                        "Text10"
                    },
                    { 
                        "Text11",
                        "Text11"
                    },
                    { 
                        "Text12",
                        "Text12"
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
                        "Tick3",
                        "Tick3"
                    },
                    { 
                        "Tick4",
                        "Tick4"
                    },
                    { 
                        "Tick5",
                        "Tick5"
                    },
                    { 
                        "Longtext1",
                        "Longtext1"
                    },
                    { 
                        "Longtext2",
                        "Longtext2"
                    },
                    { 
                        "Longtext3",
                        "Longtext3"
                    },
                    { 
                        "LongText4",
                        "LongText4"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[ZTabel4] WHERE (([ID] = @Original_ID) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Number2 = 1 AND [Number2] IS NULL) OR ([Number2] = @Original_Number2)) AND ((@IsNull_Number3 = 1 AND [Number3] IS NULL) OR ([Number3] = @Original_Number3)) AND ((@IsNull_Number4 = 1 AND [Number4] IS NULL) OR ([Number4] = @Original_Number4)) AND ((@IsNull_Number5 = 1 AND [Number5] IS NULL) OR ([Number5] = @Original_Number5)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Text3 = 1 AND [Text3] IS NULL) OR ([Text3] = @Original_Text3)) AND ((@IsNull_Text4 = 1 AND [Text4] IS NULL) OR ([Text4] = @Original_Text4)) AND ((@IsNull_Text5 = 1 AND [Text5] IS NULL) OR ([Text5] = @Original_Text5)) AND ((@IsNull_Text6 = 1 AND [Text6] IS NULL) OR ([Text6] = @Original_Text6)) AND ((@IsNull_Text7 = 1 AND [Text7] IS NULL) OR ([Text7] = @Original_Text7)) AND ((@IsNull_Text8 = 1 AND [Text8] IS NULL) OR ([Text8] = @Original_Text8)) AND ((@IsNull_Text9 = 1 AND [Text9] IS NULL) OR ([Text9] = @Original_Text9)) AND ((@IsNull_Text10 = 1 AND [Text10] IS NULL) OR ([Text10] = @Original_Text10)) AND ((@IsNull_Text11 = 1 AND [Text11] IS NULL) OR ([Text11] = @Original_Text11)) AND ((@IsNull_Text12 = 1 AND [Text12] IS NULL) OR ([Text12] = @Original_Text12)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Tick2 = 1 AND [Tick2] IS NULL) OR ([Tick2] = @Original_Tick2)) AND ((@IsNull_Tick3 = 1 AND [Tick3] IS NULL) OR ([Tick3] = @Original_Tick3)) AND ((@IsNull_Tick4 = 1 AND [Tick4] IS NULL) OR ([Tick4] = @Original_Tick4)) AND ((@IsNull_Tick5 = 1 AND [Tick5] IS NULL) OR ([Tick5] = @Original_Tick5)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number3", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number4", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text4", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text4", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text4", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text5", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text5", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text5", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text6", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text6", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text6", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text7", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text7", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text7", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text8", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text8", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text8", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text8", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text9", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text9", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text9", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text9", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text10", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text10", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text10", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text10", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text11", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text11", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text11", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text11", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text12", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text12", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text12", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text12", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick3", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick4", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick4", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick4", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick5", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick5", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick5", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[ZTabel4] ([Number1], [Number2], [Number3], [Number4], [Number5], [Text1], [Text2], [Text3], [Text4], [Text5], [Text6], [Text7], [Text8], [Text9], [Text10], [Text11], [Text12], [Tick1], [Tick2], [Tick3], [Tick4], [Tick5], [Longtext1], [Longtext2], [Longtext3], [LongText4]) VALUES (@Number1, @Number2, @Number3, @Number4, @Number5, @Text1, @Text2, @Text3, @Text4, @Text5, @Text6, @Text7, @Text8, @Text9, @Text10, @Text11, @Text12, @Tick1, @Tick2, @Tick3, @Tick4, @Tick5, @Longtext1, @Longtext2, @Longtext3, @LongText4);\r\nSELECT ID, Number1, Number2, Number3, Number4, Number5, Text1, Text2, Text3, Text4, Text5, Text6, Text7, Text8, Text9, Text10, Text11, Text12, Tick1, Tick2, Tick3, Tick4, Tick5, Longtext1, Longtext2, Longtext3, LongText4 FROM dbo.ZTabel4 WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number3", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number4", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text4", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text5", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text6", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text6", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text7", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text7", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text8", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text8", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text9", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text9", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text10", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text10", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text11", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text11", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text12", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text12", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick3", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick4", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick5", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Longtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Longtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Longtext2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Longtext2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Longtext3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Longtext3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@LongText4", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "LongText4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[ZTabel4] SET [Number1] = @Number1, [Number2] = @Number2, [Number3] = @Number3, [Number4] = @Number4, [Number5] = @Number5, [Text1] = @Text1, [Text2] = @Text2, [Text3] = @Text3, [Text4] = @Text4, [Text5] = @Text5, [Text6] = @Text6, [Text7] = @Text7, [Text8] = @Text8, [Text9] = @Text9, [Text10] = @Text10, [Text11] = @Text11, [Text12] = @Text12, [Tick1] = @Tick1, [Tick2] = @Tick2, [Tick3] = @Tick3, [Tick4] = @Tick4, [Tick5] = @Tick5, [Longtext1] = @Longtext1, [Longtext2] = @Longtext2, [Longtext3] = @Longtext3, [LongText4] = @LongText4 WHERE (([ID] = @Original_ID) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Number2 = 1 AND [Number2] IS NULL) OR ([Number2] = @Original_Number2)) AND ((@IsNull_Number3 = 1 AND [Number3] IS NULL) OR ([Number3] = @Original_Number3)) AND ((@IsNull_Number4 = 1 AND [Number4] IS NULL) OR ([Number4] = @Original_Number4)) AND ((@IsNull_Number5 = 1 AND [Number5] IS NULL) OR ([Number5] = @Original_Number5)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Text3 = 1 AND [Text3] IS NULL) OR ([Text3] = @Original_Text3)) AND ((@IsNull_Text4 = 1 AND [Text4] IS NULL) OR ([Text4] = @Original_Text4)) AND ((@IsNull_Text5 = 1 AND [Text5] IS NULL) OR ([Text5] = @Original_Text5)) AND ((@IsNull_Text6 = 1 AND [Text6] IS NULL) OR ([Text6] = @Original_Text6)) AND ((@IsNull_Text7 = 1 AND [Text7] IS NULL) OR ([Text7] = @Original_Text7)) AND ((@IsNull_Text8 = 1 AND [Text8] IS NULL) OR ([Text8] = @Original_Text8)) AND ((@IsNull_Text9 = 1 AND [Text9] IS NULL) OR ([Text9] = @Original_Text9)) AND ((@IsNull_Text10 = 1 AND [Text10] IS NULL) OR ([Text10] = @Original_Text10)) AND ((@IsNull_Text11 = 1 AND [Text11] IS NULL) OR ([Text11] = @Original_Text11)) AND ((@IsNull_Text12 = 1 AND [Text12] IS NULL) OR ([Text12] = @Original_Text12)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Tick2 = 1 AND [Tick2] IS NULL) OR ([Tick2] = @Original_Tick2)) AND ((@IsNull_Tick3 = 1 AND [Tick3] IS NULL) OR ([Tick3] = @Original_Tick3)) AND ((@IsNull_Tick4 = 1 AND [Tick4] IS NULL) OR ([Tick4] = @Original_Tick4)) AND ((@IsNull_Tick5 = 1 AND [Tick5] IS NULL) OR ([Tick5] = @Original_Tick5)));\r\nSELECT ID, Number1, Number2, Number3, Number4, Number5, Text1, Text2, Text3, Text4, Text5, Text6, Text7, Text8, Text9, Text10, Text11, Text12, Tick1, Tick2, Tick3, Tick4, Tick5, Longtext1, Longtext2, Longtext3, LongText4 FROM dbo.ZTabel4 WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number3", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number4", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text4", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text5", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text6", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text6", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text7", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text7", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text8", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text8", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text9", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text9", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text10", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text10", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text11", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text11", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text12", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text12", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick3", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick4", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick5", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Longtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Longtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Longtext2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Longtext2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Longtext3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Longtext3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@LongText4", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "LongText4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number3", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number4", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number4", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number5", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text4", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text4", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text4", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text5", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text5", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text5", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text6", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text6", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text6", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text7", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text7", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text7", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text7", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text8", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text8", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text8", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text8", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text9", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text9", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text9", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text9", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text10", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text10", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text10", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text10", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text11", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text11", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text11", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text11", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text12", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text12", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text12", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text12", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick3", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick4", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick4", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick4", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick4", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick5", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick5", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick5", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick5", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlCommand_0[0].CommandText = "SELECT ID, Number1, Number2, Number3, Number4, Number5, Text1, Text2, Text3, Text4, Text5, Text6, Text7, Text8, Text9, Text10, Text11, Text12, Tick1, Tick2, Tick3, Tick4, Tick5, Longtext1, Longtext2, Longtext3, LongText4 FROM dbo.ZTabel4";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DatabaseDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "ZTabel4");
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DatabaseDataSet.ZTabel4DataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Update, true)]
        public virtual int Update(int? Number1, int? Number2, double? Number3, double? Number4, int? Number5, string Text1, string Text2, string Text3, string Text4, string Text5, string Text6, string Text7, string Text8, string Text9, string Text10, string Text11, string Text12, bool? Tick1, bool? Tick2, bool? Tick3, bool? Tick4, bool? Tick5, string Longtext1, string Longtext2, string Longtext3, string LongText4, int Original_ID, int? Original_Number1, int? Original_Number2, double? Original_Number3, double? Original_Number4, int? Original_Number5, string Original_Text1, string Original_Text2, string Original_Text3, string Original_Text4, string Original_Text5, string Original_Text6, string Original_Text7, string Original_Text8, string Original_Text9, string Original_Text10, string Original_Text11, string Original_Text12, bool? Original_Tick1, bool? Original_Tick2, bool? Original_Tick3, bool? Original_Tick4, bool? Original_Tick5)
        {
            return this.Update(Number1, Number2, Number3, Number4, Number5, Text1, Text2, Text3, Text4, Text5, Text6, Text7, Text8, Text9, Text10, Text11, Text12, Tick1, Tick2, Tick3, Tick4, Tick5, Longtext1, Longtext2, Longtext3, LongText4, Original_ID, Original_Number1, Original_Number2, Original_Number3, Original_Number4, Original_Number5, Original_Text1, Original_Text2, Original_Text3, Original_Text4, Original_Text5, Original_Text6, Original_Text7, Original_Text8, Original_Text9, Original_Text10, Original_Text11, Original_Text12, Original_Tick1, Original_Tick2, Original_Tick3, Original_Tick4, Original_Tick5, Original_ID);
        }

        [DataObjectMethod(DataObjectMethodType.Update, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(int? Number1, int? Number2, double? Number3, double? Number4, int? Number5, string Text1, string Text2, string Text3, string Text4, string Text5, string Text6, string Text7, string Text8, string Text9, string Text10, string Text11, string Text12, bool? Tick1, bool? Tick2, bool? Tick3, bool? Tick4, bool? Tick5, string Longtext1, string Longtext2, string Longtext3, string LongText4, int Original_ID, int? Original_Number1, int? Original_Number2, double? Original_Number3, double? Original_Number4, int? Original_Number5, string Original_Text1, string Original_Text2, string Original_Text3, string Original_Text4, string Original_Text5, string Original_Text6, string Original_Text7, string Original_Text8, string Original_Text9, string Original_Text10, string Original_Text11, string Original_Text12, bool? Original_Tick1, bool? Original_Tick2, bool? Original_Tick3, bool? Original_Tick4, bool? Original_Tick5, int ID)
        {
            int num2;
            if (Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
            }
            if (Number2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = Number2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            if (Number3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = Number3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Number4.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = Number4.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Number5.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = Number5.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = Text1;
            }
            if (Text2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = Text2;
            }
            if (Text3 == null)
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = Text3;
            }
            if (Text4 == null)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = Text4;
            }
            if (Text5 == null)
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = Text5;
            }
            if (Text6 == null)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = Text6;
            }
            if (Text7 == null)
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = Text7;
            }
            if (Text8 == null)
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = Text8;
            }
            if (Text9 == null)
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = Text9;
            }
            if (Text10 == null)
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = Text10;
            }
            if (Text11 == null)
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = Text11;
            }
            if (Text12 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = Text12;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = DBNull.Value;
            }
            if (Tick2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = Tick2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = DBNull.Value;
            }
            if (Tick3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = Tick3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = DBNull.Value;
            }
            if (Tick4.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = Tick4.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Tick5.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = Tick5.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = DBNull.Value;
            }
            if (Longtext1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = Longtext1;
            }
            if (Longtext2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = Longtext2;
            }
            if (Longtext3 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = Longtext3;
            }
            if (LongText4 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = LongText4;
            }
            this.Adapter.UpdateCommand.Parameters[0x1a].Value = Original_ID;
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
            if (Original_Number2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[30].Value = Original_Number2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[30].Value = DBNull.Value;
            }
            if (Original_Number3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = Original_Number3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = DBNull.Value;
            }
            if (Original_Number4.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = Original_Number4.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = DBNull.Value;
            }
            if (Original_Number5.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = Original_Number5.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = DBNull.Value;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x26].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x26].Value = Original_Text1;
            }
            if (Original_Text2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x27].Value = 1;
                this.Adapter.UpdateCommand.Parameters[40].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x27].Value = 0;
                this.Adapter.UpdateCommand.Parameters[40].Value = Original_Text2;
            }
            if (Original_Text3 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x29].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x29].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2a].Value = Original_Text3;
            }
            if (Original_Text4 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2c].Value = Original_Text4;
            }
            if (Original_Text5 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2e].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2e].Value = Original_Text5;
            }
            if (Original_Text6 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x30].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x30].Value = Original_Text6;
            }
            if (Original_Text7 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x31].Value = 1;
                this.Adapter.UpdateCommand.Parameters[50].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x31].Value = 0;
                this.Adapter.UpdateCommand.Parameters[50].Value = Original_Text7;
            }
            if (Original_Text8 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x33].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x34].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x33].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x34].Value = Original_Text8;
            }
            if (Original_Text9 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x35].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x36].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x35].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x36].Value = Original_Text9;
            }
            if (Original_Text10 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x37].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x38].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x37].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x38].Value = Original_Text10;
            }
            if (Original_Text11 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x39].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x3a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x39].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x3a].Value = Original_Text11;
            }
            if (Original_Text12 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x3b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[60].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x3b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[60].Value = Original_Text12;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x3d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x3e].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x3d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x3e].Value = DBNull.Value;
            }
            if (Original_Tick2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x3f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x40].Value = Original_Tick2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x3f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x40].Value = DBNull.Value;
            }
            if (Original_Tick3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x41].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x42].Value = Original_Tick3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x41].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x42].Value = DBNull.Value;
            }
            if (Original_Tick4.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x43].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x44].Value = Original_Tick4.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x43].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x44].Value = DBNull.Value;
            }
            if (Original_Tick5.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x45].Value = 0;
                this.Adapter.UpdateCommand.Parameters[70].Value = Original_Tick5.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x45].Value = 1;
                this.Adapter.UpdateCommand.Parameters[70].Value = DBNull.Value;
            }
            this.Adapter.UpdateCommand.Parameters[0x47].Value = ID;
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

