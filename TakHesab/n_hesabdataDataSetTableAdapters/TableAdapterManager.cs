namespace TakHesab.n_hesabdataDataSetTableAdapters
{
    using System;
    using System.CodeDom.Compiler;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.Design;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using System.Diagnostics;
    using System.Runtime.InteropServices;
    using TakHesab;

    [DesignerCategory("code"), ToolboxItem(true), Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), HelpKeyword("vs.data.TableAdapterManager")]
    public class TableAdapterManager : Component
    {
        private bool bool_0;
        private TakHesab.n_hesabdataDataSetTableAdapters.ComgroupTableAdapter comgroupTableAdapter_0;
        private TakHesab.n_hesabdataDataSetTableAdapters.faktorkharidTableAdapter faktorkharidTableAdapter_0;
        private IDbConnection idbConnection_0;
        private TakHesab.n_hesabdataDataSetTableAdapters.khadamatTableAdapter khadamatTableAdapter_0;
        private TakHesab.n_hesabdataDataSetTableAdapters.shfaktorTableAdapter shfaktorTableAdapter_0;
        private TakHesab.n_hesabdataDataSetTableAdapters.tovzihpishTableAdapter tovzihpishTableAdapter_0;
        private UpdateOrderOption updateOrderOption_0;
        private TakHesab.n_hesabdataDataSetTableAdapters.usersettingTableAdapter usersettingTableAdapter_0;

        public TableAdapterManager()
        {
            Class16.AhRyqQNzr6TmT();
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        protected virtual bool MatchTableAdapterConnection(IDbConnection inputConnection)
        {
            return ((this.idbConnection_0 != null) || (((this.Connection == null) || (inputConnection == null)) || string.Equals(this.Connection.ConnectionString, inputConnection.ConnectionString, StringComparison.Ordinal)));
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private int method_0(n_hesabdataDataSet n_hesabdataDataSet_0, List<DataRow> list_0, List<DataRow> list_1)
        {
            int num = 0;
            if (this.comgroupTableAdapter_0 != null)
            {
                DataRow[] rowArray = n_hesabdataDataSet_0.Comgroup.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray = this.method_3(rowArray, list_1);
                if ((rowArray != null) && (0 < rowArray.Length))
                {
                    num += this.comgroupTableAdapter_0.Update(rowArray);
                    list_0.AddRange(rowArray);
                }
            }
            if (this.khadamatTableAdapter_0 != null)
            {
                DataRow[] rowArray2 = n_hesabdataDataSet_0.khadamat.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray2 = this.method_3(rowArray2, list_1);
                if ((rowArray2 != null) && (0 < rowArray2.Length))
                {
                    num += this.khadamatTableAdapter_0.Update(rowArray2);
                    list_0.AddRange(rowArray2);
                }
            }
            if (this.usersettingTableAdapter_0 != null)
            {
                DataRow[] rowArray3 = n_hesabdataDataSet_0.usersetting.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray3 = this.method_3(rowArray3, list_1);
                if ((rowArray3 != null) && (0 < rowArray3.Length))
                {
                    num += this.usersettingTableAdapter_0.Update(rowArray3);
                    list_0.AddRange(rowArray3);
                }
            }
            if (this.faktorkharidTableAdapter_0 != null)
            {
                DataRow[] rowArray4 = n_hesabdataDataSet_0.faktorkharid.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray4 = this.method_3(rowArray4, list_1);
                if ((rowArray4 != null) && (0 < rowArray4.Length))
                {
                    num += this.faktorkharidTableAdapter_0.Update(rowArray4);
                    list_0.AddRange(rowArray4);
                }
            }
            if (this.shfaktorTableAdapter_0 != null)
            {
                DataRow[] rowArray5 = n_hesabdataDataSet_0.shfaktor.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray5 = this.method_3(rowArray5, list_1);
                if ((rowArray5 != null) && (0 < rowArray5.Length))
                {
                    num += this.shfaktorTableAdapter_0.Update(rowArray5);
                    list_0.AddRange(rowArray5);
                }
            }
            if (this.tovzihpishTableAdapter_0 != null)
            {
                DataRow[] rowArray6 = n_hesabdataDataSet_0.tovzihpish.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray6 = this.method_3(rowArray6, list_1);
                if ((rowArray6 != null) && (0 < rowArray6.Length))
                {
                    num += this.tovzihpishTableAdapter_0.Update(rowArray6);
                    list_0.AddRange(rowArray6);
                }
            }
            return num;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private int method_1(n_hesabdataDataSet n_hesabdataDataSet_0, List<DataRow> list_0)
        {
            int num = 0;
            if (this.comgroupTableAdapter_0 != null)
            {
                DataRow[] dataRows = n_hesabdataDataSet_0.Comgroup.Select(null, null, DataViewRowState.Added);
                if ((dataRows != null) && (0 < dataRows.Length))
                {
                    num += this.comgroupTableAdapter_0.Update(dataRows);
                    list_0.AddRange(dataRows);
                }
            }
            if (this.khadamatTableAdapter_0 != null)
            {
                DataRow[] rowArray2 = n_hesabdataDataSet_0.khadamat.Select(null, null, DataViewRowState.Added);
                if ((rowArray2 != null) && (0 < rowArray2.Length))
                {
                    num += this.khadamatTableAdapter_0.Update(rowArray2);
                    list_0.AddRange(rowArray2);
                }
            }
            if (this.usersettingTableAdapter_0 != null)
            {
                DataRow[] rowArray3 = n_hesabdataDataSet_0.usersetting.Select(null, null, DataViewRowState.Added);
                if ((rowArray3 != null) && (0 < rowArray3.Length))
                {
                    num += this.usersettingTableAdapter_0.Update(rowArray3);
                    list_0.AddRange(rowArray3);
                }
            }
            if (this.faktorkharidTableAdapter_0 != null)
            {
                DataRow[] rowArray4 = n_hesabdataDataSet_0.faktorkharid.Select(null, null, DataViewRowState.Added);
                if ((rowArray4 != null) && (0 < rowArray4.Length))
                {
                    num += this.faktorkharidTableAdapter_0.Update(rowArray4);
                    list_0.AddRange(rowArray4);
                }
            }
            if (this.shfaktorTableAdapter_0 != null)
            {
                DataRow[] rowArray5 = n_hesabdataDataSet_0.shfaktor.Select(null, null, DataViewRowState.Added);
                if ((rowArray5 != null) && (0 < rowArray5.Length))
                {
                    num += this.shfaktorTableAdapter_0.Update(rowArray5);
                    list_0.AddRange(rowArray5);
                }
            }
            if (this.tovzihpishTableAdapter_0 != null)
            {
                DataRow[] rowArray6 = n_hesabdataDataSet_0.tovzihpish.Select(null, null, DataViewRowState.Added);
                if ((rowArray6 != null) && (0 < rowArray6.Length))
                {
                    num += this.tovzihpishTableAdapter_0.Update(rowArray6);
                    list_0.AddRange(rowArray6);
                }
            }
            return num;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private int method_2(n_hesabdataDataSet n_hesabdataDataSet_0, List<DataRow> list_0)
        {
            int num = 0;
            if (this.tovzihpishTableAdapter_0 != null)
            {
                DataRow[] dataRows = n_hesabdataDataSet_0.tovzihpish.Select(null, null, DataViewRowState.Deleted);
                if ((dataRows != null) && (0 < dataRows.Length))
                {
                    num += this.tovzihpishTableAdapter_0.Update(dataRows);
                    list_0.AddRange(dataRows);
                }
            }
            if (this.shfaktorTableAdapter_0 != null)
            {
                DataRow[] rowArray2 = n_hesabdataDataSet_0.shfaktor.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray2 != null) && (0 < rowArray2.Length))
                {
                    num += this.shfaktorTableAdapter_0.Update(rowArray2);
                    list_0.AddRange(rowArray2);
                }
            }
            if (this.faktorkharidTableAdapter_0 != null)
            {
                DataRow[] rowArray3 = n_hesabdataDataSet_0.faktorkharid.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray3 != null) && (0 < rowArray3.Length))
                {
                    num += this.faktorkharidTableAdapter_0.Update(rowArray3);
                    list_0.AddRange(rowArray3);
                }
            }
            if (this.usersettingTableAdapter_0 != null)
            {
                DataRow[] rowArray4 = n_hesabdataDataSet_0.usersetting.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray4 != null) && (0 < rowArray4.Length))
                {
                    num += this.usersettingTableAdapter_0.Update(rowArray4);
                    list_0.AddRange(rowArray4);
                }
            }
            if (this.khadamatTableAdapter_0 != null)
            {
                DataRow[] rowArray5 = n_hesabdataDataSet_0.khadamat.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray5 != null) && (0 < rowArray5.Length))
                {
                    num += this.khadamatTableAdapter_0.Update(rowArray5);
                    list_0.AddRange(rowArray5);
                }
            }
            if (this.comgroupTableAdapter_0 != null)
            {
                DataRow[] rowArray6 = n_hesabdataDataSet_0.Comgroup.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray6 != null) && (0 < rowArray6.Length))
                {
                    num += this.comgroupTableAdapter_0.Update(rowArray6);
                    list_0.AddRange(rowArray6);
                }
            }
            return num;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        private DataRow[] method_3(DataRow[] dataRow_0, List<DataRow> list_0)
        {
            if ((dataRow_0 == null) || (dataRow_0.Length < 1))
            {
                return dataRow_0;
            }
            if ((list_0 == null) || (list_0.Count < 1))
            {
                return dataRow_0;
            }
            List<DataRow> list = new List<DataRow>();
            for (int i = 0; i < dataRow_0.Length; i++)
            {
                DataRow item = dataRow_0[i];
                if (!list_0.Contains(item))
                {
                    list.Add(item);
                }
            }
            return list.ToArray();
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        protected virtual void SortSelfReferenceRows(DataRow[] rows, DataRelation relation, bool childFirst)
        {
            Array.Sort<DataRow>(rows, new Class11(relation, childFirst));
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int UpdateAll(n_hesabdataDataSet dataSet)
        {
            if (dataSet == null)
            {
                throw new ArgumentNullException("dataSet");
            }
            if (!dataSet.HasChanges())
            {
                return 0;
            }
            if ((this.comgroupTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.comgroupTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.khadamatTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.khadamatTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.usersettingTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.usersettingTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.faktorkharidTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.faktorkharidTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.shfaktorTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.shfaktorTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.tovzihpishTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.tovzihpishTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            IDbConnection connection = this.Connection;
            if (connection == null)
            {
                throw new ApplicationException("TableAdapterManager contains no connection information. Set each TableAdapterManager TableAdapter property to a valid TableAdapter instance.");
            }
            bool flag = false;
            if ((connection.State & ConnectionState.Broken) == ConnectionState.Broken)
            {
                connection.Close();
            }
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
                flag = true;
            }
            IDbTransaction transaction = connection.BeginTransaction();
            if (transaction == null)
            {
                throw new ApplicationException("The transaction cannot begin. The current data connection does not support transactions or the current state is not allowing the transaction to begin.");
            }
            List<DataRow> list = new List<DataRow>();
            List<DataRow> list2 = new List<DataRow>();
            List<DataAdapter> list3 = new List<DataAdapter>();
            Dictionary<object, IDbConnection> dictionary = new Dictionary<object, IDbConnection>();
            int num = 0;
            DataSet set = null;
            if (this.BackupDataSetBeforeUpdate)
            {
                set = new DataSet();
                set.Merge(dataSet);
            }
            try
            {
                if (this.comgroupTableAdapter_0 != null)
                {
                    dictionary.Add(this.comgroupTableAdapter_0, this.comgroupTableAdapter_0.SqlConnection_0);
                    this.comgroupTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.comgroupTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.comgroupTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.comgroupTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.comgroupTableAdapter_0.Adapter);
                    }
                }
                if (this.khadamatTableAdapter_0 != null)
                {
                    dictionary.Add(this.khadamatTableAdapter_0, this.khadamatTableAdapter_0.SqlConnection_0);
                    this.khadamatTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.khadamatTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.khadamatTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.khadamatTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.khadamatTableAdapter_0.Adapter);
                    }
                }
                if (this.usersettingTableAdapter_0 != null)
                {
                    dictionary.Add(this.usersettingTableAdapter_0, this.usersettingTableAdapter_0.SqlConnection_0);
                    this.usersettingTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.usersettingTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.usersettingTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.usersettingTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.usersettingTableAdapter_0.Adapter);
                    }
                }
                if (this.faktorkharidTableAdapter_0 != null)
                {
                    dictionary.Add(this.faktorkharidTableAdapter_0, this.faktorkharidTableAdapter_0.SqlConnection_0);
                    this.faktorkharidTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.faktorkharidTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.faktorkharidTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.faktorkharidTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.faktorkharidTableAdapter_0.Adapter);
                    }
                }
                if (this.shfaktorTableAdapter_0 != null)
                {
                    dictionary.Add(this.shfaktorTableAdapter_0, this.shfaktorTableAdapter_0.SqlConnection_0);
                    this.shfaktorTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.shfaktorTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.shfaktorTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.shfaktorTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.shfaktorTableAdapter_0.Adapter);
                    }
                }
                if (this.tovzihpishTableAdapter_0 != null)
                {
                    dictionary.Add(this.tovzihpishTableAdapter_0, this.tovzihpishTableAdapter_0.SqlConnection_0);
                    this.tovzihpishTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.tovzihpishTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.tovzihpishTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.tovzihpishTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.tovzihpishTableAdapter_0.Adapter);
                    }
                }
                if (this.UpdateOrder == UpdateOrderOption.UpdateInsertDelete)
                {
                    num += this.method_0(dataSet, list, list2);
                    num += this.method_1(dataSet, list2);
                }
                else
                {
                    num += this.method_1(dataSet, list2);
                    num += this.method_0(dataSet, list, list2);
                }
                num += this.method_2(dataSet, list);
                transaction.Commit();
                if (0 < list2.Count)
                {
                    DataRow[] array = new DataRow[list2.Count];
                    list2.CopyTo(array);
                    for (int i = 0; i < array.Length; i++)
                    {
                        array[i].AcceptChanges();
                    }
                }
                if (0 < list.Count)
                {
                    DataRow[] rowArray2 = new DataRow[list.Count];
                    list.CopyTo(rowArray2);
                    for (int j = 0; j < rowArray2.Length; j++)
                    {
                        rowArray2[j].AcceptChanges();
                    }
                }
                return num;
            }
            catch (Exception exception)
            {
                transaction.Rollback();
                if (this.BackupDataSetBeforeUpdate)
                {
                    dataSet.Clear();
                    dataSet.Merge(set);
                }
                else if (0 < list2.Count)
                {
                    DataRow[] rowArray3 = new DataRow[list2.Count];
                    list2.CopyTo(rowArray3);
                    for (int k = 0; k < rowArray3.Length; k++)
                    {
                        DataRow row3 = rowArray3[k];
                        row3.AcceptChanges();
                        row3.SetAdded();
                    }
                }
                throw exception;
            }
            finally
            {
                if (flag)
                {
                    connection.Close();
                }
                if (this.comgroupTableAdapter_0 != null)
                {
                    this.comgroupTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.comgroupTableAdapter_0];
                    this.comgroupTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.khadamatTableAdapter_0 != null)
                {
                    this.khadamatTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.khadamatTableAdapter_0];
                    this.khadamatTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.usersettingTableAdapter_0 != null)
                {
                    this.usersettingTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.usersettingTableAdapter_0];
                    this.usersettingTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.faktorkharidTableAdapter_0 != null)
                {
                    this.faktorkharidTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.faktorkharidTableAdapter_0];
                    this.faktorkharidTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.shfaktorTableAdapter_0 != null)
                {
                    this.shfaktorTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.shfaktorTableAdapter_0];
                    this.shfaktorTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.tovzihpishTableAdapter_0 != null)
                {
                    this.tovzihpishTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.tovzihpishTableAdapter_0];
                    this.tovzihpishTableAdapter_0.SqlTransaction_0 = null;
                }
                if (0 < list3.Count)
                {
                    DataAdapter[] adapterArray = new DataAdapter[list3.Count];
                    list3.CopyTo(adapterArray);
                    for (int m = 0; m < adapterArray.Length; m++)
                    {
                        DataAdapter adapter = adapterArray[m];
                        adapter.AcceptChangesDuringUpdate = true;
                    }
                }
            }
            return num;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public bool BackupDataSetBeforeUpdate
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

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.n_hesabdataDataSetTableAdapters.ComgroupTableAdapter ComgroupTableAdapter
        {
            get
            {
                return this.comgroupTableAdapter_0;
            }
            set
            {
                this.comgroupTableAdapter_0 = value;
            }
        }

        [Browsable(false), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public IDbConnection Connection
        {
            get
            {
                if (this.idbConnection_0 != null)
                {
                    return this.idbConnection_0;
                }
                if ((this.comgroupTableAdapter_0 != null) && (this.comgroupTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.comgroupTableAdapter_0.SqlConnection_0;
                }
                if ((this.khadamatTableAdapter_0 != null) && (this.khadamatTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.khadamatTableAdapter_0.SqlConnection_0;
                }
                if ((this.usersettingTableAdapter_0 != null) && (this.usersettingTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.usersettingTableAdapter_0.SqlConnection_0;
                }
                if ((this.faktorkharidTableAdapter_0 != null) && (this.faktorkharidTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.faktorkharidTableAdapter_0.SqlConnection_0;
                }
                if ((this.shfaktorTableAdapter_0 != null) && (this.shfaktorTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.shfaktorTableAdapter_0.SqlConnection_0;
                }
                if ((this.tovzihpishTableAdapter_0 != null) && (this.tovzihpishTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.tovzihpishTableAdapter_0.SqlConnection_0;
                }
                return null;
            }
            set
            {
                this.idbConnection_0 = value;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.n_hesabdataDataSetTableAdapters.faktorkharidTableAdapter faktorkharidTableAdapter
        {
            get
            {
                return this.faktorkharidTableAdapter_0;
            }
            set
            {
                this.faktorkharidTableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.n_hesabdataDataSetTableAdapters.khadamatTableAdapter khadamatTableAdapter
        {
            get
            {
                return this.khadamatTableAdapter_0;
            }
            set
            {
                this.khadamatTableAdapter_0 = value;
            }
        }

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public TakHesab.n_hesabdataDataSetTableAdapters.shfaktorTableAdapter shfaktorTableAdapter
        {
            get
            {
                return this.shfaktorTableAdapter_0;
            }
            set
            {
                this.shfaktorTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Browsable(false)]
        public int TableAdapterInstanceCount
        {
            get
            {
                int num = 0;
                if (this.comgroupTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.khadamatTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.usersettingTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.faktorkharidTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.shfaktorTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.tovzihpishTableAdapter_0 != null)
                {
                    num++;
                }
                return num;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.n_hesabdataDataSetTableAdapters.tovzihpishTableAdapter tovzihpishTableAdapter
        {
            get
            {
                return this.tovzihpishTableAdapter_0;
            }
            set
            {
                this.tovzihpishTableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public UpdateOrderOption UpdateOrder
        {
            get
            {
                return this.updateOrderOption_0;
            }
            set
            {
                this.updateOrderOption_0 = value;
            }
        }

        [DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.n_hesabdataDataSetTableAdapters.usersettingTableAdapter usersettingTableAdapter
        {
            get
            {
                return this.usersettingTableAdapter_0;
            }
            set
            {
                this.usersettingTableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private class Class11 : IComparer<DataRow>
        {
            private DataRelation dataRelation_0;
            private int int_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            internal Class11(DataRelation dataRelation_1, bool bool_0)
            {
                Class16.AhRyqQNzr6TmT();
                this.dataRelation_0 = dataRelation_1;
                if (bool_0)
                {
                    this.int_0 = -1;
                }
                else
                {
                    this.int_0 = 1;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Compare(DataRow x, DataRow y)
            {
                if (object.ReferenceEquals(x, y))
                {
                    return 0;
                }
                if (x == null)
                {
                    return -1;
                }
                if (y != null)
                {
                    int num = 0;
                    DataRow objA = this.ojkVdWywmH(x, out num);
                    int num2 = 0;
                    DataRow objB = this.ojkVdWywmH(y, out num2);
                    if (object.ReferenceEquals(objA, objB))
                    {
                        return (this.int_0 * num.CompareTo(num2));
                    }
                    if (objA.Table.Rows.IndexOf(objA) < objB.Table.Rows.IndexOf(objB))
                    {
                        return -1;
                    }
                }
                return 1;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private DataRow ojkVdWywmH(DataRow dataRow_0, out int int_1)
            {
                DataRow row2;
                DataRow row = dataRow_0;
                int_1 = 0;
                IDictionary<DataRow, DataRow> dictionary = new Dictionary<DataRow, DataRow>();
                dictionary[dataRow_0] = dataRow_0;
                for (row2 = dataRow_0.GetParentRow(this.dataRelation_0, DataRowVersion.Default); row2 != null; row2 = row2.GetParentRow(this.dataRelation_0, DataRowVersion.Default))
                {
                    if (dictionary.ContainsKey(row2))
                    {
                        break;
                    }
                    int_1++;
                    row = row2;
                    dictionary[row2] = row2;
                }
                if (int_1 == 0)
                {
                    dictionary.Clear();
                    dictionary[dataRow_0] = dataRow_0;
                    for (row2 = dataRow_0.GetParentRow(this.dataRelation_0, DataRowVersion.Original); row2 != null; row2 = row2.GetParentRow(this.dataRelation_0, DataRowVersion.Original))
                    {
                        if (dictionary.ContainsKey(row2))
                        {
                            return row;
                        }
                        int_1++;
                        row = row2;
                        dictionary[row2] = row2;
                    }
                }
                return row;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public enum UpdateOrderOption
        {
            InsertUpdateDelete,
            UpdateInsertDelete
        }
    }
}

