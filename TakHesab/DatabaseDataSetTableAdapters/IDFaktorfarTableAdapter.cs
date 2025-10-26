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

    [ToolboxItem(true), HelpKeyword("vs.data.TableAdapter"), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), DataObject(true), DesignerCategory("code")]
    public class IDFaktorfarTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public IDFaktorfarTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Delete, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Delete(int Original_ID, int? Original_Ctm_ID, string Original_Ctm_Name, string Original_Ctm_Phone, double? Original_FPrice, bool? Original_Payment, string Original_Sales_Date, string Original_Payment_Date)
        {
            int num2;
            this.Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
            if (Original_Ctm_ID.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 0;
                this.Adapter.DeleteCommand.Parameters[2].Value = Original_Ctm_ID.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 1;
                this.Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
            }
            if (Original_Ctm_Name == null)
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 1;
                this.Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 0;
                this.Adapter.DeleteCommand.Parameters[4].Value = Original_Ctm_Name;
            }
            if (Original_Ctm_Phone == null)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_Ctm_Phone;
            }
            if (Original_FPrice.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_FPrice.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            if (Original_Payment.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_Payment.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            if (Original_Sales_Date == null)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_Sales_Date;
            }
            if (Original_Payment_Date == null)
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[14].Value = Original_Payment_Date;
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

        [HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Fill, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Fill(DatabaseDataSet.GClass2 dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Select, true), DebuggerNonUserCode]
        public virtual DatabaseDataSet.GClass2 GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            DatabaseDataSet.GClass2 dataTable = new DatabaseDataSet.GClass2();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Insert, true)]
        public virtual int Insert(int? Ctm_ID, string Ctm_Name, string Ctm_Phone, double? FPrice, bool? Payment, string Sales_Date, string Payment_Date)
        {
            int num2;
            if (Ctm_ID.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0].Value = Ctm_ID.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
            }
            if (Ctm_Name == null)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = Ctm_Name;
            }
            if (Ctm_Phone == null)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = Ctm_Phone;
            }
            if (FPrice.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = FPrice.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Payment.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = Payment.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Sales_Date == null)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = Sales_Date;
            }
            if (Payment_Date == null)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = Payment_Date;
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
                DataSetTable = "IDFaktorfar",
                ColumnMappings = { 
                    { 
                        "ID",
                        "ID"
                    },
                    { 
                        "Ctm_ID",
                        "Ctm_ID"
                    },
                    { 
                        "Ctm_Name",
                        "Ctm_Name"
                    },
                    { 
                        "Ctm_Phone",
                        "Ctm_Phone"
                    },
                    { 
                        "FPrice",
                        "FPrice"
                    },
                    { 
                        "Payment",
                        "Payment"
                    },
                    { 
                        "Sales_Date",
                        "Sales_Date"
                    },
                    { 
                        "Payment_Date",
                        "Payment_Date"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[IDFaktorfar] WHERE (([ID] = @Original_ID) AND ((@IsNull_Ctm_ID = 1 AND [Ctm_ID] IS NULL) OR ([Ctm_ID] = @Original_Ctm_ID)) AND ((@IsNull_Ctm_Name = 1 AND [Ctm_Name] IS NULL) OR ([Ctm_Name] = @Original_Ctm_Name)) AND ((@IsNull_Ctm_Phone = 1 AND [Ctm_Phone] IS NULL) OR ([Ctm_Phone] = @Original_Ctm_Phone)) AND ((@IsNull_FPrice = 1 AND [FPrice] IS NULL) OR ([FPrice] = @Original_FPrice)) AND ((@IsNull_Payment = 1 AND [Payment] IS NULL) OR ([Payment] = @Original_Payment)) AND ((@IsNull_Sales_Date = 1 AND [Sales_Date] IS NULL) OR ([Sales_Date] = @Original_Sales_Date)) AND ((@IsNull_Payment_Date = 1 AND [Payment_Date] IS NULL) OR ([Payment_Date] = @Original_Payment_Date)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_Name", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_Name", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Ctm_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_Name", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_Phone", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_Phone", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Ctm_Phone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_Phone", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_FPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "FPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_FPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "FPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Payment", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Payment", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Payment", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Payment", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Sales_Date", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Sales_Date", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Sales_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Sales_Date", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Payment_Date", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Payment_Date", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Payment_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Payment_Date", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[IDFaktorfar] ([Ctm_ID], [Ctm_Name], [Ctm_Phone], [FPrice], [Payment], [Sales_Date], [Payment_Date]) VALUES (@Ctm_ID, @Ctm_Name, @Ctm_Phone, @FPrice, @Payment, @Sales_Date, @Payment_Date);\r\nSELECT ID, Ctm_ID, Ctm_Name, Ctm_Phone, FPrice, Payment, Sales_Date, Payment_Date FROM dbo.IDFaktorfar WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Ctm_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_Name", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Ctm_Phone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_Phone", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@FPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "FPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Payment", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Payment", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Sales_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Sales_Date", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Payment_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Payment_Date", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[IDFaktorfar] SET [Ctm_ID] = @Ctm_ID, [Ctm_Name] = @Ctm_Name, [Ctm_Phone] = @Ctm_Phone, [FPrice] = @FPrice, [Payment] = @Payment, [Sales_Date] = @Sales_Date, [Payment_Date] = @Payment_Date WHERE (([ID] = @Original_ID) AND ((@IsNull_Ctm_ID = 1 AND [Ctm_ID] IS NULL) OR ([Ctm_ID] = @Original_Ctm_ID)) AND ((@IsNull_Ctm_Name = 1 AND [Ctm_Name] IS NULL) OR ([Ctm_Name] = @Original_Ctm_Name)) AND ((@IsNull_Ctm_Phone = 1 AND [Ctm_Phone] IS NULL) OR ([Ctm_Phone] = @Original_Ctm_Phone)) AND ((@IsNull_FPrice = 1 AND [FPrice] IS NULL) OR ([FPrice] = @Original_FPrice)) AND ((@IsNull_Payment = 1 AND [Payment] IS NULL) OR ([Payment] = @Original_Payment)) AND ((@IsNull_Sales_Date = 1 AND [Sales_Date] IS NULL) OR ([Sales_Date] = @Original_Sales_Date)) AND ((@IsNull_Payment_Date = 1 AND [Payment_Date] IS NULL) OR ([Payment_Date] = @Original_Payment_Date)));\r\nSELECT ID, Ctm_ID, Ctm_Name, Ctm_Phone, FPrice, Payment, Sales_Date, Payment_Date FROM dbo.IDFaktorfar WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Ctm_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_Name", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Ctm_Phone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_Phone", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@FPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "FPrice", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Payment", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Payment", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Sales_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Sales_Date", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Payment_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Payment_Date", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Ctm_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_Name", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_Name", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Ctm_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_Name", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Ctm_Phone", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Ctm_Phone", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Ctm_Phone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Ctm_Phone", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_FPrice", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "FPrice", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_FPrice", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "FPrice", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Payment", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Payment", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Payment", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Payment", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Sales_Date", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Sales_Date", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Sales_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Sales_Date", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Payment_Date", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Payment_Date", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Payment_Date", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Payment_Date", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlCommand_0[0].CommandText = "SELECT ID, Ctm_ID, Ctm_Name, Ctm_Phone, FPrice, Payment, Sales_Date, Payment_Date FROM dbo.IDFaktorfar";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DatabaseDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "IDFaktorfar");
        }

        [HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DatabaseDataSet.GClass2 dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, DataObjectMethod(DataObjectMethodType.Update, true)]
        public virtual int Update(int? Ctm_ID, string Ctm_Name, string Ctm_Phone, double? FPrice, bool? Payment, string Sales_Date, string Payment_Date, int Original_ID, int? Original_Ctm_ID, string Original_Ctm_Name, string Original_Ctm_Phone, double? Original_FPrice, bool? Original_Payment, string Original_Sales_Date, string Original_Payment_Date)
        {
            return this.Update(Ctm_ID, Ctm_Name, Ctm_Phone, FPrice, Payment, Sales_Date, Payment_Date, Original_ID, Original_Ctm_ID, Original_Ctm_Name, Original_Ctm_Phone, Original_FPrice, Original_Payment, Original_Sales_Date, Original_Payment_Date, Original_ID);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Update, true), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(int? Ctm_ID, string Ctm_Name, string Ctm_Phone, double? FPrice, bool? Payment, string Sales_Date, string Payment_Date, int Original_ID, int? Original_Ctm_ID, string Original_Ctm_Name, string Original_Ctm_Phone, double? Original_FPrice, bool? Original_Payment, string Original_Sales_Date, string Original_Payment_Date, int ID)
        {
            int num2;
            if (Ctm_ID.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = Ctm_ID.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
            }
            if (Ctm_Name == null)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = Ctm_Name;
            }
            if (Ctm_Phone == null)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = Ctm_Phone;
            }
            if (FPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = FPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            if (Payment.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = Payment.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            if (Sales_Date == null)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = Sales_Date;
            }
            if (Payment_Date == null)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = Payment_Date;
            }
            this.Adapter.UpdateCommand.Parameters[7].Value = Original_ID;
            if (Original_Ctm_ID.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = 0;
                this.Adapter.UpdateCommand.Parameters[9].Value = Original_Ctm_ID.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = 1;
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            if (Original_Ctm_Name == null)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = 1;
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = 0;
                this.Adapter.UpdateCommand.Parameters[11].Value = Original_Ctm_Name;
            }
            if (Original_Ctm_Phone == null)
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = 1;
                this.Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = 0;
                this.Adapter.UpdateCommand.Parameters[13].Value = Original_Ctm_Phone;
            }
            if (Original_FPrice.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = 0;
                this.Adapter.UpdateCommand.Parameters[15].Value = Original_FPrice.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[14].Value = 1;
                this.Adapter.UpdateCommand.Parameters[15].Value = DBNull.Value;
            }
            if (Original_Payment.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x11].Value = Original_Payment.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x10].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x11].Value = DBNull.Value;
            }
            if (Original_Sales_Date == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x13].Value = Original_Sales_Date;
            }
            if (Original_Payment_Date == null)
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x15].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x15].Value = Original_Payment_Date;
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

