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

    [Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), ToolboxItem(true), DataObject(true), DesignerCategory("code"), HelpKeyword("vs.data.TableAdapter")]
    public class ShopTableAdapter : Component
    {
        private bool bool_0;
        private SqlCommand[] sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;
        private SqlTransaction sqlTransaction_0;

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public ShopTableAdapter()
        {
            Class16.AhRyqQNzr6TmT();
            this.ClearBeforeFill = true;
        }

        [DataObjectMethod(DataObjectMethodType.Delete, true), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Delete(int Original_ID, string Original_Shop_Name, string Original_Shop_Phone, string Original_Shop_Address, string Original_Shop_Mail, string Original_Shop_Pic, string Original_Shop_WebSite, string Original_Shoar, string Original_License_Name, string Original_License_Family, string Original_Licence_Phone, string Original_Password_1, int? Original_Faktorshomar, string Original_BarPass, string Original_Text1, string Original_Text2, double? Original_Number1, bool? Original_Tick1, bool? Original_Tick2, bool? Original_Tick3, bool? Original_Tick4, bool? Original_Tick5, bool? Original_Tick6, string Original_Residsize)
        {
            int num2;
            this.Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
            if (Original_Shop_Name == null)
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 1;
                this.Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[1].Value = 0;
                this.Adapter.DeleteCommand.Parameters[2].Value = Original_Shop_Name;
            }
            if (Original_Shop_Phone == null)
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 1;
                this.Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[3].Value = 0;
                this.Adapter.DeleteCommand.Parameters[4].Value = Original_Shop_Phone;
            }
            if (Original_Shop_Address == null)
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 1;
                this.Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[5].Value = 0;
                this.Adapter.DeleteCommand.Parameters[6].Value = Original_Shop_Address;
            }
            if (Original_Shop_Mail == null)
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 1;
                this.Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[7].Value = 0;
                this.Adapter.DeleteCommand.Parameters[8].Value = Original_Shop_Mail;
            }
            if (Original_Shop_Pic == null)
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 1;
                this.Adapter.DeleteCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[9].Value = 0;
                this.Adapter.DeleteCommand.Parameters[10].Value = Original_Shop_Pic;
            }
            if (Original_Shop_WebSite == null)
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[12].Value = Original_Shop_WebSite;
            }
            if (Original_Shoar == null)
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[14].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[14].Value = Original_Shoar;
            }
            if (Original_License_Name == null)
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x10].Value = Original_License_Name;
            }
            if (Original_License_Family == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x11].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x12].Value = Original_License_Family;
            }
            if (Original_Licence_Phone == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 1;
                this.Adapter.DeleteCommand.Parameters[20].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x13].Value = 0;
                this.Adapter.DeleteCommand.Parameters[20].Value = Original_Licence_Phone;
            }
            if (Original_Password_1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x15].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x16].Value = Original_Password_1;
            }
            if (Original_Faktorshomar.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = Original_Faktorshomar.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x17].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x18].Value = DBNull.Value;
            }
            if (Original_BarPass == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x19].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x1a].Value = Original_BarPass;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x1b].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x1c].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x1b].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x1c].Value = Original_Text1;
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
            if (Original_Tick3.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x25].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x26].Value = Original_Tick3.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x25].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x26].Value = DBNull.Value;
            }
            if (Original_Tick4.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x27].Value = 0;
                this.Adapter.DeleteCommand.Parameters[40].Value = Original_Tick4.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x27].Value = 1;
                this.Adapter.DeleteCommand.Parameters[40].Value = DBNull.Value;
            }
            if (Original_Tick5.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x29].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x2a].Value = Original_Tick5.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x29].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x2a].Value = DBNull.Value;
            }
            if (Original_Tick6.HasValue)
            {
                this.Adapter.DeleteCommand.Parameters[0x2b].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x2c].Value = Original_Tick6.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x2b].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x2c].Value = DBNull.Value;
            }
            if (Original_Residsize == null)
            {
                this.Adapter.DeleteCommand.Parameters[0x2d].Value = 1;
                this.Adapter.DeleteCommand.Parameters[0x2e].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.DeleteCommand.Parameters[0x2d].Value = 0;
                this.Adapter.DeleteCommand.Parameters[0x2e].Value = Original_Residsize;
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
        public virtual int Fill(DatabaseDataSet.ShopDataTable dataTable)
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            if (this.ClearBeforeFill)
            {
                dataTable.Clear();
            }
            return this.Adapter.Fill(dataTable);
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DataObjectMethod(DataObjectMethodType.Select, true)]
        public virtual DatabaseDataSet.ShopDataTable GetData()
        {
            this.Adapter.SelectCommand = this.CommandCollection[0];
            DatabaseDataSet.ShopDataTable dataTable = new DatabaseDataSet.ShopDataTable();
            this.Adapter.Fill(dataTable);
            return dataTable;
        }

        [DataObjectMethod(DataObjectMethodType.Insert, true), DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Insert(string Shop_Name, string Shop_Phone, string Shop_Address, string Shop_Mail, string Shop_Pic, string Shop_WebSite, string Shoar, string License_Name, string License_Family, string Licence_Phone, string Password_1, int? Faktorshomar, string BarPass, string Text1, string Text2, double? Number1, bool? Tick1, bool? Tick2, bool? Tick3, bool? Tick4, bool? Tick5, bool? Tick6, string Residsize)
        {
            int num2;
            if (Shop_Name == null)
            {
                this.Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0].Value = Shop_Name;
            }
            if (Shop_Phone == null)
            {
                this.Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[1].Value = Shop_Phone;
            }
            if (Shop_Address == null)
            {
                this.Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[2].Value = Shop_Address;
            }
            if (Shop_Mail == null)
            {
                this.Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[3].Value = Shop_Mail;
            }
            if (Shop_Pic == null)
            {
                this.Adapter.InsertCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[4].Value = Shop_Pic;
            }
            if (Shop_WebSite == null)
            {
                this.Adapter.InsertCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[5].Value = Shop_WebSite;
            }
            if (Shoar == null)
            {
                this.Adapter.InsertCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[6].Value = Shoar;
            }
            if (License_Name == null)
            {
                this.Adapter.InsertCommand.Parameters[7].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[7].Value = License_Name;
            }
            if (License_Family == null)
            {
                this.Adapter.InsertCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[8].Value = License_Family;
            }
            if (Licence_Phone == null)
            {
                this.Adapter.InsertCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[9].Value = Licence_Phone;
            }
            if (Password_1 == null)
            {
                this.Adapter.InsertCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[10].Value = Password_1;
            }
            if (Faktorshomar.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[11].Value = Faktorshomar.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[11].Value = DBNull.Value;
            }
            if (BarPass == null)
            {
                this.Adapter.InsertCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[12].Value = BarPass;
            }
            if (Text1 == null)
            {
                this.Adapter.InsertCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[13].Value = Text1;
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
            if (Tick3.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x12].Value = Tick3.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x12].Value = DBNull.Value;
            }
            if (Tick4.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x13].Value = Tick4.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x13].Value = DBNull.Value;
            }
            if (Tick5.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[20].Value = Tick5.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Tick6.HasValue)
            {
                this.Adapter.InsertCommand.Parameters[0x15].Value = Tick6.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x15].Value = DBNull.Value;
            }
            if (Residsize == null)
            {
                this.Adapter.InsertCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.InsertCommand.Parameters[0x16].Value = Residsize;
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
                DataSetTable = "Shop",
                ColumnMappings = { 
                    { 
                        "ID",
                        "ID"
                    },
                    { 
                        "Shop_Name",
                        "Shop_Name"
                    },
                    { 
                        "Shop_Phone",
                        "Shop_Phone"
                    },
                    { 
                        "Shop_Address",
                        "Shop_Address"
                    },
                    { 
                        "Shop_Mail",
                        "Shop_Mail"
                    },
                    { 
                        "Shop_Pic",
                        "Shop_Pic"
                    },
                    { 
                        "Shop_WebSite",
                        "Shop_WebSite"
                    },
                    { 
                        "Shoar",
                        "Shoar"
                    },
                    { 
                        "License_Name",
                        "License_Name"
                    },
                    { 
                        "License_Family",
                        "License_Family"
                    },
                    { 
                        "Licence_Phone",
                        "Licence_Phone"
                    },
                    { 
                        "Password_1",
                        "Password_1"
                    },
                    { 
                        "Faktorshomar",
                        "Faktorshomar"
                    },
                    { 
                        "BarPass",
                        "BarPass"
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
                        "Tick6",
                        "Tick6"
                    },
                    { 
                        "Residsize",
                        "Residsize"
                    }
                }
            };
            this.sqlDataAdapter_0.TableMappings.Add(mapping);
            this.sqlDataAdapter_0.DeleteCommand = new SqlCommand();
            this.sqlDataAdapter_0.DeleteCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.DeleteCommand.CommandText = "DELETE FROM [dbo].[Shop] WHERE (([ID] = @Original_ID) AND ((@IsNull_Shop_Name = 1 AND [Shop_Name] IS NULL) OR ([Shop_Name] = @Original_Shop_Name)) AND ((@IsNull_Shop_Phone = 1 AND [Shop_Phone] IS NULL) OR ([Shop_Phone] = @Original_Shop_Phone)) AND ((@IsNull_Shop_Address = 1 AND [Shop_Address] IS NULL) OR ([Shop_Address] = @Original_Shop_Address)) AND ((@IsNull_Shop_Mail = 1 AND [Shop_Mail] IS NULL) OR ([Shop_Mail] = @Original_Shop_Mail)) AND ((@IsNull_Shop_Pic = 1 AND [Shop_Pic] IS NULL) OR ([Shop_Pic] = @Original_Shop_Pic)) AND ((@IsNull_Shop_WebSite = 1 AND [Shop_WebSite] IS NULL) OR ([Shop_WebSite] = @Original_Shop_WebSite)) AND ((@IsNull_Shoar = 1 AND [Shoar] IS NULL) OR ([Shoar] = @Original_Shoar)) AND ((@IsNull_License_Name = 1 AND [License_Name] IS NULL) OR ([License_Name] = @Original_License_Name)) AND ((@IsNull_License_Family = 1 AND [License_Family] IS NULL) OR ([License_Family] = @Original_License_Family)) AND ((@IsNull_Licence_Phone = 1 AND [Licence_Phone] IS NULL) OR ([Licence_Phone] = @Original_Licence_Phone)) AND ((@IsNull_Password_1 = 1 AND [Password_1] IS NULL) OR ([Password_1] = @Original_Password_1)) AND ((@IsNull_Faktorshomar = 1 AND [Faktorshomar] IS NULL) OR ([Faktorshomar] = @Original_Faktorshomar)) AND ((@IsNull_BarPass = 1 AND [BarPass] IS NULL) OR ([BarPass] = @Original_BarPass)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Tick2 = 1 AND [Tick2] IS NULL) OR ([Tick2] = @Original_Tick2)) AND ((@IsNull_Tick3 = 1 AND [Tick3] IS NULL) OR ([Tick3] = @Original_Tick3)) AND ((@IsNull_Tick4 = 1 AND [Tick4] IS NULL) OR ([Tick4] = @Original_Tick4)) AND ((@IsNull_Tick5 = 1 AND [Tick5] IS NULL) OR ([Tick5] = @Original_Tick5)) AND ((@IsNull_Tick6 = 1 AND [Tick6] IS NULL) OR ([Tick6] = @Original_Tick6)) AND ((@IsNull_Residsize = 1 AND [Residsize] IS NULL) OR ([Residsize] = @Original_Residsize)))";
            this.sqlDataAdapter_0.DeleteCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Shop_Name", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shop_Name", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Shop_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Name", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Shop_Phone", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shop_Phone", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Shop_Phone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Phone", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Shop_Address", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shop_Address", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Shop_Address", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Address", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Shop_Mail", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shop_Mail", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Shop_Mail", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Mail", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Shop_Pic", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shop_Pic", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Shop_Pic", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Pic", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Shop_WebSite", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shop_WebSite", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Shop_WebSite", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_WebSite", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Shoar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shoar", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Shoar", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shoar", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_License_Name", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "License_Name", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_License_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "License_Name", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_License_Family", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "License_Family", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_License_Family", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "License_Family", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Licence_Phone", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Licence_Phone", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Licence_Phone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Licence_Phone", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Password_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Password_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Password_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Password_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Faktorshomar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Faktorshomar", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Faktorshomar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Faktorshomar", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_BarPass", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "BarPass", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_BarPass", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "BarPass", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Tick6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick6", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Tick6", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick6", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@IsNull_Residsize", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Residsize", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.DeleteCommand.Parameters.Add(new SqlParameter("@Original_Residsize", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Residsize", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand = new SqlCommand();
            this.sqlDataAdapter_0.InsertCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.InsertCommand.CommandText = "INSERT INTO [dbo].[Shop] ([Shop_Name], [Shop_Phone], [Shop_Address], [Shop_Mail], [Shop_Pic], [Shop_WebSite], [Shoar], [License_Name], [License_Family], [Licence_Phone], [Password_1], [Faktorshomar], [BarPass], [Text1], [Text2], [Number1], [Tick1], [Tick2], [Tick3], [Tick4], [Tick5], [Tick6], [Residsize]) VALUES (@Shop_Name, @Shop_Phone, @Shop_Address, @Shop_Mail, @Shop_Pic, @Shop_WebSite, @Shoar, @License_Name, @License_Family, @Licence_Phone, @Password_1, @Faktorshomar, @BarPass, @Text1, @Text2, @Number1, @Tick1, @Tick2, @Tick3, @Tick4, @Tick5, @Tick6, @Residsize);\r\nSELECT ID, Shop_Name, Shop_Phone, Shop_Address, Shop_Mail, Shop_Pic, Shop_WebSite, Shoar, License_Name, License_Family, Licence_Phone, Password_1, Faktorshomar, BarPass, Text1, Text2, Number1, Tick1, Tick2, Tick3, Tick4, Tick5, Tick6, Residsize FROM dbo.Shop WHERE (ID = SCOPE_IDENTITY())";
            this.sqlDataAdapter_0.InsertCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Shop_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Name", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Shop_Phone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Phone", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Shop_Address", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Address", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Shop_Mail", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Mail", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Shop_Pic", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Pic", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Shop_WebSite", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_WebSite", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Shoar", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shoar", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@License_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "License_Name", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@License_Family", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "License_Family", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Licence_Phone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Licence_Phone", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Password_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Password_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Faktorshomar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Faktorshomar", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@BarPass", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "BarPass", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick3", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick4", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick5", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Tick6", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick6", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.InsertCommand.Parameters.Add(new SqlParameter("@Residsize", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Residsize", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand = new SqlCommand();
            this.sqlDataAdapter_0.UpdateCommand.Connection = this.SqlConnection_0;
            this.sqlDataAdapter_0.UpdateCommand.CommandText = "UPDATE [dbo].[Shop] SET [Shop_Name] = @Shop_Name, [Shop_Phone] = @Shop_Phone, [Shop_Address] = @Shop_Address, [Shop_Mail] = @Shop_Mail, [Shop_Pic] = @Shop_Pic, [Shop_WebSite] = @Shop_WebSite, [Shoar] = @Shoar, [License_Name] = @License_Name, [License_Family] = @License_Family, [Licence_Phone] = @Licence_Phone, [Password_1] = @Password_1, [Faktorshomar] = @Faktorshomar, [BarPass] = @BarPass, [Text1] = @Text1, [Text2] = @Text2, [Number1] = @Number1, [Tick1] = @Tick1, [Tick2] = @Tick2, [Tick3] = @Tick3, [Tick4] = @Tick4, [Tick5] = @Tick5, [Tick6] = @Tick6, [Residsize] = @Residsize WHERE (([ID] = @Original_ID) AND ((@IsNull_Shop_Name = 1 AND [Shop_Name] IS NULL) OR ([Shop_Name] = @Original_Shop_Name)) AND ((@IsNull_Shop_Phone = 1 AND [Shop_Phone] IS NULL) OR ([Shop_Phone] = @Original_Shop_Phone)) AND ((@IsNull_Shop_Address = 1 AND [Shop_Address] IS NULL) OR ([Shop_Address] = @Original_Shop_Address)) AND ((@IsNull_Shop_Mail = 1 AND [Shop_Mail] IS NULL) OR ([Shop_Mail] = @Original_Shop_Mail)) AND ((@IsNull_Shop_Pic = 1 AND [Shop_Pic] IS NULL) OR ([Shop_Pic] = @Original_Shop_Pic)) AND ((@IsNull_Shop_WebSite = 1 AND [Shop_WebSite] IS NULL) OR ([Shop_WebSite] = @Original_Shop_WebSite)) AND ((@IsNull_Shoar = 1 AND [Shoar] IS NULL) OR ([Shoar] = @Original_Shoar)) AND ((@IsNull_License_Name = 1 AND [License_Name] IS NULL) OR ([License_Name] = @Original_License_Name)) AND ((@IsNull_License_Family = 1 AND [License_Family] IS NULL) OR ([License_Family] = @Original_License_Family)) AND ((@IsNull_Licence_Phone = 1 AND [Licence_Phone] IS NULL) OR ([Licence_Phone] = @Original_Licence_Phone)) AND ((@IsNull_Password_1 = 1 AND [Password_1] IS NULL) OR ([Password_1] = @Original_Password_1)) AND ((@IsNull_Faktorshomar = 1 AND [Faktorshomar] IS NULL) OR ([Faktorshomar] = @Original_Faktorshomar)) AND ((@IsNull_BarPass = 1 AND [BarPass] IS NULL) OR ([BarPass] = @Original_BarPass)) AND ((@IsNull_Text1 = 1 AND [Text1] IS NULL) OR ([Text1] = @Original_Text1)) AND ((@IsNull_Text2 = 1 AND [Text2] IS NULL) OR ([Text2] = @Original_Text2)) AND ((@IsNull_Number1 = 1 AND [Number1] IS NULL) OR ([Number1] = @Original_Number1)) AND ((@IsNull_Tick1 = 1 AND [Tick1] IS NULL) OR ([Tick1] = @Original_Tick1)) AND ((@IsNull_Tick2 = 1 AND [Tick2] IS NULL) OR ([Tick2] = @Original_Tick2)) AND ((@IsNull_Tick3 = 1 AND [Tick3] IS NULL) OR ([Tick3] = @Original_Tick3)) AND ((@IsNull_Tick4 = 1 AND [Tick4] IS NULL) OR ([Tick4] = @Original_Tick4)) AND ((@IsNull_Tick5 = 1 AND [Tick5] IS NULL) OR ([Tick5] = @Original_Tick5)) AND ((@IsNull_Tick6 = 1 AND [Tick6] IS NULL) OR ([Tick6] = @Original_Tick6)) AND ((@IsNull_Residsize = 1 AND [Residsize] IS NULL) OR ([Residsize] = @Original_Residsize)));\r\nSELECT ID, Shop_Name, Shop_Phone, Shop_Address, Shop_Mail, Shop_Pic, Shop_WebSite, Shoar, License_Name, License_Family, Licence_Phone, Password_1, Faktorshomar, BarPass, Text1, Text2, Number1, Tick1, Tick2, Tick3, Tick4, Tick5, Tick6, Residsize FROM dbo.Shop WHERE (ID = @ID)";
            this.sqlDataAdapter_0.UpdateCommand.CommandType = CommandType.Text;
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Shop_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Name", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Shop_Phone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Phone", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Shop_Address", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Address", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Shop_Mail", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Mail", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Shop_Pic", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Pic", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Shop_WebSite", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_WebSite", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Shoar", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shoar", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@License_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "License_Name", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@License_Family", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "License_Family", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Licence_Phone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Licence_Phone", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Password_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Password_1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Faktorshomar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Faktorshomar", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@BarPass", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "BarPass", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Number1", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick1", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick1", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick2", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick2", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick3", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick3", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick4", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick4", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick5", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick5", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Tick6", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick6", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Residsize", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Residsize", DataRowVersion.Current, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_ID", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "ID", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Shop_Name", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shop_Name", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Shop_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Name", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Shop_Phone", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shop_Phone", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Shop_Phone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Phone", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Shop_Address", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shop_Address", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Shop_Address", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Address", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Shop_Mail", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shop_Mail", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Shop_Mail", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Mail", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Shop_Pic", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shop_Pic", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Shop_Pic", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_Pic", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Shop_WebSite", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shop_WebSite", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Shop_WebSite", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shop_WebSite", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Shoar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Shoar", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Shoar", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Shoar", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_License_Name", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "License_Name", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_License_Name", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "License_Name", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_License_Family", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "License_Family", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_License_Family", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "License_Family", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Licence_Phone", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Licence_Phone", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Licence_Phone", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Licence_Phone", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Password_1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Password_1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Password_1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Password_1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Faktorshomar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Faktorshomar", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Faktorshomar", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Faktorshomar", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_BarPass", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "BarPass", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_BarPass", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "BarPass", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text1", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text1", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Text2", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Text2", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Text2", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Number1", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Number1", SqlDbType.Float, 0, ParameterDirection.Input, 0, 0, "Number1", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Tick6", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Tick6", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Tick6", SqlDbType.Bit, 0, ParameterDirection.Input, 0, 0, "Tick6", DataRowVersion.Original, false, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@IsNull_Residsize", SqlDbType.Int, 0, ParameterDirection.Input, 0, 0, "Residsize", DataRowVersion.Original, true, null, "", "", ""));
            this.sqlDataAdapter_0.UpdateCommand.Parameters.Add(new SqlParameter("@Original_Residsize", SqlDbType.NVarChar, 0, ParameterDirection.Input, 0, 0, "Residsize", DataRowVersion.Original, false, null, "", "", ""));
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
            this.sqlCommand_0[0].CommandText = "SELECT ID, Shop_Name, Shop_Phone, Shop_Address, Shop_Mail, Shop_Pic, Shop_WebSite, Shoar, License_Name, License_Family, Licence_Phone, Password_1, Faktorshomar, BarPass, Text1, Text2, Number1, Tick1, Tick2, Tick3, Tick4, Tick5, Tick6, Residsize FROM dbo.Shop";
            this.sqlCommand_0[0].CommandType = CommandType.Text;
        }

        [DebuggerNonUserCode, HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(DataRow dataRow)
        {
            return this.Adapter.Update(new DataRow[] { dataRow });
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode]
        public virtual int Update(DatabaseDataSet dataSet)
        {
            return this.Adapter.Update(dataSet, "Shop");
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), HelpKeyword("vs.data.TableAdapter")]
        public virtual int Update(DatabaseDataSet.ShopDataTable dataTable)
        {
            return this.Adapter.Update(dataTable);
        }

        [HelpKeyword("vs.data.TableAdapter"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(DataRow[] dataRows)
        {
            return this.Adapter.Update(dataRows);
        }

        [DataObjectMethod(DataObjectMethodType.Update, true), HelpKeyword("vs.data.TableAdapter"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public virtual int Update(string Shop_Name, string Shop_Phone, string Shop_Address, string Shop_Mail, string Shop_Pic, string Shop_WebSite, string Shoar, string License_Name, string License_Family, string Licence_Phone, string Password_1, int? Faktorshomar, string BarPass, string Text1, string Text2, double? Number1, bool? Tick1, bool? Tick2, bool? Tick3, bool? Tick4, bool? Tick5, bool? Tick6, string Residsize, int Original_ID, string Original_Shop_Name, string Original_Shop_Phone, string Original_Shop_Address, string Original_Shop_Mail, string Original_Shop_Pic, string Original_Shop_WebSite, string Original_Shoar, string Original_License_Name, string Original_License_Family, string Original_Licence_Phone, string Original_Password_1, int? Original_Faktorshomar, string Original_BarPass, string Original_Text1, string Original_Text2, double? Original_Number1, bool? Original_Tick1, bool? Original_Tick2, bool? Original_Tick3, bool? Original_Tick4, bool? Original_Tick5, bool? Original_Tick6, string Original_Residsize)
        {
            return this.Update(Shop_Name, Shop_Phone, Shop_Address, Shop_Mail, Shop_Pic, Shop_WebSite, Shoar, License_Name, License_Family, Licence_Phone, Password_1, Faktorshomar, BarPass, Text1, Text2, Number1, Tick1, Tick2, Tick3, Tick4, Tick5, Tick6, Residsize, Original_ID, Original_Shop_Name, Original_Shop_Phone, Original_Shop_Address, Original_Shop_Mail, Original_Shop_Pic, Original_Shop_WebSite, Original_Shoar, Original_License_Name, Original_License_Family, Original_Licence_Phone, Original_Password_1, Original_Faktorshomar, Original_BarPass, Original_Text1, Original_Text2, Original_Number1, Original_Tick1, Original_Tick2, Original_Tick3, Original_Tick4, Original_Tick5, Original_Tick6, Original_Residsize, Original_ID);
        }

        [HelpKeyword("vs.data.TableAdapter"), DataObjectMethod(DataObjectMethodType.Update, true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int Update(string Shop_Name, string Shop_Phone, string Shop_Address, string Shop_Mail, string Shop_Pic, string Shop_WebSite, string Shoar, string License_Name, string License_Family, string Licence_Phone, string Password_1, int? Faktorshomar, string BarPass, string Text1, string Text2, double? Number1, bool? Tick1, bool? Tick2, bool? Tick3, bool? Tick4, bool? Tick5, bool? Tick6, string Residsize, int Original_ID, string Original_Shop_Name, string Original_Shop_Phone, string Original_Shop_Address, string Original_Shop_Mail, string Original_Shop_Pic, string Original_Shop_WebSite, string Original_Shoar, string Original_License_Name, string Original_License_Family, string Original_Licence_Phone, string Original_Password_1, int? Original_Faktorshomar, string Original_BarPass, string Original_Text1, string Original_Text2, double? Original_Number1, bool? Original_Tick1, bool? Original_Tick2, bool? Original_Tick3, bool? Original_Tick4, bool? Original_Tick5, bool? Original_Tick6, string Original_Residsize, int ID)
        {
            int num2;
            if (Shop_Name == null)
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0].Value = Shop_Name;
            }
            if (Shop_Phone == null)
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[1].Value = Shop_Phone;
            }
            if (Shop_Address == null)
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[2].Value = Shop_Address;
            }
            if (Shop_Mail == null)
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[3].Value = Shop_Mail;
            }
            if (Shop_Pic == null)
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[4].Value = Shop_Pic;
            }
            if (Shop_WebSite == null)
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[5].Value = Shop_WebSite;
            }
            if (Shoar == null)
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[6].Value = Shoar;
            }
            if (License_Name == null)
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[7].Value = License_Name;
            }
            if (License_Family == null)
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[8].Value = License_Family;
            }
            if (Licence_Phone == null)
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[9].Value = Licence_Phone;
            }
            if (Password_1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[10].Value = Password_1;
            }
            if (Faktorshomar.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = Faktorshomar.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[11].Value = DBNull.Value;
            }
            if (BarPass == null)
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[12].Value = BarPass;
            }
            if (Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[13].Value = Text1;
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
            if (Tick3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = Tick3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x12].Value = DBNull.Value;
            }
            if (Tick4.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = Tick4.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x13].Value = DBNull.Value;
            }
            if (Tick5.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = Tick5.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[20].Value = DBNull.Value;
            }
            if (Tick6.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = Tick6.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x15].Value = DBNull.Value;
            }
            if (Residsize == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x16].Value = Residsize;
            }
            this.Adapter.UpdateCommand.Parameters[0x17].Value = Original_ID;
            if (Original_Shop_Name == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x19].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x18].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x19].Value = Original_Shop_Name;
            }
            if (Original_Shop_Phone == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1a].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1b].Value = Original_Shop_Phone;
            }
            if (Original_Shop_Address == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x1c].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1d].Value = Original_Shop_Address;
            }
            if (Original_Shop_Mail == null)
            {
                this.Adapter.UpdateCommand.Parameters[30].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[30].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x1f].Value = Original_Shop_Mail;
            }
            if (Original_Shop_Pic == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x20].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x21].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x20].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x21].Value = Original_Shop_Pic;
            }
            if (Original_Shop_WebSite == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x22].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x23].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x22].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x23].Value = Original_Shop_WebSite;
            }
            if (Original_Shoar == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x24].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x25].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x24].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x25].Value = Original_Shoar;
            }
            if (Original_License_Name == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x26].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x27].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x26].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x27].Value = Original_License_Name;
            }
            if (Original_License_Family == null)
            {
                this.Adapter.UpdateCommand.Parameters[40].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x29].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[40].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x29].Value = Original_License_Family;
            }
            if (Original_Licence_Phone == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2a].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2b].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2a].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2b].Value = Original_Licence_Phone;
            }
            if (Original_Password_1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x2c].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2d].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2c].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2d].Value = Original_Password_1;
            }
            if (Original_Faktorshomar.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x2e].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x2f].Value = Original_Faktorshomar.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x2e].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x2f].Value = DBNull.Value;
            }
            if (Original_BarPass == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x30].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x31].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x30].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x31].Value = Original_BarPass;
            }
            if (Original_Text1 == null)
            {
                this.Adapter.UpdateCommand.Parameters[50].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x33].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[50].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x33].Value = Original_Text1;
            }
            if (Original_Text2 == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x34].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x35].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x34].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x35].Value = Original_Text2;
            }
            if (Original_Number1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x36].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x37].Value = Original_Number1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x36].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x37].Value = DBNull.Value;
            }
            if (Original_Tick1.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x38].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x39].Value = Original_Tick1.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x38].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x39].Value = DBNull.Value;
            }
            if (Original_Tick2.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x3a].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x3b].Value = Original_Tick2.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x3a].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x3b].Value = DBNull.Value;
            }
            if (Original_Tick3.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[60].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x3d].Value = Original_Tick3.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[60].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x3d].Value = DBNull.Value;
            }
            if (Original_Tick4.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x3e].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x3f].Value = Original_Tick4.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x3e].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x3f].Value = DBNull.Value;
            }
            if (Original_Tick5.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x40].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x41].Value = Original_Tick5.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x40].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x41].Value = DBNull.Value;
            }
            if (Original_Tick6.HasValue)
            {
                this.Adapter.UpdateCommand.Parameters[0x42].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x43].Value = Original_Tick6.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x42].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x43].Value = DBNull.Value;
            }
            if (Original_Residsize == null)
            {
                this.Adapter.UpdateCommand.Parameters[0x44].Value = 1;
                this.Adapter.UpdateCommand.Parameters[0x45].Value = DBNull.Value;
            }
            else
            {
                this.Adapter.UpdateCommand.Parameters[0x44].Value = 0;
                this.Adapter.UpdateCommand.Parameters[0x45].Value = Original_Residsize;
            }
            this.Adapter.UpdateCommand.Parameters[70].Value = ID;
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

