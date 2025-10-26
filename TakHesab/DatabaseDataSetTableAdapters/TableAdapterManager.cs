namespace TakHesab.DatabaseDataSetTableAdapters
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

    [Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), ToolboxItem(true), DesignerCategory("code"), HelpKeyword("vs.data.TableAdapterManager")]
    public class TableAdapterManager : Component
    {
        private TakHesab.DatabaseDataSetTableAdapters.AccessoryinfoTableAdapter accessoryinfoTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.Bedehkar_BestankarTableAdapter bedehkar_BestankarTableAdapter_0;
        private bool bool_0;
        private TakHesab.DatabaseDataSetTableAdapters.Cash1TableAdapter cash1TableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.CashAccountTableAdapter cashAccountTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.ComponentTableAdapter componentTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.Computer1TableAdapter computer1TableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.Computer2TableAdapter computer2TableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.Computer3TableAdapter computer3TableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.ComputerTableAdapter computerTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.CostsTableAdapter costsTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.CustomersTableAdapter customersTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.FaktorRepairsTableAdapter faktorRepairsTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.FaktorTabelTableAdapter faktorTabelTableAdapter_0;
        private GClass10 gclass10_0;
        private GClass11 gclass11_0;
        private GClass12 gclass12_0;
        private GClass5 gclass5_0;
        private GClass6 gclass6_0;
        private GClass7 gclass7_0;
        private GClass8 gclass8_0;
        private GClass9 gclass9_0;
        private IDbConnection idbConnection_0;
        private TakHesab.DatabaseDataSetTableAdapters.IDFaktorfarTableAdapter idfaktorfarTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.LaptopTableAdapter laptopTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.LiabilityCreditTableAdapter liabilityCreditTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.LoosTTableAdapter loosTTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.MobileTypeTableAdapter mobileTypeTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.MonitorTableAdapter monitorTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.OrdersTableAdapter ordersTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.OthersetTableAdapter othersetTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.ProbleminfoTableAdapter probleminfoTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.ProblemsinfoTableAdapter problemsinfoTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.RegisterTTableAdapter registerTTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.RepairmanTableAdapter repairmanTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.ResidTextTableAdapter residTextTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.ServiceinfoTableAdapter serviceinfoTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.SetmodelTableAdapter setmodelTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.SettypeTableAdapter settypeTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.ShopTableAdapter shopTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.SoodcomTableAdapter soodcomTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.SowtitasviriTableAdapter sowtitasviriTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.TelephoneTableAdapter telephoneTableAdapter_0;
        private TakHesab.DatabaseDataSetTableAdapters.TelevisionTableAdapter televisionTableAdapter_0;
        private UpdateOrderOption updateOrderOption_0;

        public TableAdapterManager()
        {
            Class16.AhRyqQNzr6TmT();
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        protected virtual bool MatchTableAdapterConnection(IDbConnection inputConnection)
        {
            return ((this.idbConnection_0 != null) || (((this.Connection == null) || (inputConnection == null)) || string.Equals(this.Connection.ConnectionString, inputConnection.ConnectionString, StringComparison.Ordinal)));
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        private int method_0(DatabaseDataSet databaseDataSet_0, List<DataRow> list_0, List<DataRow> list_1)
        {
            int num = 0;
            if (this.accessoryinfoTableAdapter_0 != null)
            {
                DataRow[] rowArray = databaseDataSet_0.Accessoryinfo.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray = this.method_3(rowArray, list_1);
                if ((rowArray != null) && (0 < rowArray.Length))
                {
                    num += this.accessoryinfoTableAdapter_0.Update(rowArray);
                    list_0.AddRange(rowArray);
                }
            }
            if (this.settypeTableAdapter_0 != null)
            {
                DataRow[] rowArray2 = databaseDataSet_0.Settype.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray2 = this.method_3(rowArray2, list_1);
                if ((rowArray2 != null) && (0 < rowArray2.Length))
                {
                    num += this.settypeTableAdapter_0.Update(rowArray2);
                    list_0.AddRange(rowArray2);
                }
            }
            if (this.shopTableAdapter_0 != null)
            {
                DataRow[] rowArray3 = databaseDataSet_0.Shop.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray3 = this.method_3(rowArray3, list_1);
                if ((rowArray3 != null) && (0 < rowArray3.Length))
                {
                    num += this.shopTableAdapter_0.Update(rowArray3);
                    list_0.AddRange(rowArray3);
                }
            }
            if (this.soodcomTableAdapter_0 != null)
            {
                DataRow[] rowArray4 = databaseDataSet_0.Soodcom.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray4 = this.method_3(rowArray4, list_1);
                if ((rowArray4 != null) && (0 < rowArray4.Length))
                {
                    num += this.soodcomTableAdapter_0.Update(rowArray4);
                    list_0.AddRange(rowArray4);
                }
            }
            if (this.sowtitasviriTableAdapter_0 != null)
            {
                DataRow[] rowArray5 = databaseDataSet_0.Sowtitasviri.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray5 = this.method_3(rowArray5, list_1);
                if ((rowArray5 != null) && (0 < rowArray5.Length))
                {
                    num += this.sowtitasviriTableAdapter_0.Update(rowArray5);
                    list_0.AddRange(rowArray5);
                }
            }
            if (this.telephoneTableAdapter_0 != null)
            {
                DataRow[] rowArray6 = databaseDataSet_0.Telephone.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray6 = this.method_3(rowArray6, list_1);
                if ((rowArray6 != null) && (0 < rowArray6.Length))
                {
                    num += this.telephoneTableAdapter_0.Update(rowArray6);
                    list_0.AddRange(rowArray6);
                }
            }
            if (this.televisionTableAdapter_0 != null)
            {
                DataRow[] rowArray7 = databaseDataSet_0.Television.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray7 = this.method_3(rowArray7, list_1);
                if ((rowArray7 != null) && (0 < rowArray7.Length))
                {
                    num += this.televisionTableAdapter_0.Update(rowArray7);
                    list_0.AddRange(rowArray7);
                }
            }
            if (this.gclass8_0 != null)
            {
                DataRow[] rowArray8 = databaseDataSet_0.ZTabel1.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray8 = this.method_3(rowArray8, list_1);
                if ((rowArray8 != null) && (0 < rowArray8.Length))
                {
                    num += this.gclass8_0.Update(rowArray8);
                    list_0.AddRange(rowArray8);
                }
            }
            if (this.gclass9_0 != null)
            {
                DataRow[] rowArray9 = databaseDataSet_0.ZTabel2.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray9 = this.method_3(rowArray9, list_1);
                if ((rowArray9 != null) && (0 < rowArray9.Length))
                {
                    num += this.gclass9_0.Update(rowArray9);
                    list_0.AddRange(rowArray9);
                }
            }
            if (this.gclass10_0 != null)
            {
                DataRow[] rowArray10 = databaseDataSet_0.ZTabel3.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray10 = this.method_3(rowArray10, list_1);
                if ((rowArray10 != null) && (0 < rowArray10.Length))
                {
                    num += this.gclass10_0.Update(rowArray10);
                    list_0.AddRange(rowArray10);
                }
            }
            if (this.gclass11_0 != null)
            {
                DataRow[] rowArray11 = databaseDataSet_0.ZTabel4.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray11 = this.method_3(rowArray11, list_1);
                if ((rowArray11 != null) && (0 < rowArray11.Length))
                {
                    num += this.gclass11_0.Update(rowArray11);
                    list_0.AddRange(rowArray11);
                }
            }
            if (this.problemsinfoTableAdapter_0 != null)
            {
                DataRow[] rowArray12 = databaseDataSet_0.Problemsinfo.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray12 = this.method_3(rowArray12, list_1);
                if ((rowArray12 != null) && (0 < rowArray12.Length))
                {
                    num += this.problemsinfoTableAdapter_0.Update(rowArray12);
                    list_0.AddRange(rowArray12);
                }
            }
            if (this.computer1TableAdapter_0 != null)
            {
                DataRow[] rowArray13 = databaseDataSet_0.Computer1.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray13 = this.method_3(rowArray13, list_1);
                if ((rowArray13 != null) && (0 < rowArray13.Length))
                {
                    num += this.computer1TableAdapter_0.Update(rowArray13);
                    list_0.AddRange(rowArray13);
                }
            }
            if (this.gclass12_0 != null)
            {
                DataRow[] rowArray14 = databaseDataSet_0.Laptop1.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray14 = this.method_3(rowArray14, list_1);
                if ((rowArray14 != null) && (0 < rowArray14.Length))
                {
                    num += this.gclass12_0.Update(rowArray14);
                    list_0.AddRange(rowArray14);
                }
            }
            if (this.laptopTableAdapter_0 != null)
            {
                DataRow[] rowArray15 = databaseDataSet_0.Laptop.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray15 = this.method_3(rowArray15, list_1);
                if ((rowArray15 != null) && (0 < rowArray15.Length))
                {
                    num += this.laptopTableAdapter_0.Update(rowArray15);
                    list_0.AddRange(rowArray15);
                }
            }
            if (this.cashAccountTableAdapter_0 != null)
            {
                DataRow[] rowArray16 = databaseDataSet_0.CashAccount.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray16 = this.method_3(rowArray16, list_1);
                if ((rowArray16 != null) && (0 < rowArray16.Length))
                {
                    num += this.cashAccountTableAdapter_0.Update(rowArray16);
                    list_0.AddRange(rowArray16);
                }
            }
            if (this.liabilityCreditTableAdapter_0 != null)
            {
                DataRow[] rowArray17 = databaseDataSet_0.LiabilityCredit.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray17 = this.method_3(rowArray17, list_1);
                if ((rowArray17 != null) && (0 < rowArray17.Length))
                {
                    num += this.liabilityCreditTableAdapter_0.Update(rowArray17);
                    list_0.AddRange(rowArray17);
                }
            }
            if (this.monitorTableAdapter_0 != null)
            {
                DataRow[] rowArray18 = databaseDataSet_0.Monitor.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray18 = this.method_3(rowArray18, list_1);
                if ((rowArray18 != null) && (0 < rowArray18.Length))
                {
                    num += this.monitorTableAdapter_0.Update(rowArray18);
                    list_0.AddRange(rowArray18);
                }
            }
            if (this.setmodelTableAdapter_0 != null)
            {
                DataRow[] rowArray19 = databaseDataSet_0.Setmodel.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray19 = this.method_3(rowArray19, list_1);
                if ((rowArray19 != null) && (0 < rowArray19.Length))
                {
                    num += this.setmodelTableAdapter_0.Update(rowArray19);
                    list_0.AddRange(rowArray19);
                }
            }
            if (this.serviceinfoTableAdapter_0 != null)
            {
                DataRow[] rowArray20 = databaseDataSet_0.Serviceinfo.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray20 = this.method_3(rowArray20, list_1);
                if ((rowArray20 != null) && (0 < rowArray20.Length))
                {
                    num += this.serviceinfoTableAdapter_0.Update(rowArray20);
                    list_0.AddRange(rowArray20);
                }
            }
            if (this.repairmanTableAdapter_0 != null)
            {
                DataRow[] rowArray21 = databaseDataSet_0.Repairman.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray21 = this.method_3(rowArray21, list_1);
                if ((rowArray21 != null) && (0 < rowArray21.Length))
                {
                    num += this.repairmanTableAdapter_0.Update(rowArray21);
                    list_0.AddRange(rowArray21);
                }
            }
            if (this.registerTTableAdapter_0 != null)
            {
                DataRow[] rowArray22 = databaseDataSet_0.RegisterT.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray22 = this.method_3(rowArray22, list_1);
                if ((rowArray22 != null) && (0 < rowArray22.Length))
                {
                    num += this.registerTTableAdapter_0.Update(rowArray22);
                    list_0.AddRange(rowArray22);
                }
            }
            if (this.bedehkar_BestankarTableAdapter_0 != null)
            {
                DataRow[] rowArray23 = databaseDataSet_0.Bedehkar_Bestankar.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray23 = this.method_3(rowArray23, list_1);
                if ((rowArray23 != null) && (0 < rowArray23.Length))
                {
                    num += this.bedehkar_BestankarTableAdapter_0.Update(rowArray23);
                    list_0.AddRange(rowArray23);
                }
            }
            if (this.cash1TableAdapter_0 != null)
            {
                DataRow[] rowArray24 = databaseDataSet_0.Cash1.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray24 = this.method_3(rowArray24, list_1);
                if ((rowArray24 != null) && (0 < rowArray24.Length))
                {
                    num += this.cash1TableAdapter_0.Update(rowArray24);
                    list_0.AddRange(rowArray24);
                }
            }
            if (this.gclass5_0 != null)
            {
                DataRow[] rowArray25 = databaseDataSet_0.Check1.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray25 = this.method_3(rowArray25, list_1);
                if ((rowArray25 != null) && (0 < rowArray25.Length))
                {
                    num += this.gclass5_0.Update(rowArray25);
                    list_0.AddRange(rowArray25);
                }
            }
            if (this.componentTableAdapter_0 != null)
            {
                DataRow[] rowArray26 = databaseDataSet_0.Component.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray26 = this.method_3(rowArray26, list_1);
                if ((rowArray26 != null) && (0 < rowArray26.Length))
                {
                    num += this.componentTableAdapter_0.Update(rowArray26);
                    list_0.AddRange(rowArray26);
                }
            }
            if (this.computerTableAdapter_0 != null)
            {
                DataRow[] rowArray27 = databaseDataSet_0.Computer.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray27 = this.method_3(rowArray27, list_1);
                if ((rowArray27 != null) && (0 < rowArray27.Length))
                {
                    num += this.computerTableAdapter_0.Update(rowArray27);
                    list_0.AddRange(rowArray27);
                }
            }
            if (this.computer2TableAdapter_0 != null)
            {
                DataRow[] rowArray28 = databaseDataSet_0.Computer2.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray28 = this.method_3(rowArray28, list_1);
                if ((rowArray28 != null) && (0 < rowArray28.Length))
                {
                    num += this.computer2TableAdapter_0.Update(rowArray28);
                    list_0.AddRange(rowArray28);
                }
            }
            if (this.computer3TableAdapter_0 != null)
            {
                DataRow[] rowArray29 = databaseDataSet_0.Computer3.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray29 = this.method_3(rowArray29, list_1);
                if ((rowArray29 != null) && (0 < rowArray29.Length))
                {
                    num += this.computer3TableAdapter_0.Update(rowArray29);
                    list_0.AddRange(rowArray29);
                }
            }
            if (this.costsTableAdapter_0 != null)
            {
                DataRow[] rowArray30 = databaseDataSet_0.Costs.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray30 = this.method_3(rowArray30, list_1);
                if ((rowArray30 != null) && (0 < rowArray30.Length))
                {
                    num += this.costsTableAdapter_0.Update(rowArray30);
                    list_0.AddRange(rowArray30);
                }
            }
            if (this.ordersTableAdapter_0 != null)
            {
                DataRow[] rowArray31 = databaseDataSet_0.Orders.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray31 = this.method_3(rowArray31, list_1);
                if ((rowArray31 != null) && (0 < rowArray31.Length))
                {
                    num += this.ordersTableAdapter_0.Update(rowArray31);
                    list_0.AddRange(rowArray31);
                }
            }
            if (this.faktorRepairsTableAdapter_0 != null)
            {
                DataRow[] rowArray32 = databaseDataSet_0.FaktorRepairs.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray32 = this.method_3(rowArray32, list_1);
                if ((rowArray32 != null) && (0 < rowArray32.Length))
                {
                    num += this.faktorRepairsTableAdapter_0.Update(rowArray32);
                    list_0.AddRange(rowArray32);
                }
            }
            if (this.faktorTabelTableAdapter_0 != null)
            {
                DataRow[] rowArray33 = databaseDataSet_0.FaktorTabel.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray33 = this.method_3(rowArray33, list_1);
                if ((rowArray33 != null) && (0 < rowArray33.Length))
                {
                    num += this.faktorTabelTableAdapter_0.Update(rowArray33);
                    list_0.AddRange(rowArray33);
                }
            }
            if (this.gclass6_0 != null)
            {
                DataRow[] rowArray34 = databaseDataSet_0.IDFaktor.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray34 = this.method_3(rowArray34, list_1);
                if ((rowArray34 != null) && (0 < rowArray34.Length))
                {
                    num += this.gclass6_0.Update(rowArray34);
                    list_0.AddRange(rowArray34);
                }
            }
            if (this.idfaktorfarTableAdapter_0 != null)
            {
                DataRow[] rowArray35 = databaseDataSet_0.GClass2_0.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray35 = this.method_3(rowArray35, list_1);
                if ((rowArray35 != null) && (0 < rowArray35.Length))
                {
                    num += this.idfaktorfarTableAdapter_0.Update(rowArray35);
                    list_0.AddRange(rowArray35);
                }
            }
            if (this.gclass7_0 != null)
            {
                DataRow[] rowArray36 = databaseDataSet_0.Laptop2.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray36 = this.method_3(rowArray36, list_1);
                if ((rowArray36 != null) && (0 < rowArray36.Length))
                {
                    num += this.gclass7_0.Update(rowArray36);
                    list_0.AddRange(rowArray36);
                }
            }
            if (this.loosTTableAdapter_0 != null)
            {
                DataRow[] rowArray37 = databaseDataSet_0.LoosT.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray37 = this.method_3(rowArray37, list_1);
                if ((rowArray37 != null) && (0 < rowArray37.Length))
                {
                    num += this.loosTTableAdapter_0.Update(rowArray37);
                    list_0.AddRange(rowArray37);
                }
            }
            if (this.mobileTypeTableAdapter_0 != null)
            {
                DataRow[] rowArray38 = databaseDataSet_0.MobileType.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray38 = this.method_3(rowArray38, list_1);
                if ((rowArray38 != null) && (0 < rowArray38.Length))
                {
                    num += this.mobileTypeTableAdapter_0.Update(rowArray38);
                    list_0.AddRange(rowArray38);
                }
            }
            if (this.othersetTableAdapter_0 != null)
            {
                DataRow[] rowArray39 = databaseDataSet_0.Otherset.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray39 = this.method_3(rowArray39, list_1);
                if ((rowArray39 != null) && (0 < rowArray39.Length))
                {
                    num += this.othersetTableAdapter_0.Update(rowArray39);
                    list_0.AddRange(rowArray39);
                }
            }
            if (this.probleminfoTableAdapter_0 != null)
            {
                DataRow[] rowArray40 = databaseDataSet_0.Probleminfo.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray40 = this.method_3(rowArray40, list_1);
                if ((rowArray40 != null) && (0 < rowArray40.Length))
                {
                    num += this.probleminfoTableAdapter_0.Update(rowArray40);
                    list_0.AddRange(rowArray40);
                }
            }
            if (this.customersTableAdapter_0 != null)
            {
                DataRow[] rowArray41 = databaseDataSet_0.Customers.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray41 = this.method_3(rowArray41, list_1);
                if ((rowArray41 != null) && (0 < rowArray41.Length))
                {
                    num += this.customersTableAdapter_0.Update(rowArray41);
                    list_0.AddRange(rowArray41);
                }
            }
            if (this.residTextTableAdapter_0 != null)
            {
                DataRow[] rowArray42 = databaseDataSet_0.ResidText.Select(null, null, DataViewRowState.ModifiedCurrent);
                rowArray42 = this.method_3(rowArray42, list_1);
                if ((rowArray42 != null) && (0 < rowArray42.Length))
                {
                    num += this.residTextTableAdapter_0.Update(rowArray42);
                    list_0.AddRange(rowArray42);
                }
            }
            return num;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private int method_1(DatabaseDataSet databaseDataSet_0, List<DataRow> list_0)
        {
            int num = 0;
            if (this.accessoryinfoTableAdapter_0 != null)
            {
                DataRow[] dataRows = databaseDataSet_0.Accessoryinfo.Select(null, null, DataViewRowState.Added);
                if ((dataRows != null) && (0 < dataRows.Length))
                {
                    num += this.accessoryinfoTableAdapter_0.Update(dataRows);
                    list_0.AddRange(dataRows);
                }
            }
            if (this.settypeTableAdapter_0 != null)
            {
                DataRow[] rowArray2 = databaseDataSet_0.Settype.Select(null, null, DataViewRowState.Added);
                if ((rowArray2 != null) && (0 < rowArray2.Length))
                {
                    num += this.settypeTableAdapter_0.Update(rowArray2);
                    list_0.AddRange(rowArray2);
                }
            }
            if (this.shopTableAdapter_0 != null)
            {
                DataRow[] rowArray3 = databaseDataSet_0.Shop.Select(null, null, DataViewRowState.Added);
                if ((rowArray3 != null) && (0 < rowArray3.Length))
                {
                    num += this.shopTableAdapter_0.Update(rowArray3);
                    list_0.AddRange(rowArray3);
                }
            }
            if (this.soodcomTableAdapter_0 != null)
            {
                DataRow[] rowArray4 = databaseDataSet_0.Soodcom.Select(null, null, DataViewRowState.Added);
                if ((rowArray4 != null) && (0 < rowArray4.Length))
                {
                    num += this.soodcomTableAdapter_0.Update(rowArray4);
                    list_0.AddRange(rowArray4);
                }
            }
            if (this.sowtitasviriTableAdapter_0 != null)
            {
                DataRow[] rowArray5 = databaseDataSet_0.Sowtitasviri.Select(null, null, DataViewRowState.Added);
                if ((rowArray5 != null) && (0 < rowArray5.Length))
                {
                    num += this.sowtitasviriTableAdapter_0.Update(rowArray5);
                    list_0.AddRange(rowArray5);
                }
            }
            if (this.telephoneTableAdapter_0 != null)
            {
                DataRow[] rowArray6 = databaseDataSet_0.Telephone.Select(null, null, DataViewRowState.Added);
                if ((rowArray6 != null) && (0 < rowArray6.Length))
                {
                    num += this.telephoneTableAdapter_0.Update(rowArray6);
                    list_0.AddRange(rowArray6);
                }
            }
            if (this.televisionTableAdapter_0 != null)
            {
                DataRow[] rowArray7 = databaseDataSet_0.Television.Select(null, null, DataViewRowState.Added);
                if ((rowArray7 != null) && (0 < rowArray7.Length))
                {
                    num += this.televisionTableAdapter_0.Update(rowArray7);
                    list_0.AddRange(rowArray7);
                }
            }
            if (this.gclass8_0 != null)
            {
                DataRow[] rowArray8 = databaseDataSet_0.ZTabel1.Select(null, null, DataViewRowState.Added);
                if ((rowArray8 != null) && (0 < rowArray8.Length))
                {
                    num += this.gclass8_0.Update(rowArray8);
                    list_0.AddRange(rowArray8);
                }
            }
            if (this.gclass9_0 != null)
            {
                DataRow[] rowArray9 = databaseDataSet_0.ZTabel2.Select(null, null, DataViewRowState.Added);
                if ((rowArray9 != null) && (0 < rowArray9.Length))
                {
                    num += this.gclass9_0.Update(rowArray9);
                    list_0.AddRange(rowArray9);
                }
            }
            if (this.gclass10_0 != null)
            {
                DataRow[] rowArray10 = databaseDataSet_0.ZTabel3.Select(null, null, DataViewRowState.Added);
                if ((rowArray10 != null) && (0 < rowArray10.Length))
                {
                    num += this.gclass10_0.Update(rowArray10);
                    list_0.AddRange(rowArray10);
                }
            }
            if (this.gclass11_0 != null)
            {
                DataRow[] rowArray11 = databaseDataSet_0.ZTabel4.Select(null, null, DataViewRowState.Added);
                if ((rowArray11 != null) && (0 < rowArray11.Length))
                {
                    num += this.gclass11_0.Update(rowArray11);
                    list_0.AddRange(rowArray11);
                }
            }
            if (this.problemsinfoTableAdapter_0 != null)
            {
                DataRow[] rowArray12 = databaseDataSet_0.Problemsinfo.Select(null, null, DataViewRowState.Added);
                if ((rowArray12 != null) && (0 < rowArray12.Length))
                {
                    num += this.problemsinfoTableAdapter_0.Update(rowArray12);
                    list_0.AddRange(rowArray12);
                }
            }
            if (this.computer1TableAdapter_0 != null)
            {
                DataRow[] rowArray13 = databaseDataSet_0.Computer1.Select(null, null, DataViewRowState.Added);
                if ((rowArray13 != null) && (0 < rowArray13.Length))
                {
                    num += this.computer1TableAdapter_0.Update(rowArray13);
                    list_0.AddRange(rowArray13);
                }
            }
            if (this.gclass12_0 != null)
            {
                DataRow[] rowArray14 = databaseDataSet_0.Laptop1.Select(null, null, DataViewRowState.Added);
                if ((rowArray14 != null) && (0 < rowArray14.Length))
                {
                    num += this.gclass12_0.Update(rowArray14);
                    list_0.AddRange(rowArray14);
                }
            }
            if (this.laptopTableAdapter_0 != null)
            {
                DataRow[] rowArray15 = databaseDataSet_0.Laptop.Select(null, null, DataViewRowState.Added);
                if ((rowArray15 != null) && (0 < rowArray15.Length))
                {
                    num += this.laptopTableAdapter_0.Update(rowArray15);
                    list_0.AddRange(rowArray15);
                }
            }
            if (this.cashAccountTableAdapter_0 != null)
            {
                DataRow[] rowArray16 = databaseDataSet_0.CashAccount.Select(null, null, DataViewRowState.Added);
                if ((rowArray16 != null) && (0 < rowArray16.Length))
                {
                    num += this.cashAccountTableAdapter_0.Update(rowArray16);
                    list_0.AddRange(rowArray16);
                }
            }
            if (this.liabilityCreditTableAdapter_0 != null)
            {
                DataRow[] rowArray17 = databaseDataSet_0.LiabilityCredit.Select(null, null, DataViewRowState.Added);
                if ((rowArray17 != null) && (0 < rowArray17.Length))
                {
                    num += this.liabilityCreditTableAdapter_0.Update(rowArray17);
                    list_0.AddRange(rowArray17);
                }
            }
            if (this.monitorTableAdapter_0 != null)
            {
                DataRow[] rowArray18 = databaseDataSet_0.Monitor.Select(null, null, DataViewRowState.Added);
                if ((rowArray18 != null) && (0 < rowArray18.Length))
                {
                    num += this.monitorTableAdapter_0.Update(rowArray18);
                    list_0.AddRange(rowArray18);
                }
            }
            if (this.setmodelTableAdapter_0 != null)
            {
                DataRow[] rowArray19 = databaseDataSet_0.Setmodel.Select(null, null, DataViewRowState.Added);
                if ((rowArray19 != null) && (0 < rowArray19.Length))
                {
                    num += this.setmodelTableAdapter_0.Update(rowArray19);
                    list_0.AddRange(rowArray19);
                }
            }
            if (this.serviceinfoTableAdapter_0 != null)
            {
                DataRow[] rowArray20 = databaseDataSet_0.Serviceinfo.Select(null, null, DataViewRowState.Added);
                if ((rowArray20 != null) && (0 < rowArray20.Length))
                {
                    num += this.serviceinfoTableAdapter_0.Update(rowArray20);
                    list_0.AddRange(rowArray20);
                }
            }
            if (this.repairmanTableAdapter_0 != null)
            {
                DataRow[] rowArray21 = databaseDataSet_0.Repairman.Select(null, null, DataViewRowState.Added);
                if ((rowArray21 != null) && (0 < rowArray21.Length))
                {
                    num += this.repairmanTableAdapter_0.Update(rowArray21);
                    list_0.AddRange(rowArray21);
                }
            }
            if (this.registerTTableAdapter_0 != null)
            {
                DataRow[] rowArray22 = databaseDataSet_0.RegisterT.Select(null, null, DataViewRowState.Added);
                if ((rowArray22 != null) && (0 < rowArray22.Length))
                {
                    num += this.registerTTableAdapter_0.Update(rowArray22);
                    list_0.AddRange(rowArray22);
                }
            }
            if (this.bedehkar_BestankarTableAdapter_0 != null)
            {
                DataRow[] rowArray23 = databaseDataSet_0.Bedehkar_Bestankar.Select(null, null, DataViewRowState.Added);
                if ((rowArray23 != null) && (0 < rowArray23.Length))
                {
                    num += this.bedehkar_BestankarTableAdapter_0.Update(rowArray23);
                    list_0.AddRange(rowArray23);
                }
            }
            if (this.cash1TableAdapter_0 != null)
            {
                DataRow[] rowArray24 = databaseDataSet_0.Cash1.Select(null, null, DataViewRowState.Added);
                if ((rowArray24 != null) && (0 < rowArray24.Length))
                {
                    num += this.cash1TableAdapter_0.Update(rowArray24);
                    list_0.AddRange(rowArray24);
                }
            }
            if (this.gclass5_0 != null)
            {
                DataRow[] rowArray25 = databaseDataSet_0.Check1.Select(null, null, DataViewRowState.Added);
                if ((rowArray25 != null) && (0 < rowArray25.Length))
                {
                    num += this.gclass5_0.Update(rowArray25);
                    list_0.AddRange(rowArray25);
                }
            }
            if (this.componentTableAdapter_0 != null)
            {
                DataRow[] rowArray26 = databaseDataSet_0.Component.Select(null, null, DataViewRowState.Added);
                if ((rowArray26 != null) && (0 < rowArray26.Length))
                {
                    num += this.componentTableAdapter_0.Update(rowArray26);
                    list_0.AddRange(rowArray26);
                }
            }
            if (this.computerTableAdapter_0 != null)
            {
                DataRow[] rowArray27 = databaseDataSet_0.Computer.Select(null, null, DataViewRowState.Added);
                if ((rowArray27 != null) && (0 < rowArray27.Length))
                {
                    num += this.computerTableAdapter_0.Update(rowArray27);
                    list_0.AddRange(rowArray27);
                }
            }
            if (this.computer2TableAdapter_0 != null)
            {
                DataRow[] rowArray28 = databaseDataSet_0.Computer2.Select(null, null, DataViewRowState.Added);
                if ((rowArray28 != null) && (0 < rowArray28.Length))
                {
                    num += this.computer2TableAdapter_0.Update(rowArray28);
                    list_0.AddRange(rowArray28);
                }
            }
            if (this.computer3TableAdapter_0 != null)
            {
                DataRow[] rowArray29 = databaseDataSet_0.Computer3.Select(null, null, DataViewRowState.Added);
                if ((rowArray29 != null) && (0 < rowArray29.Length))
                {
                    num += this.computer3TableAdapter_0.Update(rowArray29);
                    list_0.AddRange(rowArray29);
                }
            }
            if (this.costsTableAdapter_0 != null)
            {
                DataRow[] rowArray30 = databaseDataSet_0.Costs.Select(null, null, DataViewRowState.Added);
                if ((rowArray30 != null) && (0 < rowArray30.Length))
                {
                    num += this.costsTableAdapter_0.Update(rowArray30);
                    list_0.AddRange(rowArray30);
                }
            }
            if (this.ordersTableAdapter_0 != null)
            {
                DataRow[] rowArray31 = databaseDataSet_0.Orders.Select(null, null, DataViewRowState.Added);
                if ((rowArray31 != null) && (0 < rowArray31.Length))
                {
                    num += this.ordersTableAdapter_0.Update(rowArray31);
                    list_0.AddRange(rowArray31);
                }
            }
            if (this.faktorRepairsTableAdapter_0 != null)
            {
                DataRow[] rowArray32 = databaseDataSet_0.FaktorRepairs.Select(null, null, DataViewRowState.Added);
                if ((rowArray32 != null) && (0 < rowArray32.Length))
                {
                    num += this.faktorRepairsTableAdapter_0.Update(rowArray32);
                    list_0.AddRange(rowArray32);
                }
            }
            if (this.faktorTabelTableAdapter_0 != null)
            {
                DataRow[] rowArray33 = databaseDataSet_0.FaktorTabel.Select(null, null, DataViewRowState.Added);
                if ((rowArray33 != null) && (0 < rowArray33.Length))
                {
                    num += this.faktorTabelTableAdapter_0.Update(rowArray33);
                    list_0.AddRange(rowArray33);
                }
            }
            if (this.gclass6_0 != null)
            {
                DataRow[] rowArray34 = databaseDataSet_0.IDFaktor.Select(null, null, DataViewRowState.Added);
                if ((rowArray34 != null) && (0 < rowArray34.Length))
                {
                    num += this.gclass6_0.Update(rowArray34);
                    list_0.AddRange(rowArray34);
                }
            }
            if (this.idfaktorfarTableAdapter_0 != null)
            {
                DataRow[] rowArray35 = databaseDataSet_0.GClass2_0.Select(null, null, DataViewRowState.Added);
                if ((rowArray35 != null) && (0 < rowArray35.Length))
                {
                    num += this.idfaktorfarTableAdapter_0.Update(rowArray35);
                    list_0.AddRange(rowArray35);
                }
            }
            if (this.gclass7_0 != null)
            {
                DataRow[] rowArray36 = databaseDataSet_0.Laptop2.Select(null, null, DataViewRowState.Added);
                if ((rowArray36 != null) && (0 < rowArray36.Length))
                {
                    num += this.gclass7_0.Update(rowArray36);
                    list_0.AddRange(rowArray36);
                }
            }
            if (this.loosTTableAdapter_0 != null)
            {
                DataRow[] rowArray37 = databaseDataSet_0.LoosT.Select(null, null, DataViewRowState.Added);
                if ((rowArray37 != null) && (0 < rowArray37.Length))
                {
                    num += this.loosTTableAdapter_0.Update(rowArray37);
                    list_0.AddRange(rowArray37);
                }
            }
            if (this.mobileTypeTableAdapter_0 != null)
            {
                DataRow[] rowArray38 = databaseDataSet_0.MobileType.Select(null, null, DataViewRowState.Added);
                if ((rowArray38 != null) && (0 < rowArray38.Length))
                {
                    num += this.mobileTypeTableAdapter_0.Update(rowArray38);
                    list_0.AddRange(rowArray38);
                }
            }
            if (this.othersetTableAdapter_0 != null)
            {
                DataRow[] rowArray39 = databaseDataSet_0.Otherset.Select(null, null, DataViewRowState.Added);
                if ((rowArray39 != null) && (0 < rowArray39.Length))
                {
                    num += this.othersetTableAdapter_0.Update(rowArray39);
                    list_0.AddRange(rowArray39);
                }
            }
            if (this.probleminfoTableAdapter_0 != null)
            {
                DataRow[] rowArray40 = databaseDataSet_0.Probleminfo.Select(null, null, DataViewRowState.Added);
                if ((rowArray40 != null) && (0 < rowArray40.Length))
                {
                    num += this.probleminfoTableAdapter_0.Update(rowArray40);
                    list_0.AddRange(rowArray40);
                }
            }
            if (this.customersTableAdapter_0 != null)
            {
                DataRow[] rowArray41 = databaseDataSet_0.Customers.Select(null, null, DataViewRowState.Added);
                if ((rowArray41 != null) && (0 < rowArray41.Length))
                {
                    num += this.customersTableAdapter_0.Update(rowArray41);
                    list_0.AddRange(rowArray41);
                }
            }
            if (this.residTextTableAdapter_0 != null)
            {
                DataRow[] rowArray42 = databaseDataSet_0.ResidText.Select(null, null, DataViewRowState.Added);
                if ((rowArray42 != null) && (0 < rowArray42.Length))
                {
                    num += this.residTextTableAdapter_0.Update(rowArray42);
                    list_0.AddRange(rowArray42);
                }
            }
            return num;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        private int method_2(DatabaseDataSet databaseDataSet_0, List<DataRow> list_0)
        {
            int num = 0;
            if (this.residTextTableAdapter_0 != null)
            {
                DataRow[] dataRows = databaseDataSet_0.ResidText.Select(null, null, DataViewRowState.Deleted);
                if ((dataRows != null) && (0 < dataRows.Length))
                {
                    num += this.residTextTableAdapter_0.Update(dataRows);
                    list_0.AddRange(dataRows);
                }
            }
            if (this.customersTableAdapter_0 != null)
            {
                DataRow[] rowArray2 = databaseDataSet_0.Customers.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray2 != null) && (0 < rowArray2.Length))
                {
                    num += this.customersTableAdapter_0.Update(rowArray2);
                    list_0.AddRange(rowArray2);
                }
            }
            if (this.probleminfoTableAdapter_0 != null)
            {
                DataRow[] rowArray3 = databaseDataSet_0.Probleminfo.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray3 != null) && (0 < rowArray3.Length))
                {
                    num += this.probleminfoTableAdapter_0.Update(rowArray3);
                    list_0.AddRange(rowArray3);
                }
            }
            if (this.othersetTableAdapter_0 != null)
            {
                DataRow[] rowArray4 = databaseDataSet_0.Otherset.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray4 != null) && (0 < rowArray4.Length))
                {
                    num += this.othersetTableAdapter_0.Update(rowArray4);
                    list_0.AddRange(rowArray4);
                }
            }
            if (this.mobileTypeTableAdapter_0 != null)
            {
                DataRow[] rowArray5 = databaseDataSet_0.MobileType.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray5 != null) && (0 < rowArray5.Length))
                {
                    num += this.mobileTypeTableAdapter_0.Update(rowArray5);
                    list_0.AddRange(rowArray5);
                }
            }
            if (this.loosTTableAdapter_0 != null)
            {
                DataRow[] rowArray6 = databaseDataSet_0.LoosT.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray6 != null) && (0 < rowArray6.Length))
                {
                    num += this.loosTTableAdapter_0.Update(rowArray6);
                    list_0.AddRange(rowArray6);
                }
            }
            if (this.gclass7_0 != null)
            {
                DataRow[] rowArray7 = databaseDataSet_0.Laptop2.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray7 != null) && (0 < rowArray7.Length))
                {
                    num += this.gclass7_0.Update(rowArray7);
                    list_0.AddRange(rowArray7);
                }
            }
            if (this.idfaktorfarTableAdapter_0 != null)
            {
                DataRow[] rowArray8 = databaseDataSet_0.GClass2_0.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray8 != null) && (0 < rowArray8.Length))
                {
                    num += this.idfaktorfarTableAdapter_0.Update(rowArray8);
                    list_0.AddRange(rowArray8);
                }
            }
            if (this.gclass6_0 != null)
            {
                DataRow[] rowArray9 = databaseDataSet_0.IDFaktor.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray9 != null) && (0 < rowArray9.Length))
                {
                    num += this.gclass6_0.Update(rowArray9);
                    list_0.AddRange(rowArray9);
                }
            }
            if (this.faktorTabelTableAdapter_0 != null)
            {
                DataRow[] rowArray10 = databaseDataSet_0.FaktorTabel.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray10 != null) && (0 < rowArray10.Length))
                {
                    num += this.faktorTabelTableAdapter_0.Update(rowArray10);
                    list_0.AddRange(rowArray10);
                }
            }
            if (this.faktorRepairsTableAdapter_0 != null)
            {
                DataRow[] rowArray11 = databaseDataSet_0.FaktorRepairs.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray11 != null) && (0 < rowArray11.Length))
                {
                    num += this.faktorRepairsTableAdapter_0.Update(rowArray11);
                    list_0.AddRange(rowArray11);
                }
            }
            if (this.ordersTableAdapter_0 != null)
            {
                DataRow[] rowArray12 = databaseDataSet_0.Orders.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray12 != null) && (0 < rowArray12.Length))
                {
                    num += this.ordersTableAdapter_0.Update(rowArray12);
                    list_0.AddRange(rowArray12);
                }
            }
            if (this.costsTableAdapter_0 != null)
            {
                DataRow[] rowArray13 = databaseDataSet_0.Costs.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray13 != null) && (0 < rowArray13.Length))
                {
                    num += this.costsTableAdapter_0.Update(rowArray13);
                    list_0.AddRange(rowArray13);
                }
            }
            if (this.computer3TableAdapter_0 != null)
            {
                DataRow[] rowArray14 = databaseDataSet_0.Computer3.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray14 != null) && (0 < rowArray14.Length))
                {
                    num += this.computer3TableAdapter_0.Update(rowArray14);
                    list_0.AddRange(rowArray14);
                }
            }
            if (this.computer2TableAdapter_0 != null)
            {
                DataRow[] rowArray15 = databaseDataSet_0.Computer2.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray15 != null) && (0 < rowArray15.Length))
                {
                    num += this.computer2TableAdapter_0.Update(rowArray15);
                    list_0.AddRange(rowArray15);
                }
            }
            if (this.computerTableAdapter_0 != null)
            {
                DataRow[] rowArray16 = databaseDataSet_0.Computer.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray16 != null) && (0 < rowArray16.Length))
                {
                    num += this.computerTableAdapter_0.Update(rowArray16);
                    list_0.AddRange(rowArray16);
                }
            }
            if (this.componentTableAdapter_0 != null)
            {
                DataRow[] rowArray17 = databaseDataSet_0.Component.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray17 != null) && (0 < rowArray17.Length))
                {
                    num += this.componentTableAdapter_0.Update(rowArray17);
                    list_0.AddRange(rowArray17);
                }
            }
            if (this.gclass5_0 != null)
            {
                DataRow[] rowArray18 = databaseDataSet_0.Check1.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray18 != null) && (0 < rowArray18.Length))
                {
                    num += this.gclass5_0.Update(rowArray18);
                    list_0.AddRange(rowArray18);
                }
            }
            if (this.cash1TableAdapter_0 != null)
            {
                DataRow[] rowArray19 = databaseDataSet_0.Cash1.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray19 != null) && (0 < rowArray19.Length))
                {
                    num += this.cash1TableAdapter_0.Update(rowArray19);
                    list_0.AddRange(rowArray19);
                }
            }
            if (this.bedehkar_BestankarTableAdapter_0 != null)
            {
                DataRow[] rowArray20 = databaseDataSet_0.Bedehkar_Bestankar.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray20 != null) && (0 < rowArray20.Length))
                {
                    num += this.bedehkar_BestankarTableAdapter_0.Update(rowArray20);
                    list_0.AddRange(rowArray20);
                }
            }
            if (this.registerTTableAdapter_0 != null)
            {
                DataRow[] rowArray21 = databaseDataSet_0.RegisterT.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray21 != null) && (0 < rowArray21.Length))
                {
                    num += this.registerTTableAdapter_0.Update(rowArray21);
                    list_0.AddRange(rowArray21);
                }
            }
            if (this.repairmanTableAdapter_0 != null)
            {
                DataRow[] rowArray22 = databaseDataSet_0.Repairman.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray22 != null) && (0 < rowArray22.Length))
                {
                    num += this.repairmanTableAdapter_0.Update(rowArray22);
                    list_0.AddRange(rowArray22);
                }
            }
            if (this.serviceinfoTableAdapter_0 != null)
            {
                DataRow[] rowArray23 = databaseDataSet_0.Serviceinfo.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray23 != null) && (0 < rowArray23.Length))
                {
                    num += this.serviceinfoTableAdapter_0.Update(rowArray23);
                    list_0.AddRange(rowArray23);
                }
            }
            if (this.setmodelTableAdapter_0 != null)
            {
                DataRow[] rowArray24 = databaseDataSet_0.Setmodel.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray24 != null) && (0 < rowArray24.Length))
                {
                    num += this.setmodelTableAdapter_0.Update(rowArray24);
                    list_0.AddRange(rowArray24);
                }
            }
            if (this.monitorTableAdapter_0 != null)
            {
                DataRow[] rowArray25 = databaseDataSet_0.Monitor.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray25 != null) && (0 < rowArray25.Length))
                {
                    num += this.monitorTableAdapter_0.Update(rowArray25);
                    list_0.AddRange(rowArray25);
                }
            }
            if (this.liabilityCreditTableAdapter_0 != null)
            {
                DataRow[] rowArray26 = databaseDataSet_0.LiabilityCredit.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray26 != null) && (0 < rowArray26.Length))
                {
                    num += this.liabilityCreditTableAdapter_0.Update(rowArray26);
                    list_0.AddRange(rowArray26);
                }
            }
            if (this.cashAccountTableAdapter_0 != null)
            {
                DataRow[] rowArray27 = databaseDataSet_0.CashAccount.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray27 != null) && (0 < rowArray27.Length))
                {
                    num += this.cashAccountTableAdapter_0.Update(rowArray27);
                    list_0.AddRange(rowArray27);
                }
            }
            if (this.laptopTableAdapter_0 != null)
            {
                DataRow[] rowArray28 = databaseDataSet_0.Laptop.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray28 != null) && (0 < rowArray28.Length))
                {
                    num += this.laptopTableAdapter_0.Update(rowArray28);
                    list_0.AddRange(rowArray28);
                }
            }
            if (this.gclass12_0 != null)
            {
                DataRow[] rowArray29 = databaseDataSet_0.Laptop1.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray29 != null) && (0 < rowArray29.Length))
                {
                    num += this.gclass12_0.Update(rowArray29);
                    list_0.AddRange(rowArray29);
                }
            }
            if (this.computer1TableAdapter_0 != null)
            {
                DataRow[] rowArray30 = databaseDataSet_0.Computer1.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray30 != null) && (0 < rowArray30.Length))
                {
                    num += this.computer1TableAdapter_0.Update(rowArray30);
                    list_0.AddRange(rowArray30);
                }
            }
            if (this.problemsinfoTableAdapter_0 != null)
            {
                DataRow[] rowArray31 = databaseDataSet_0.Problemsinfo.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray31 != null) && (0 < rowArray31.Length))
                {
                    num += this.problemsinfoTableAdapter_0.Update(rowArray31);
                    list_0.AddRange(rowArray31);
                }
            }
            if (this.gclass11_0 != null)
            {
                DataRow[] rowArray32 = databaseDataSet_0.ZTabel4.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray32 != null) && (0 < rowArray32.Length))
                {
                    num += this.gclass11_0.Update(rowArray32);
                    list_0.AddRange(rowArray32);
                }
            }
            if (this.gclass10_0 != null)
            {
                DataRow[] rowArray33 = databaseDataSet_0.ZTabel3.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray33 != null) && (0 < rowArray33.Length))
                {
                    num += this.gclass10_0.Update(rowArray33);
                    list_0.AddRange(rowArray33);
                }
            }
            if (this.gclass9_0 != null)
            {
                DataRow[] rowArray34 = databaseDataSet_0.ZTabel2.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray34 != null) && (0 < rowArray34.Length))
                {
                    num += this.gclass9_0.Update(rowArray34);
                    list_0.AddRange(rowArray34);
                }
            }
            if (this.gclass8_0 != null)
            {
                DataRow[] rowArray35 = databaseDataSet_0.ZTabel1.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray35 != null) && (0 < rowArray35.Length))
                {
                    num += this.gclass8_0.Update(rowArray35);
                    list_0.AddRange(rowArray35);
                }
            }
            if (this.televisionTableAdapter_0 != null)
            {
                DataRow[] rowArray36 = databaseDataSet_0.Television.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray36 != null) && (0 < rowArray36.Length))
                {
                    num += this.televisionTableAdapter_0.Update(rowArray36);
                    list_0.AddRange(rowArray36);
                }
            }
            if (this.telephoneTableAdapter_0 != null)
            {
                DataRow[] rowArray37 = databaseDataSet_0.Telephone.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray37 != null) && (0 < rowArray37.Length))
                {
                    num += this.telephoneTableAdapter_0.Update(rowArray37);
                    list_0.AddRange(rowArray37);
                }
            }
            if (this.sowtitasviriTableAdapter_0 != null)
            {
                DataRow[] rowArray38 = databaseDataSet_0.Sowtitasviri.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray38 != null) && (0 < rowArray38.Length))
                {
                    num += this.sowtitasviriTableAdapter_0.Update(rowArray38);
                    list_0.AddRange(rowArray38);
                }
            }
            if (this.soodcomTableAdapter_0 != null)
            {
                DataRow[] rowArray39 = databaseDataSet_0.Soodcom.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray39 != null) && (0 < rowArray39.Length))
                {
                    num += this.soodcomTableAdapter_0.Update(rowArray39);
                    list_0.AddRange(rowArray39);
                }
            }
            if (this.shopTableAdapter_0 != null)
            {
                DataRow[] rowArray40 = databaseDataSet_0.Shop.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray40 != null) && (0 < rowArray40.Length))
                {
                    num += this.shopTableAdapter_0.Update(rowArray40);
                    list_0.AddRange(rowArray40);
                }
            }
            if (this.settypeTableAdapter_0 != null)
            {
                DataRow[] rowArray41 = databaseDataSet_0.Settype.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray41 != null) && (0 < rowArray41.Length))
                {
                    num += this.settypeTableAdapter_0.Update(rowArray41);
                    list_0.AddRange(rowArray41);
                }
            }
            if (this.accessoryinfoTableAdapter_0 != null)
            {
                DataRow[] rowArray42 = databaseDataSet_0.Accessoryinfo.Select(null, null, DataViewRowState.Deleted);
                if ((rowArray42 != null) && (0 < rowArray42.Length))
                {
                    num += this.accessoryinfoTableAdapter_0.Update(rowArray42);
                    list_0.AddRange(rowArray42);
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
            Array.Sort<DataRow>(rows, new Class12(relation, childFirst));
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public virtual int UpdateAll(DatabaseDataSet dataSet)
        {
            if (dataSet == null)
            {
                throw new ArgumentNullException("dataSet");
            }
            if (!dataSet.HasChanges())
            {
                return 0;
            }
            if ((this.accessoryinfoTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.accessoryinfoTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.bedehkar_BestankarTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.bedehkar_BestankarTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.cash1TableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.cash1TableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.gclass5_0 != null) && !this.MatchTableAdapterConnection(this.gclass5_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.componentTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.componentTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.computerTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.computerTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.computer2TableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.computer2TableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.computer3TableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.computer3TableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.costsTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.costsTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.faktorRepairsTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.faktorRepairsTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.customersTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.customersTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.faktorTabelTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.faktorTabelTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.gclass6_0 != null) && !this.MatchTableAdapterConnection(this.gclass6_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.idfaktorfarTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.idfaktorfarTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.gclass7_0 != null) && !this.MatchTableAdapterConnection(this.gclass7_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.loosTTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.loosTTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.mobileTypeTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.mobileTypeTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.othersetTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.othersetTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.probleminfoTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.probleminfoTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.registerTTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.registerTTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.repairmanTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.repairmanTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.serviceinfoTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.serviceinfoTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.setmodelTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.setmodelTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.settypeTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.settypeTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.shopTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.shopTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.soodcomTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.soodcomTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.sowtitasviriTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.sowtitasviriTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.telephoneTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.telephoneTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.televisionTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.televisionTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.gclass8_0 != null) && !this.MatchTableAdapterConnection(this.gclass8_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.gclass9_0 != null) && !this.MatchTableAdapterConnection(this.gclass9_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.gclass10_0 != null) && !this.MatchTableAdapterConnection(this.gclass10_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.gclass11_0 != null) && !this.MatchTableAdapterConnection(this.gclass11_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.problemsinfoTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.problemsinfoTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.computer1TableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.computer1TableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.gclass12_0 != null) && !this.MatchTableAdapterConnection(this.gclass12_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.laptopTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.laptopTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.cashAccountTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.cashAccountTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.liabilityCreditTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.liabilityCreditTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.monitorTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.monitorTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.ordersTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.ordersTableAdapter_0.SqlConnection_0))
            {
                throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
            }
            if ((this.residTextTableAdapter_0 != null) && !this.MatchTableAdapterConnection(this.residTextTableAdapter_0.SqlConnection_0))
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
                if (this.accessoryinfoTableAdapter_0 != null)
                {
                    dictionary.Add(this.accessoryinfoTableAdapter_0, this.accessoryinfoTableAdapter_0.SqlConnection_0);
                    this.accessoryinfoTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.accessoryinfoTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.accessoryinfoTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.accessoryinfoTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.accessoryinfoTableAdapter_0.Adapter);
                    }
                }
                if (this.bedehkar_BestankarTableAdapter_0 != null)
                {
                    dictionary.Add(this.bedehkar_BestankarTableAdapter_0, this.bedehkar_BestankarTableAdapter_0.SqlConnection_0);
                    this.bedehkar_BestankarTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.bedehkar_BestankarTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.bedehkar_BestankarTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.bedehkar_BestankarTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.bedehkar_BestankarTableAdapter_0.Adapter);
                    }
                }
                if (this.cash1TableAdapter_0 != null)
                {
                    dictionary.Add(this.cash1TableAdapter_0, this.cash1TableAdapter_0.SqlConnection_0);
                    this.cash1TableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.cash1TableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.cash1TableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.cash1TableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.cash1TableAdapter_0.Adapter);
                    }
                }
                if (this.gclass5_0 != null)
                {
                    dictionary.Add(this.gclass5_0, this.gclass5_0.SqlConnection_0);
                    this.gclass5_0.SqlConnection_0 = (SqlConnection) connection;
                    this.gclass5_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.gclass5_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.gclass5_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.gclass5_0.Adapter);
                    }
                }
                if (this.componentTableAdapter_0 != null)
                {
                    dictionary.Add(this.componentTableAdapter_0, this.componentTableAdapter_0.SqlConnection_0);
                    this.componentTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.componentTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.componentTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.componentTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.componentTableAdapter_0.Adapter);
                    }
                }
                if (this.computerTableAdapter_0 != null)
                {
                    dictionary.Add(this.computerTableAdapter_0, this.computerTableAdapter_0.SqlConnection_0);
                    this.computerTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.computerTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.computerTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.computerTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.computerTableAdapter_0.Adapter);
                    }
                }
                if (this.computer2TableAdapter_0 != null)
                {
                    dictionary.Add(this.computer2TableAdapter_0, this.computer2TableAdapter_0.SqlConnection_0);
                    this.computer2TableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.computer2TableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.computer2TableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.computer2TableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.computer2TableAdapter_0.Adapter);
                    }
                }
                if (this.computer3TableAdapter_0 != null)
                {
                    dictionary.Add(this.computer3TableAdapter_0, this.computer3TableAdapter_0.SqlConnection_0);
                    this.computer3TableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.computer3TableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.computer3TableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.computer3TableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.computer3TableAdapter_0.Adapter);
                    }
                }
                if (this.costsTableAdapter_0 != null)
                {
                    dictionary.Add(this.costsTableAdapter_0, this.costsTableAdapter_0.SqlConnection_0);
                    this.costsTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.costsTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.costsTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.costsTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.costsTableAdapter_0.Adapter);
                    }
                }
                if (this.faktorRepairsTableAdapter_0 != null)
                {
                    dictionary.Add(this.faktorRepairsTableAdapter_0, this.faktorRepairsTableAdapter_0.SqlConnection_0);
                    this.faktorRepairsTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.faktorRepairsTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.faktorRepairsTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.faktorRepairsTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.faktorRepairsTableAdapter_0.Adapter);
                    }
                }
                if (this.customersTableAdapter_0 != null)
                {
                    dictionary.Add(this.customersTableAdapter_0, this.customersTableAdapter_0.SqlConnection_0);
                    this.customersTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.customersTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.customersTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.customersTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.customersTableAdapter_0.Adapter);
                    }
                }
                if (this.faktorTabelTableAdapter_0 != null)
                {
                    dictionary.Add(this.faktorTabelTableAdapter_0, this.faktorTabelTableAdapter_0.SqlConnection_0);
                    this.faktorTabelTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.faktorTabelTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.faktorTabelTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.faktorTabelTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.faktorTabelTableAdapter_0.Adapter);
                    }
                }
                if (this.gclass6_0 != null)
                {
                    dictionary.Add(this.gclass6_0, this.gclass6_0.SqlConnection_0);
                    this.gclass6_0.SqlConnection_0 = (SqlConnection) connection;
                    this.gclass6_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.gclass6_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.gclass6_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.gclass6_0.Adapter);
                    }
                }
                if (this.idfaktorfarTableAdapter_0 != null)
                {
                    dictionary.Add(this.idfaktorfarTableAdapter_0, this.idfaktorfarTableAdapter_0.SqlConnection_0);
                    this.idfaktorfarTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.idfaktorfarTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.idfaktorfarTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.idfaktorfarTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.idfaktorfarTableAdapter_0.Adapter);
                    }
                }
                if (this.gclass7_0 != null)
                {
                    dictionary.Add(this.gclass7_0, this.gclass7_0.SqlConnection_0);
                    this.gclass7_0.SqlConnection_0 = (SqlConnection) connection;
                    this.gclass7_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.gclass7_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.gclass7_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.gclass7_0.Adapter);
                    }
                }
                if (this.loosTTableAdapter_0 != null)
                {
                    dictionary.Add(this.loosTTableAdapter_0, this.loosTTableAdapter_0.SqlConnection_0);
                    this.loosTTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.loosTTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.loosTTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.loosTTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.loosTTableAdapter_0.Adapter);
                    }
                }
                if (this.mobileTypeTableAdapter_0 != null)
                {
                    dictionary.Add(this.mobileTypeTableAdapter_0, this.mobileTypeTableAdapter_0.SqlConnection_0);
                    this.mobileTypeTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.mobileTypeTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.mobileTypeTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.mobileTypeTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.mobileTypeTableAdapter_0.Adapter);
                    }
                }
                if (this.othersetTableAdapter_0 != null)
                {
                    dictionary.Add(this.othersetTableAdapter_0, this.othersetTableAdapter_0.SqlConnection_0);
                    this.othersetTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.othersetTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.othersetTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.othersetTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.othersetTableAdapter_0.Adapter);
                    }
                }
                if (this.probleminfoTableAdapter_0 != null)
                {
                    dictionary.Add(this.probleminfoTableAdapter_0, this.probleminfoTableAdapter_0.SqlConnection_0);
                    this.probleminfoTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.probleminfoTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.probleminfoTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.probleminfoTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.probleminfoTableAdapter_0.Adapter);
                    }
                }
                if (this.registerTTableAdapter_0 != null)
                {
                    dictionary.Add(this.registerTTableAdapter_0, this.registerTTableAdapter_0.SqlConnection_0);
                    this.registerTTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.registerTTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.registerTTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.registerTTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.registerTTableAdapter_0.Adapter);
                    }
                }
                if (this.repairmanTableAdapter_0 != null)
                {
                    dictionary.Add(this.repairmanTableAdapter_0, this.repairmanTableAdapter_0.SqlConnection_0);
                    this.repairmanTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.repairmanTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.repairmanTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.repairmanTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.repairmanTableAdapter_0.Adapter);
                    }
                }
                if (this.serviceinfoTableAdapter_0 != null)
                {
                    dictionary.Add(this.serviceinfoTableAdapter_0, this.serviceinfoTableAdapter_0.SqlConnection_0);
                    this.serviceinfoTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.serviceinfoTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.serviceinfoTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.serviceinfoTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.serviceinfoTableAdapter_0.Adapter);
                    }
                }
                if (this.setmodelTableAdapter_0 != null)
                {
                    dictionary.Add(this.setmodelTableAdapter_0, this.setmodelTableAdapter_0.SqlConnection_0);
                    this.setmodelTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.setmodelTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.setmodelTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.setmodelTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.setmodelTableAdapter_0.Adapter);
                    }
                }
                if (this.settypeTableAdapter_0 != null)
                {
                    dictionary.Add(this.settypeTableAdapter_0, this.settypeTableAdapter_0.SqlConnection_0);
                    this.settypeTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.settypeTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.settypeTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.settypeTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.settypeTableAdapter_0.Adapter);
                    }
                }
                if (this.shopTableAdapter_0 != null)
                {
                    dictionary.Add(this.shopTableAdapter_0, this.shopTableAdapter_0.SqlConnection_0);
                    this.shopTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.shopTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.shopTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.shopTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.shopTableAdapter_0.Adapter);
                    }
                }
                if (this.soodcomTableAdapter_0 != null)
                {
                    dictionary.Add(this.soodcomTableAdapter_0, this.soodcomTableAdapter_0.SqlConnection_0);
                    this.soodcomTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.soodcomTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.soodcomTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.soodcomTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.soodcomTableAdapter_0.Adapter);
                    }
                }
                if (this.sowtitasviriTableAdapter_0 != null)
                {
                    dictionary.Add(this.sowtitasviriTableAdapter_0, this.sowtitasviriTableAdapter_0.SqlConnection_0);
                    this.sowtitasviriTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.sowtitasviriTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.sowtitasviriTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.sowtitasviriTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.sowtitasviriTableAdapter_0.Adapter);
                    }
                }
                if (this.telephoneTableAdapter_0 != null)
                {
                    dictionary.Add(this.telephoneTableAdapter_0, this.telephoneTableAdapter_0.SqlConnection_0);
                    this.telephoneTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.telephoneTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.telephoneTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.telephoneTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.telephoneTableAdapter_0.Adapter);
                    }
                }
                if (this.televisionTableAdapter_0 != null)
                {
                    dictionary.Add(this.televisionTableAdapter_0, this.televisionTableAdapter_0.SqlConnection_0);
                    this.televisionTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.televisionTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.televisionTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.televisionTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.televisionTableAdapter_0.Adapter);
                    }
                }
                if (this.gclass8_0 != null)
                {
                    dictionary.Add(this.gclass8_0, this.gclass8_0.SqlConnection_0);
                    this.gclass8_0.SqlConnection_0 = (SqlConnection) connection;
                    this.gclass8_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.gclass8_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.gclass8_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.gclass8_0.Adapter);
                    }
                }
                if (this.gclass9_0 != null)
                {
                    dictionary.Add(this.gclass9_0, this.gclass9_0.SqlConnection_0);
                    this.gclass9_0.SqlConnection_0 = (SqlConnection) connection;
                    this.gclass9_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.gclass9_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.gclass9_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.gclass9_0.Adapter);
                    }
                }
                if (this.gclass10_0 != null)
                {
                    dictionary.Add(this.gclass10_0, this.gclass10_0.SqlConnection_0);
                    this.gclass10_0.SqlConnection_0 = (SqlConnection) connection;
                    this.gclass10_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.gclass10_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.gclass10_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.gclass10_0.Adapter);
                    }
                }
                if (this.gclass11_0 != null)
                {
                    dictionary.Add(this.gclass11_0, this.gclass11_0.SqlConnection_0);
                    this.gclass11_0.SqlConnection_0 = (SqlConnection) connection;
                    this.gclass11_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.gclass11_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.gclass11_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.gclass11_0.Adapter);
                    }
                }
                if (this.problemsinfoTableAdapter_0 != null)
                {
                    dictionary.Add(this.problemsinfoTableAdapter_0, this.problemsinfoTableAdapter_0.SqlConnection_0);
                    this.problemsinfoTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.problemsinfoTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.problemsinfoTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.problemsinfoTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.problemsinfoTableAdapter_0.Adapter);
                    }
                }
                if (this.computer1TableAdapter_0 != null)
                {
                    dictionary.Add(this.computer1TableAdapter_0, this.computer1TableAdapter_0.SqlConnection_0);
                    this.computer1TableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.computer1TableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.computer1TableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.computer1TableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.computer1TableAdapter_0.Adapter);
                    }
                }
                if (this.gclass12_0 != null)
                {
                    dictionary.Add(this.gclass12_0, this.gclass12_0.SqlConnection_0);
                    this.gclass12_0.SqlConnection_0 = (SqlConnection) connection;
                    this.gclass12_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.gclass12_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.gclass12_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.gclass12_0.Adapter);
                    }
                }
                if (this.laptopTableAdapter_0 != null)
                {
                    dictionary.Add(this.laptopTableAdapter_0, this.laptopTableAdapter_0.SqlConnection_0);
                    this.laptopTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.laptopTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.laptopTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.laptopTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.laptopTableAdapter_0.Adapter);
                    }
                }
                if (this.cashAccountTableAdapter_0 != null)
                {
                    dictionary.Add(this.cashAccountTableAdapter_0, this.cashAccountTableAdapter_0.SqlConnection_0);
                    this.cashAccountTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.cashAccountTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.cashAccountTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.cashAccountTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.cashAccountTableAdapter_0.Adapter);
                    }
                }
                if (this.liabilityCreditTableAdapter_0 != null)
                {
                    dictionary.Add(this.liabilityCreditTableAdapter_0, this.liabilityCreditTableAdapter_0.SqlConnection_0);
                    this.liabilityCreditTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.liabilityCreditTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.liabilityCreditTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.liabilityCreditTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.liabilityCreditTableAdapter_0.Adapter);
                    }
                }
                if (this.monitorTableAdapter_0 != null)
                {
                    dictionary.Add(this.monitorTableAdapter_0, this.monitorTableAdapter_0.SqlConnection_0);
                    this.monitorTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.monitorTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.monitorTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.monitorTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.monitorTableAdapter_0.Adapter);
                    }
                }
                if (this.ordersTableAdapter_0 != null)
                {
                    dictionary.Add(this.ordersTableAdapter_0, this.ordersTableAdapter_0.SqlConnection_0);
                    this.ordersTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.ordersTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.ordersTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.ordersTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.ordersTableAdapter_0.Adapter);
                    }
                }
                if (this.residTextTableAdapter_0 != null)
                {
                    dictionary.Add(this.residTextTableAdapter_0, this.residTextTableAdapter_0.SqlConnection_0);
                    this.residTextTableAdapter_0.SqlConnection_0 = (SqlConnection) connection;
                    this.residTextTableAdapter_0.SqlTransaction_0 = (SqlTransaction) transaction;
                    if (this.residTextTableAdapter_0.Adapter.AcceptChangesDuringUpdate)
                    {
                        this.residTextTableAdapter_0.Adapter.AcceptChangesDuringUpdate = false;
                        list3.Add(this.residTextTableAdapter_0.Adapter);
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
                if (this.accessoryinfoTableAdapter_0 != null)
                {
                    this.accessoryinfoTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.accessoryinfoTableAdapter_0];
                    this.accessoryinfoTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.bedehkar_BestankarTableAdapter_0 != null)
                {
                    this.bedehkar_BestankarTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.bedehkar_BestankarTableAdapter_0];
                    this.bedehkar_BestankarTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.cash1TableAdapter_0 != null)
                {
                    this.cash1TableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.cash1TableAdapter_0];
                    this.cash1TableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.gclass5_0 != null)
                {
                    this.gclass5_0.SqlConnection_0 = (SqlConnection) dictionary[this.gclass5_0];
                    this.gclass5_0.SqlTransaction_0 = null;
                }
                if (this.componentTableAdapter_0 != null)
                {
                    this.componentTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.componentTableAdapter_0];
                    this.componentTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.computerTableAdapter_0 != null)
                {
                    this.computerTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.computerTableAdapter_0];
                    this.computerTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.computer2TableAdapter_0 != null)
                {
                    this.computer2TableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.computer2TableAdapter_0];
                    this.computer2TableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.computer3TableAdapter_0 != null)
                {
                    this.computer3TableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.computer3TableAdapter_0];
                    this.computer3TableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.costsTableAdapter_0 != null)
                {
                    this.costsTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.costsTableAdapter_0];
                    this.costsTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.faktorRepairsTableAdapter_0 != null)
                {
                    this.faktorRepairsTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.faktorRepairsTableAdapter_0];
                    this.faktorRepairsTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.customersTableAdapter_0 != null)
                {
                    this.customersTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.customersTableAdapter_0];
                    this.customersTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.faktorTabelTableAdapter_0 != null)
                {
                    this.faktorTabelTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.faktorTabelTableAdapter_0];
                    this.faktorTabelTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.gclass6_0 != null)
                {
                    this.gclass6_0.SqlConnection_0 = (SqlConnection) dictionary[this.gclass6_0];
                    this.gclass6_0.SqlTransaction_0 = null;
                }
                if (this.idfaktorfarTableAdapter_0 != null)
                {
                    this.idfaktorfarTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.idfaktorfarTableAdapter_0];
                    this.idfaktorfarTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.gclass7_0 != null)
                {
                    this.gclass7_0.SqlConnection_0 = (SqlConnection) dictionary[this.gclass7_0];
                    this.gclass7_0.SqlTransaction_0 = null;
                }
                if (this.loosTTableAdapter_0 != null)
                {
                    this.loosTTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.loosTTableAdapter_0];
                    this.loosTTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.mobileTypeTableAdapter_0 != null)
                {
                    this.mobileTypeTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.mobileTypeTableAdapter_0];
                    this.mobileTypeTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.othersetTableAdapter_0 != null)
                {
                    this.othersetTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.othersetTableAdapter_0];
                    this.othersetTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.probleminfoTableAdapter_0 != null)
                {
                    this.probleminfoTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.probleminfoTableAdapter_0];
                    this.probleminfoTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.registerTTableAdapter_0 != null)
                {
                    this.registerTTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.registerTTableAdapter_0];
                    this.registerTTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.repairmanTableAdapter_0 != null)
                {
                    this.repairmanTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.repairmanTableAdapter_0];
                    this.repairmanTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.serviceinfoTableAdapter_0 != null)
                {
                    this.serviceinfoTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.serviceinfoTableAdapter_0];
                    this.serviceinfoTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.setmodelTableAdapter_0 != null)
                {
                    this.setmodelTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.setmodelTableAdapter_0];
                    this.setmodelTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.settypeTableAdapter_0 != null)
                {
                    this.settypeTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.settypeTableAdapter_0];
                    this.settypeTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.shopTableAdapter_0 != null)
                {
                    this.shopTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.shopTableAdapter_0];
                    this.shopTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.soodcomTableAdapter_0 != null)
                {
                    this.soodcomTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.soodcomTableAdapter_0];
                    this.soodcomTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.sowtitasviriTableAdapter_0 != null)
                {
                    this.sowtitasviriTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.sowtitasviriTableAdapter_0];
                    this.sowtitasviriTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.telephoneTableAdapter_0 != null)
                {
                    this.telephoneTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.telephoneTableAdapter_0];
                    this.telephoneTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.televisionTableAdapter_0 != null)
                {
                    this.televisionTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.televisionTableAdapter_0];
                    this.televisionTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.gclass8_0 != null)
                {
                    this.gclass8_0.SqlConnection_0 = (SqlConnection) dictionary[this.gclass8_0];
                    this.gclass8_0.SqlTransaction_0 = null;
                }
                if (this.gclass9_0 != null)
                {
                    this.gclass9_0.SqlConnection_0 = (SqlConnection) dictionary[this.gclass9_0];
                    this.gclass9_0.SqlTransaction_0 = null;
                }
                if (this.gclass10_0 != null)
                {
                    this.gclass10_0.SqlConnection_0 = (SqlConnection) dictionary[this.gclass10_0];
                    this.gclass10_0.SqlTransaction_0 = null;
                }
                if (this.gclass11_0 != null)
                {
                    this.gclass11_0.SqlConnection_0 = (SqlConnection) dictionary[this.gclass11_0];
                    this.gclass11_0.SqlTransaction_0 = null;
                }
                if (this.problemsinfoTableAdapter_0 != null)
                {
                    this.problemsinfoTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.problemsinfoTableAdapter_0];
                    this.problemsinfoTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.computer1TableAdapter_0 != null)
                {
                    this.computer1TableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.computer1TableAdapter_0];
                    this.computer1TableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.gclass12_0 != null)
                {
                    this.gclass12_0.SqlConnection_0 = (SqlConnection) dictionary[this.gclass12_0];
                    this.gclass12_0.SqlTransaction_0 = null;
                }
                if (this.laptopTableAdapter_0 != null)
                {
                    this.laptopTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.laptopTableAdapter_0];
                    this.laptopTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.cashAccountTableAdapter_0 != null)
                {
                    this.cashAccountTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.cashAccountTableAdapter_0];
                    this.cashAccountTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.liabilityCreditTableAdapter_0 != null)
                {
                    this.liabilityCreditTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.liabilityCreditTableAdapter_0];
                    this.liabilityCreditTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.monitorTableAdapter_0 != null)
                {
                    this.monitorTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.monitorTableAdapter_0];
                    this.monitorTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.ordersTableAdapter_0 != null)
                {
                    this.ordersTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.ordersTableAdapter_0];
                    this.ordersTableAdapter_0.SqlTransaction_0 = null;
                }
                if (this.residTextTableAdapter_0 != null)
                {
                    this.residTextTableAdapter_0.SqlConnection_0 = (SqlConnection) dictionary[this.residTextTableAdapter_0];
                    this.residTextTableAdapter_0.SqlTransaction_0 = null;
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

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public TakHesab.DatabaseDataSetTableAdapters.AccessoryinfoTableAdapter AccessoryinfoTableAdapter
        {
            get
            {
                return this.accessoryinfoTableAdapter_0;
            }
            set
            {
                this.accessoryinfoTableAdapter_0 = value;
            }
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

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.Bedehkar_BestankarTableAdapter Bedehkar_BestankarTableAdapter
        {
            get
            {
                return this.bedehkar_BestankarTableAdapter_0;
            }
            set
            {
                this.bedehkar_BestankarTableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.Cash1TableAdapter Cash1TableAdapter
        {
            get
            {
                return this.cash1TableAdapter_0;
            }
            set
            {
                this.cash1TableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.CashAccountTableAdapter CashAccountTableAdapter
        {
            get
            {
                return this.cashAccountTableAdapter_0;
            }
            set
            {
                this.cashAccountTableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), DebuggerNonUserCode]
        public GClass5 Check1TableAdapter
        {
            get
            {
                return this.gclass5_0;
            }
            set
            {
                this.gclass5_0 = value;
            }
        }

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.DatabaseDataSetTableAdapters.ComponentTableAdapter ComponentTableAdapter
        {
            get
            {
                return this.componentTableAdapter_0;
            }
            set
            {
                this.componentTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.DatabaseDataSetTableAdapters.Computer1TableAdapter Computer1TableAdapter
        {
            get
            {
                return this.computer1TableAdapter_0;
            }
            set
            {
                this.computer1TableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), DebuggerNonUserCode]
        public TakHesab.DatabaseDataSetTableAdapters.Computer2TableAdapter Computer2TableAdapter
        {
            get
            {
                return this.computer2TableAdapter_0;
            }
            set
            {
                this.computer2TableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.Computer3TableAdapter Computer3TableAdapter
        {
            get
            {
                return this.computer3TableAdapter_0;
            }
            set
            {
                this.computer3TableAdapter_0 = value;
            }
        }

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public TakHesab.DatabaseDataSetTableAdapters.ComputerTableAdapter ComputerTableAdapter
        {
            get
            {
                return this.computerTableAdapter_0;
            }
            set
            {
                this.computerTableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, Browsable(false)]
        public IDbConnection Connection
        {
            get
            {
                if (this.idbConnection_0 != null)
                {
                    return this.idbConnection_0;
                }
                if ((this.accessoryinfoTableAdapter_0 != null) && (this.accessoryinfoTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.accessoryinfoTableAdapter_0.SqlConnection_0;
                }
                if ((this.bedehkar_BestankarTableAdapter_0 != null) && (this.bedehkar_BestankarTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.bedehkar_BestankarTableAdapter_0.SqlConnection_0;
                }
                if ((this.cash1TableAdapter_0 != null) && (this.cash1TableAdapter_0.SqlConnection_0 != null))
                {
                    return this.cash1TableAdapter_0.SqlConnection_0;
                }
                if ((this.gclass5_0 != null) && (this.gclass5_0.SqlConnection_0 != null))
                {
                    return this.gclass5_0.SqlConnection_0;
                }
                if ((this.componentTableAdapter_0 != null) && (this.componentTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.componentTableAdapter_0.SqlConnection_0;
                }
                if ((this.computerTableAdapter_0 != null) && (this.computerTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.computerTableAdapter_0.SqlConnection_0;
                }
                if ((this.computer2TableAdapter_0 != null) && (this.computer2TableAdapter_0.SqlConnection_0 != null))
                {
                    return this.computer2TableAdapter_0.SqlConnection_0;
                }
                if ((this.computer3TableAdapter_0 != null) && (this.computer3TableAdapter_0.SqlConnection_0 != null))
                {
                    return this.computer3TableAdapter_0.SqlConnection_0;
                }
                if ((this.costsTableAdapter_0 != null) && (this.costsTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.costsTableAdapter_0.SqlConnection_0;
                }
                if ((this.faktorRepairsTableAdapter_0 != null) && (this.faktorRepairsTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.faktorRepairsTableAdapter_0.SqlConnection_0;
                }
                if ((this.customersTableAdapter_0 != null) && (this.customersTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.customersTableAdapter_0.SqlConnection_0;
                }
                if ((this.faktorTabelTableAdapter_0 != null) && (this.faktorTabelTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.faktorTabelTableAdapter_0.SqlConnection_0;
                }
                if ((this.gclass6_0 != null) && (this.gclass6_0.SqlConnection_0 != null))
                {
                    return this.gclass6_0.SqlConnection_0;
                }
                if ((this.idfaktorfarTableAdapter_0 != null) && (this.idfaktorfarTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.idfaktorfarTableAdapter_0.SqlConnection_0;
                }
                if ((this.gclass7_0 != null) && (this.gclass7_0.SqlConnection_0 != null))
                {
                    return this.gclass7_0.SqlConnection_0;
                }
                if ((this.loosTTableAdapter_0 != null) && (this.loosTTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.loosTTableAdapter_0.SqlConnection_0;
                }
                if ((this.mobileTypeTableAdapter_0 != null) && (this.mobileTypeTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.mobileTypeTableAdapter_0.SqlConnection_0;
                }
                if ((this.othersetTableAdapter_0 != null) && (this.othersetTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.othersetTableAdapter_0.SqlConnection_0;
                }
                if ((this.probleminfoTableAdapter_0 != null) && (this.probleminfoTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.probleminfoTableAdapter_0.SqlConnection_0;
                }
                if ((this.registerTTableAdapter_0 != null) && (this.registerTTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.registerTTableAdapter_0.SqlConnection_0;
                }
                if ((this.repairmanTableAdapter_0 != null) && (this.repairmanTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.repairmanTableAdapter_0.SqlConnection_0;
                }
                if ((this.serviceinfoTableAdapter_0 != null) && (this.serviceinfoTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.serviceinfoTableAdapter_0.SqlConnection_0;
                }
                if ((this.setmodelTableAdapter_0 != null) && (this.setmodelTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.setmodelTableAdapter_0.SqlConnection_0;
                }
                if ((this.settypeTableAdapter_0 != null) && (this.settypeTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.settypeTableAdapter_0.SqlConnection_0;
                }
                if ((this.shopTableAdapter_0 != null) && (this.shopTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.shopTableAdapter_0.SqlConnection_0;
                }
                if ((this.soodcomTableAdapter_0 != null) && (this.soodcomTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.soodcomTableAdapter_0.SqlConnection_0;
                }
                if ((this.sowtitasviriTableAdapter_0 != null) && (this.sowtitasviriTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.sowtitasviriTableAdapter_0.SqlConnection_0;
                }
                if ((this.telephoneTableAdapter_0 != null) && (this.telephoneTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.telephoneTableAdapter_0.SqlConnection_0;
                }
                if ((this.televisionTableAdapter_0 != null) && (this.televisionTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.televisionTableAdapter_0.SqlConnection_0;
                }
                if ((this.gclass8_0 != null) && (this.gclass8_0.SqlConnection_0 != null))
                {
                    return this.gclass8_0.SqlConnection_0;
                }
                if ((this.gclass9_0 != null) && (this.gclass9_0.SqlConnection_0 != null))
                {
                    return this.gclass9_0.SqlConnection_0;
                }
                if ((this.gclass10_0 != null) && (this.gclass10_0.SqlConnection_0 != null))
                {
                    return this.gclass10_0.SqlConnection_0;
                }
                if ((this.gclass11_0 != null) && (this.gclass11_0.SqlConnection_0 != null))
                {
                    return this.gclass11_0.SqlConnection_0;
                }
                if ((this.problemsinfoTableAdapter_0 != null) && (this.problemsinfoTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.problemsinfoTableAdapter_0.SqlConnection_0;
                }
                if ((this.computer1TableAdapter_0 != null) && (this.computer1TableAdapter_0.SqlConnection_0 != null))
                {
                    return this.computer1TableAdapter_0.SqlConnection_0;
                }
                if ((this.gclass12_0 != null) && (this.gclass12_0.SqlConnection_0 != null))
                {
                    return this.gclass12_0.SqlConnection_0;
                }
                if ((this.laptopTableAdapter_0 != null) && (this.laptopTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.laptopTableAdapter_0.SqlConnection_0;
                }
                if ((this.cashAccountTableAdapter_0 != null) && (this.cashAccountTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.cashAccountTableAdapter_0.SqlConnection_0;
                }
                if ((this.liabilityCreditTableAdapter_0 != null) && (this.liabilityCreditTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.liabilityCreditTableAdapter_0.SqlConnection_0;
                }
                if ((this.monitorTableAdapter_0 != null) && (this.monitorTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.monitorTableAdapter_0.SqlConnection_0;
                }
                if ((this.ordersTableAdapter_0 != null) && (this.ordersTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.ordersTableAdapter_0.SqlConnection_0;
                }
                if ((this.residTextTableAdapter_0 != null) && (this.residTextTableAdapter_0.SqlConnection_0 != null))
                {
                    return this.residTextTableAdapter_0.SqlConnection_0;
                }
                return null;
            }
            set
            {
                this.idbConnection_0 = value;
            }
        }

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.DatabaseDataSetTableAdapters.CostsTableAdapter CostsTableAdapter
        {
            get
            {
                return this.costsTableAdapter_0;
            }
            set
            {
                this.costsTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.DatabaseDataSetTableAdapters.CustomersTableAdapter CustomersTableAdapter
        {
            get
            {
                return this.customersTableAdapter_0;
            }
            set
            {
                this.customersTableAdapter_0 = value;
            }
        }

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.DatabaseDataSetTableAdapters.FaktorRepairsTableAdapter FaktorRepairsTableAdapter
        {
            get
            {
                return this.faktorRepairsTableAdapter_0;
            }
            set
            {
                this.faktorRepairsTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.FaktorTabelTableAdapter FaktorTabelTableAdapter
        {
            get
            {
                return this.faktorTabelTableAdapter_0;
            }
            set
            {
                this.faktorTabelTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.DatabaseDataSetTableAdapters.IDFaktorfarTableAdapter IDFaktorfarTableAdapter
        {
            get
            {
                return this.idfaktorfarTableAdapter_0;
            }
            set
            {
                this.idfaktorfarTableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), DebuggerNonUserCode]
        public GClass6 IDFaktorTableAdapter
        {
            get
            {
                return this.gclass6_0;
            }
            set
            {
                this.gclass6_0 = value;
            }
        }

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public GClass12 Laptop1TableAdapter
        {
            get
            {
                return this.gclass12_0;
            }
            set
            {
                this.gclass12_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), DebuggerNonUserCode]
        public GClass7 Laptop2TableAdapter
        {
            get
            {
                return this.gclass7_0;
            }
            set
            {
                this.gclass7_0 = value;
            }
        }

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public TakHesab.DatabaseDataSetTableAdapters.LaptopTableAdapter LaptopTableAdapter
        {
            get
            {
                return this.laptopTableAdapter_0;
            }
            set
            {
                this.laptopTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.LiabilityCreditTableAdapter LiabilityCreditTableAdapter
        {
            get
            {
                return this.liabilityCreditTableAdapter_0;
            }
            set
            {
                this.liabilityCreditTableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), DebuggerNonUserCode]
        public TakHesab.DatabaseDataSetTableAdapters.LoosTTableAdapter LoosTTableAdapter
        {
            get
            {
                return this.loosTTableAdapter_0;
            }
            set
            {
                this.loosTTableAdapter_0 = value;
            }
        }

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.DatabaseDataSetTableAdapters.MobileTypeTableAdapter MobileTypeTableAdapter
        {
            get
            {
                return this.mobileTypeTableAdapter_0;
            }
            set
            {
                this.mobileTypeTableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.MonitorTableAdapter MonitorTableAdapter
        {
            get
            {
                return this.monitorTableAdapter_0;
            }
            set
            {
                this.monitorTableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.OrdersTableAdapter OrdersTableAdapter
        {
            get
            {
                return this.ordersTableAdapter_0;
            }
            set
            {
                this.ordersTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.OthersetTableAdapter OthersetTableAdapter
        {
            get
            {
                return this.othersetTableAdapter_0;
            }
            set
            {
                this.othersetTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.DatabaseDataSetTableAdapters.ProbleminfoTableAdapter ProbleminfoTableAdapter
        {
            get
            {
                return this.probleminfoTableAdapter_0;
            }
            set
            {
                this.probleminfoTableAdapter_0 = value;
            }
        }

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.DatabaseDataSetTableAdapters.ProblemsinfoTableAdapter ProblemsinfoTableAdapter
        {
            get
            {
                return this.problemsinfoTableAdapter_0;
            }
            set
            {
                this.problemsinfoTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.RegisterTTableAdapter RegisterTTableAdapter
        {
            get
            {
                return this.registerTTableAdapter_0;
            }
            set
            {
                this.registerTTableAdapter_0 = value;
            }
        }

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public TakHesab.DatabaseDataSetTableAdapters.RepairmanTableAdapter RepairmanTableAdapter
        {
            get
            {
                return this.repairmanTableAdapter_0;
            }
            set
            {
                this.repairmanTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.DatabaseDataSetTableAdapters.ResidTextTableAdapter ResidTextTableAdapter
        {
            get
            {
                return this.residTextTableAdapter_0;
            }
            set
            {
                this.residTextTableAdapter_0 = value;
            }
        }

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.DatabaseDataSetTableAdapters.ServiceinfoTableAdapter ServiceinfoTableAdapter
        {
            get
            {
                return this.serviceinfoTableAdapter_0;
            }
            set
            {
                this.serviceinfoTableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.SetmodelTableAdapter SetmodelTableAdapter
        {
            get
            {
                return this.setmodelTableAdapter_0;
            }
            set
            {
                this.setmodelTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.SettypeTableAdapter SettypeTableAdapter
        {
            get
            {
                return this.settypeTableAdapter_0;
            }
            set
            {
                this.settypeTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.ShopTableAdapter ShopTableAdapter
        {
            get
            {
                return this.shopTableAdapter_0;
            }
            set
            {
                this.shopTableAdapter_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.SoodcomTableAdapter SoodcomTableAdapter
        {
            get
            {
                return this.soodcomTableAdapter_0;
            }
            set
            {
                this.soodcomTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public TakHesab.DatabaseDataSetTableAdapters.SowtitasviriTableAdapter SowtitasviriTableAdapter
        {
            get
            {
                return this.sowtitasviriTableAdapter_0;
            }
            set
            {
                this.sowtitasviriTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Browsable(false)]
        public int TableAdapterInstanceCount
        {
            get
            {
                int num = 0;
                if (this.accessoryinfoTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.bedehkar_BestankarTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.cash1TableAdapter_0 != null)
                {
                    num++;
                }
                if (this.gclass5_0 != null)
                {
                    num++;
                }
                if (this.componentTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.computerTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.computer2TableAdapter_0 != null)
                {
                    num++;
                }
                if (this.computer3TableAdapter_0 != null)
                {
                    num++;
                }
                if (this.costsTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.faktorRepairsTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.customersTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.faktorTabelTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.gclass6_0 != null)
                {
                    num++;
                }
                if (this.idfaktorfarTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.gclass7_0 != null)
                {
                    num++;
                }
                if (this.loosTTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.mobileTypeTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.othersetTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.probleminfoTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.registerTTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.repairmanTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.serviceinfoTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.setmodelTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.settypeTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.shopTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.soodcomTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.sowtitasviriTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.telephoneTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.televisionTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.gclass8_0 != null)
                {
                    num++;
                }
                if (this.gclass9_0 != null)
                {
                    num++;
                }
                if (this.gclass10_0 != null)
                {
                    num++;
                }
                if (this.gclass11_0 != null)
                {
                    num++;
                }
                if (this.problemsinfoTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.computer1TableAdapter_0 != null)
                {
                    num++;
                }
                if (this.gclass12_0 != null)
                {
                    num++;
                }
                if (this.laptopTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.cashAccountTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.liabilityCreditTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.monitorTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.ordersTableAdapter_0 != null)
                {
                    num++;
                }
                if (this.residTextTableAdapter_0 != null)
                {
                    num++;
                }
                return num;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public TakHesab.DatabaseDataSetTableAdapters.TelephoneTableAdapter TelephoneTableAdapter
        {
            get
            {
                return this.telephoneTableAdapter_0;
            }
            set
            {
                this.telephoneTableAdapter_0 = value;
            }
        }

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public TakHesab.DatabaseDataSetTableAdapters.TelevisionTableAdapter TelevisionTableAdapter
        {
            get
            {
                return this.televisionTableAdapter_0;
            }
            set
            {
                this.televisionTableAdapter_0 = value;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public GClass8 ZTabel1TableAdapter
        {
            get
            {
                return this.gclass8_0;
            }
            set
            {
                this.gclass8_0 = value;
            }
        }

        [Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor"), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public GClass9 ZTabel2TableAdapter
        {
            get
            {
                return this.gclass9_0;
            }
            set
            {
                this.gclass9_0 = value;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public GClass10 ZTabel3TableAdapter
        {
            get
            {
                return this.gclass10_0;
            }
            set
            {
                this.gclass10_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
        public GClass11 ZTabel4TableAdapter
        {
            get
            {
                return this.gclass11_0;
            }
            set
            {
                this.gclass11_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private class Class12 : IComparer<DataRow>
        {
            private DataRelation dataRelation_0;
            private int int_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            internal Class12(DataRelation dataRelation_1, bool bool_0)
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

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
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
                    DataRow objA = this.method_0(x, out num);
                    int num2 = 0;
                    DataRow objB = this.method_0(y, out num2);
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

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            private DataRow method_0(DataRow dataRow_0, out int int_1)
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

