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

    [DataObject(true), HelpKeyword("vs.data.TableAdapter"), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), ToolboxItem(true), DesignerCategory("code")]
    public class ComputerTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public ComputerTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Delete, true), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Delete(int Original_ID, string Original_Namemodel, string Original_Text1, int? Original_Number1, bool? Original_Tick1, string Original_Text2, double? Original_Number2, bool? Original_Tick2, string Original_Text3, int? Original_Number3, bool? Original_Tick3, string Original_Text4, string Original_Text5, string Original_Text6, string Original_Text7, string Original_Text8, string Original_Text9, string Original_Text10, string Original_Text11, string Original_Text12, string Original_Text13, string Original_Text14, string Original_Text15, string Original_Text16, string Original_Text17, string Original_Text18)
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
            if (Original_Number1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Original_Text2 == null)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_Text2;
            }
            if (Original_Number2.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_Number2.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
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
            if (Original_Number3.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = Original_Number3.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = DBNull.Value;
            }
            if (Original_Tick3.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[20].Value = Original_Tick3.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Original_Text4 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = Original_Text4;
            }
            if (Original_Text5 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = Original_Text5;
            }
            if (Original_Text6 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = Original_Text6;
            }
            if (Original_Text7 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x1b].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1b].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x1c].Value = Original_Text7;
            }
            if (Original_Text8 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x1d].Value = 1;
                this.Adapter.DeleteCommand.Parameters[30].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1d].Value = 0;
                this.Adapter.DeleteCommand.Parameters[30].Value = Original_Text8;
            }
            if (Original_Text9 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x1f].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1f].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x20].Value = Original_Text9;
            }
            if (Original_Text10 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x21].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x22].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x21].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x22].Value = Original_Text10;
            }
            if (Original_Text11 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x23].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x24].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x23].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x24].Value = Original_Text11;
            }
            if (Original_Text12 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x25].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x26].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x25].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x26].Value = Original_Text12;
            }
            if (Original_Text13 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x27].Value = 1;
                this.Adapter.DeleteCommand.Parameters[40].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x27].Value = 0;
                this.Adapter.DeleteCommand.Parameters[40].Value = Original_Text13;
            }
            if (Original_Text14 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x29].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x2a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x29].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x2a].Value = Original_Text14;
            }
            if (Original_Text15 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x2b].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x2c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x2b].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x2c].Value = Original_Text15;
            }
            if (Original_Text16 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x2d].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x2e].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x2d].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x2e].Value = Original_Text16;
            }
            if (Original_Text17 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x2f].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x30].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x2f].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x30].Value = Original_Text17;
            }
            if (Original_Text18 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x31].Value = 1;
                this.Adapter.DeleteCommand.Parameters[50].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x31].Value = 0;
                this.Adapter.DeleteCommand.Parameters[50].Value = Original_Text18;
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
        public virtual int Fill(DatabaseDataSet.ComputerDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DataObjectMethod(DataObjectMethodType.Select, true), HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual DatabaseDataSet.ComputerDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            DatabaseDataSet.ComputerDataTable dataTable = new DatabaseDataSet.ComputerDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Insert, true)]
        public virtual int Insert(string Namemodel, string Text1, int? Number1, bool? Tick1, string Richtext1, string Text2, double? Number2, bool? Tick2, string Richtext2, string Text3, int? Number3, bool? Tick3, string Richtext3, string Text4, string Text5, string Text6, string Text7, string Text8, string Text9, string Text10, string Text11, string Text12, string Text13, string Text14, string Text15, string Text16, string Text17, string Text18)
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
            if (Number1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = Number1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Richtext1 == null)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = Richtext1;
            }
            if (Text2 == null)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = Text2;
            }
            if (Number2.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = Number2.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Tick2.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[7].Value = Tick2.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
            }
            if (Richtext2 == null)
            {
                this.Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[8].Value = Richtext2;
            }
            if (Text3 == null)
            {
                this.Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[9].Value = Text3;
            }
            if (Number3.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[10].Value = Number3.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Tick3.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[11].Value = Tick3.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[11].Value = DBNull.Value;
            }
            if (Richtext3 == null)
            {
                this.Adapter.InsertCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[12].Value = Richtext3;
            }
            if (Text4 == null)
            {
                this.Adapter.InsertCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[13].Value = Text4;
            }
            if (Text5 == null)
            {
                this.Adapter.InsertCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[14].Value = Text5;
            }
            if (Text6 == null)
            {
                this.Adapter.InsertCommand.Parameters[15].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[15].Value = Text6;
            }
            if (Text7 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x10].Value = Text7;
            }
            if (Text8 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x11].Value = Text8;
            }
            if (Text9 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x12].Value = Text9;
            }
            if (Text10 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x13].Value = Text10;
            }
            if (Text11 == null)
            {
                this.Adapter.InsertCommand.Parameters[20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[20].Value = Text11;
            }
            if (Text12 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x15].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x15].Value = Text12;
            }
            if (Text13 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x16].Value = Text13;
            }
            if (Text14 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x17].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x17].Value = Text14;
            }
            if (Text15 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x18].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x18].Value = Text15;
            }
            if (Text16 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x19].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x19].Value = Text16;
            }
            if (Text17 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x1a].Value = Text17;
            }
            if (Text18 == null)
            {
                this.Adapter.InsertCommand.Parameters[0x1b].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x1b].Value = Text18;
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
                DataSetTable = "Computer",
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
                        "Number1",
                        "Number1"
                    },
                    { 
                        "Tick1",
                        "Tick1"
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
                        "Number2",
                        "Number2"
                    },
                    { 
                        "Tick2",
                        "Tick2"
                    },
                    { 
                        "Richtext2",
                        "Richtext2"
                    },
                    { 
                        "Text3",
                        "Text3"
                    },
                    { 
                        "Number3",
                        "Number3"
                    },
                    { 
                        "Tick3",
                        "Tick3"
                    },
                    { 
                        "Richtext3",
                        "Richtext3"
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
                        "Text13",
                        "Text13"
                    },
                    { 
                        "Text14",
                        "Text14"
                    },
                    { 
                        "Text15",
                        "Text15"
                    },
                    { 
                        "Text16",
                        "Text16"
                    },
                    { 
                        "Text17",
                        "Text17"
                    },
                    { 
                        "Text18",
                        "Text18"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[Computer] WHERE (([ID] = @Original_ID) AND ((@IsNull_Namemodel = 1 AND [Namemodel] IS NULL) OR ([Namemodel] = @Original_Namemodel)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Number2 = 1 AND [Number2] IS NULL) OR ([Number2] = @Original_Number2)) AND ((@IsNull_Tick2 = 1 AND [Tick2] IS NULL) OR ([Tick2] = @Original_Tick2)) AND ((@IsNull_Text3 = 1 AND [Text3] IS NULL) OR ([Text3] = @Original_Text3)) AND ((@IsNull_Number3 = 1 AND [Number3] IS NULL) OR ([Number3] = @Original_Number3)) AND ((@IsNull_Tick3 = 1 AND [Tick3] IS NULL) OR ([Tick3] = @Original_Tick3)) AND ((@IsNull_Text4 = 1 AND [Text4] IS NULL) OR ([Text4] = @Original_Text4)) AND ((@IsNull_Text5 = 1 AND [Text5] IS NULL) OR ([Text5] = @Original_Text5)) AND ((@IsNull_Text6 = 1 AND [Text6] IS NULL) OR ([Text6] = @Original_Text6)) AND ((@IsNull_Text7 = 1 AND [Text7] IS NULL) OR ([Text7] = @Original_Text7)) AND ((@IsNull_Text8 = 1 AND [Text8] IS NULL) OR ([Text8] = @Original_Text8)) AND ((@IsNull_Text9 = 1 AND [Text9] IS NULL) OR ([Text9] = @Original_Text9)) AND ((@IsNull_Text10 = 1 AND [Text10] IS NULL) OR ([Text10] = @Original_Text10)) AND ((@IsNull_Text11 = 1 AND [Text11] IS NULL) OR ([Text11] = @Original_Text11)) AND ((@IsNull_Text12 = 1 AND [Text12] IS NULL) OR ([Text12] = @Original_Text12)) AND ((@IsNull_Text13 = 1 AND [Text13] IS NULL) OR ([Text13] = @Original_Text13)) AND ((@IsNull_Text14 = 1 AND [Text14] IS NULL) OR ([Text14] = @Original_Text14)) AND ((@IsNull_Text15 = 1 AND [Text15] IS NULL) OR ([Text15] = @Original_Text15)) AND ((@IsNull_Text16 = 1 AND [Text16] IS NULL) OR ([Text16] = @Original_Text16)) AND ((@IsNull_Text17 = 1 AND [Text17] IS NULL) OR ([Text17] = @Original_Text17)) AND ((@IsNull_Text18 = 1 AND [Text18] IS NULL) OR ([Text18] = @Original_Text18)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Namemodel", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Namemodel", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number2", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick3", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text13", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text13", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text13", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text13", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text14", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text14", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text14", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text14", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text15", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text15", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text15", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text15", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text16", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text16", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text16", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text16", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text17", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text17", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text17", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text17", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text18", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text18", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text18", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text18", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[Computer] ([Namemodel], [Text1], [Number1], [Tick1], [Richtext1], [Text2], [Number2], [Tick2], [Richtext2], [Text3], [Number3], [Tick3], [Richtext3], [Text4], [Text5], [Text6], [Text7], [Text8], [Text9], [Text10], [Text11], [Text12], [Text13], [Text14], [Text15], [Text16], [Text17], [Text18]) VALUES (@Namemodel, @Text1, @Number1, @Tick1, @Richtext1, @Text2, @Number2, @Tick2, @Richtext2, @Text3, @Number3, @Tick3, @Richtext3, @Text4, @Text5, @Text6, @Text7, @Text8, @Text9, @Text10, @Text11, @Text12, @Text13, @Text14, @Text15, @Text16, @Text17, @Text18);\r\nSELECT ID, Namemodel, Text1, Number1, Tick1, Richtext1, Text2, Number2, Tick2, Richtext2, Text3, Number3, Tick3, Richtext3, Text4, Text5, Text6, Text7, Text8, Text9, Text10, Text11, Text12, Text13, Text14, Text15, Text16, Text17, Text18 FROM dbo.Computer WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Namemodel", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Richtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number2", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Richtext2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick3", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Richtext3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text4", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text5", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text6", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text6", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text7", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text7", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text8", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text8", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text9", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text9", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text10", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text10", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text11", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text11", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text12", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text12", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text13", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text13", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text14", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text14", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text15", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text15", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text16", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text16", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text17", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text17", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text18", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text18", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[Computer] SET [Namemodel] = @Namemodel, [Text1] = @Text1, [Number1] = @Number1, [Tick1] = @Tick1, [Richtext1] = @Richtext1, [Text2] = @Text2, [Number2] = @Number2, [Tick2] = @Tick2, [Richtext2] = @Richtext2, [Text3] = @Text3, [Number3] = @Number3, [Tick3] = @Tick3, [Richtext3] = @Richtext3, [Text4] = @Text4, [Text5] = @Text5, [Text6] = @Text6, [Text7] = @Text7, [Text8] = @Text8, [Text9] = @Text9, [Text10] = @Text10, [Text11] = @Text11, [Text12] = @Text12, [Text13] = @Text13, [Text14] = @Text14, [Text15] = @Text15, [Text16] = @Text16, [Text17] = @Text17, [Text18] = @Text18 WHERE (([ID] = @Original_ID) AND ((@IsNull_Namemodel = 1 AND [Namemodel] IS NULL) OR ([Namemodel] = @Original_Namemodel)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Number2 = 1 AND [Number2] IS NULL) OR ([Number2] = @Original_Number2)) AND ((@IsNull_Tick2 = 1 AND [Tick2] IS NULL) OR ([Tick2] = @Original_Tick2)) AND ((@IsNull_Text3 = 1 AND [Text3] IS NULL) OR ([Text3] = @Original_Text3)) AND ((@IsNull_Number3 = 1 AND [Number3] IS NULL) OR ([Number3] = @Original_Number3)) AND ((@IsNull_Tick3 = 1 AND [Tick3] IS NULL) OR ([Tick3] = @Original_Tick3)) AND ((@IsNull_Text4 = 1 AND [Text4] IS NULL) OR ([Text4] = @Original_Text4)) AND ((@IsNull_Text5 = 1 AND [Text5] IS NULL) OR ([Text5] = @Original_Text5)) AND ((@IsNull_Text6 = 1 AND [Text6] IS NULL) OR ([Text6] = @Original_Text6)) AND ((@IsNull_Text7 = 1 AND [Text7] IS NULL) OR ([Text7] = @Original_Text7)) AND ((@IsNull_Text8 = 1 AND [Text8] IS NULL) OR ([Text8] = @Original_Text8)) AND ((@IsNull_Text9 = 1 AND [Text9] IS NULL) OR ([Text9] = @Original_Text9)) AND ((@IsNull_Text10 = 1 AND [Text10] IS NULL) OR ([Text10] = @Original_Text10)) AND ((@IsNull_Text11 = 1 AND [Text11] IS NULL) OR ([Text11] = @Original_Text11)) AND ((@IsNull_Text12 = 1 AND [Text12] IS NULL) OR ([Text12] = @Original_Text12)) AND ((@IsNull_Text13 = 1 AND [Text13] IS NULL) OR ([Text13] = @Original_Text13)) AND ((@IsNull_Text14 = 1 AND [Text14] IS NULL) OR ([Text14] = @Original_Text14)) AND ((@IsNull_Text15 = 1 AND [Text15] IS NULL) OR ([Text15] = @Original_Text15)) AND ((@IsNull_Text16 = 1 AND [Text16] IS NULL) OR ([Text16] = @Original_Text16)) AND ((@IsNull_Text17 = 1 AND [Text17] IS NULL) OR ([Text17] = @Original_Text17)) AND ((@IsNull_Text18 = 1 AND [Text18] IS NULL) OR ([Text18] = @Original_Text18)));\r\nSELECT ID, Namemodel, Text1, Number1, Tick1, Richtext1, Text2, Number2, Tick2, Richtext2, Text3, Number3, Tick3, Richtext3, Text4, Text5, Text6, Text7, Text8, Text9, Text10, Text11, Text12, Text13, Text14, Text15, Text16, Text17, Text18 FROM dbo.Computer WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Namemodel", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Richtext1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number2", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Richtext2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick3", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Richtext3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Richtext3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text4", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text5", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text6", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text6", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text7", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text7", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text8", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text8", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text9", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text9", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text10", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text10", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text11", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text11", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text12", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text12", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text13", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text13", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text14", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text14", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text15", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text15", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text16", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text16", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text17", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text17", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text18", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text18", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Namemodel", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Namemodel", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Namemodel", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number2", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text3", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number3", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick3", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick3", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text13", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text13", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text13", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text13", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text14", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text14", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text14", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text14", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text15", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text15", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text15", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text15", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text16", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text16", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text16", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text16", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text17", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text17", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text17", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text17", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text18", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text18", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text18", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text18", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlCommand_0[0].CommandText = "SELECT ID, Namemodel, Text1, Number1, Tick1, Richtext1, Text2, Number2, Tick2, Richtext2, Text3, Number3, Tick3, Richtext3, Text4, Text5, Text6, Text7, Text8, Text9, Text10, Text11, Text12, Text13, Text14, Text15, Text16, Text17, Text18 FROM dbo.Computer";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DatabaseDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "Computer");
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DatabaseDataSet.ComputerDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Update, true)]
        public virtual int Update(string Namemodel, string Text1, int? Number1, bool? Tick1, string Richtext1, string Text2, double? Number2, bool? Tick2, string Richtext2, string Text3, int? Number3, bool? Tick3, string Richtext3, string Text4, string Text5, string Text6, string Text7, string Text8, string Text9, string Text10, string Text11, string Text12, string Text13, string Text14, string Text15, string Text16, string Text17, string Text18, int Original_ID, string Original_Namemodel, string Original_Text1, int? Original_Number1, bool? Original_Tick1, string Original_Text2, double? Original_Number2, bool? Original_Tick2, string Original_Text3, int? Original_Number3, bool? Original_Tick3, string Original_Text4, string Original_Text5, string Original_Text6, string Original_Text7, string Original_Text8, string Original_Text9, string Original_Text10, string Original_Text11, string Original_Text12, string Original_Text13, string Original_Text14, string Original_Text15, string Original_Text16, string Original_Text17, string Original_Text18)
        {
            return this.Update(Namemodel, Text1, Number1, Tick1, Richtext1, Text2, Number2, Tick2, Richtext2, Text3, Number3, Tick3, Richtext3, Text4, Text5, Text6, Text7, Text8, Text9, Text10, Text11, Text12, Text13, Text14, Text15, Text16, Text17, Text18, Original_ID, Original_Namemodel, Original_Text1, Original_Number1, Original_Tick1, Original_Text2, Original_Number2, Original_Tick2, Original_Text3, Original_Number3, Original_Tick3, Original_Text4, Original_Text5, Original_Text6, Original_Text7, Original_Text8, Original_Text9, Original_Text10, Original_Text11, Original_Text12, Original_Text13, Original_Text14, Original_Text15, Original_Text16, Original_Text17, Original_Text18, Original_ID);
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Update, true)]
        public virtual int Update(string Namemodel, string Text1, int? Number1, bool? Tick1, string Richtext1, string Text2, double? Number2, bool? Tick2, string Richtext2, string Text3, int? Number3, bool? Tick3, string Richtext3, string Text4, string Text5, string Text6, string Text7, string Text8, string Text9, string Text10, string Text11, string Text12, string Text13, string Text14, string Text15, string Text16, string Text17, string Text18, int Original_ID, string Original_Namemodel, string Original_Text1, int? Original_Number1, bool? Original_Tick1, string Original_Text2, double? Original_Number2, bool? Original_Tick2, string Original_Text3, int? Original_Number3, bool? Original_Tick3, string Original_Text4, string Original_Text5, string Original_Text6, string Original_Text7, string Original_Text8, string Original_Text9, string Original_Text10, string Original_Text11, string Original_Text12, string Original_Text13, string Original_Text14, string Original_Text15, string Original_Text16, string Original_Text17, string Original_Text18, int ID)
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
            if (Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Richtext1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = Richtext1;
            }
            if (Text2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = Text2;
            }
            if (Number2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = Number2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            if (Tick2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = Tick2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
            }
            if (Richtext2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = Richtext2;
            }
            if (Text3 == null)
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = Text3;
            }
            if (Number3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = Number3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Tick3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = Tick3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            if (Richtext3 == null)
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = Richtext3;
            }
            if (Text4 == null)
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = Text4;
            }
            if (Text5 == null)
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = Text5;
            }
            if (Text6 == null)
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[15].Value = Text6;
            }
            if (Text7 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = Text7;
            }
            if (Text8 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x11].Value = Text8;
            }
            if (Text9 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = Text9;
            }
            if (Text10 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = Text10;
            }
            if (Text11 == null)
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = Text11;
            }
            if (Text12 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = Text12;
            }
            if (Text13 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = Text13;
            }
            if (Text14 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x17].Value = Text14;
            }
            if (Text15 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = Text15;
            }
            if (Text16 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x19].Value = Text16;
            }
            if (Text17 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = Text17;
            }
            if (Text18 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = Text18;
            }
            this.Adapter.UpdateCommand.Parameters[0x1c].Value = Original_ID;
            if (Original_Namemodel == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[30].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[30].Value = Original_Namemodel;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x20].Value = Original_Text1;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x21].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x22].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x23].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x24].Value = DBNull.Value;
            }
            if (Original_Text2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x26].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x25].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x26].Value = Original_Text2;
            }
            if (Original_Number2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x27].Value = 0;
                this.Adapter.UpdateCommand.Parameters[40].Value = Original_Number2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x27].Value = 1;
                this.Adapter.UpdateCommand.Parameters[40].Value = DBNull.Value;
            }
            if (Original_Tick2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x29].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2a].Value = Original_Tick2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x29].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2a].Value = DBNull.Value;
            }
            if (Original_Text3 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2c].Value = Original_Text3;
            }
            if (Original_Number3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x2d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2e].Value = Original_Number3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2e].Value = DBNull.Value;
            }
            if (Original_Tick3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x2f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x30].Value = Original_Tick3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x30].Value = DBNull.Value;
            }
            if (Original_Text4 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x31].Value = 1;
                this.Adapter.UpdateCommand.Parameters[50].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x31].Value = 0;
                this.Adapter.UpdateCommand.Parameters[50].Value = Original_Text4;
            }
            if (Original_Text5 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x33].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x34].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x33].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x34].Value = Original_Text5;
            }
            if (Original_Text6 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x35].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x36].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x35].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x36].Value = Original_Text6;
            }
            if (Original_Text7 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x37].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x38].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x37].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x38].Value = Original_Text7;
            }
            if (Original_Text8 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x39].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x3a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x39].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x3a].Value = Original_Text8;
            }
            if (Original_Text9 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x3b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[60].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x3b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[60].Value = Original_Text9;
            }
            if (Original_Text10 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x3d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x3e].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x3d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x3e].Value = Original_Text10;
            }
            if (Original_Text11 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x3f].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x40].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x3f].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x40].Value = Original_Text11;
            }
            if (Original_Text12 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x41].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x42].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x41].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x42].Value = Original_Text12;
            }
            if (Original_Text13 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x43].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x44].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x43].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x44].Value = Original_Text13;
            }
            if (Original_Text14 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x45].Value = 1;
                this.Adapter.UpdateCommand.Parameters[70].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x45].Value = 0;
                this.Adapter.UpdateCommand.Parameters[70].Value = Original_Text14;
            }
            if (Original_Text15 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x47].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x48].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x47].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x48].Value = Original_Text15;
            }
            if (Original_Text16 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x49].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x4a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x49].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x4a].Value = Original_Text16;
            }
            if (Original_Text17 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x4b].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x4c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x4b].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x4c].Value = Original_Text17;
            }
            if (Original_Text18 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x4d].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x4e].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x4d].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x4e].Value = Original_Text18;
            }
            this.Adapter.UpdateCommand.Parameters[0x4f].Value = ID;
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

