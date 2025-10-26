namespace TakHesab
{
    using System;
    using System.CodeDom.Compiler;
    using System.Collections;
    using System.ComponentModel;
    using System.ComponentModel.Design;
    using System.Data;
    using System.Diagnostics;
    using System.IO;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Runtime.Serialization;
    using System.Threading;
    using System.Xml;
    using System.Xml.Schema;
    using System.Xml.Serialization;

    [Serializable, XmlSchemaProvider("GetTypedDataSetSchema"), XmlRoot("n_hesabdataDataSet"), ToolboxItem(true), HelpKeyword("vs.data.DataSet"), DesignerCategory("code")]
    public class n_hesabdataDataSet : DataSet
    {
        private ComgroupDataTable comgroupDataTable_0;
        private faktorkharidDataTable faktorkharidDataTable_0;
        private khadamatDataTable khadamatDataTable_0;
        private System.Data.SchemaSerializationMode schemaSerializationMode_0;
        private shfaktorDataTable shfaktorDataTable_0;
        private tovzihpishDataTable tovzihpishDataTable_0;
        private usersettingDataTable usersettingDataTable_0;

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public n_hesabdataDataSet()
        {
            Class16.AhRyqQNzr6TmT();
            this.schemaSerializationMode_0 = System.Data.SchemaSerializationMode.IncludeSchema;
            base.BeginInit();
            this.method_2();
            CollectionChangeEventHandler handler = new CollectionChangeEventHandler(this.method_9);
            base.Tables.CollectionChanged += handler;
            base.Relations.CollectionChanged += handler;
            base.EndInit();
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        protected n_hesabdataDataSet(SerializationInfo info, StreamingContext context) : base(info, context, false)
        {
            Class16.AhRyqQNzr6TmT();
            this.schemaSerializationMode_0 = System.Data.SchemaSerializationMode.IncludeSchema;
            if (base.IsBinarySerialized(info, context))
            {
                this.method_1(false);
                CollectionChangeEventHandler handler = new CollectionChangeEventHandler(this.method_9);
                this.Tables.CollectionChanged += handler;
                this.Relations.CollectionChanged += handler;
            }
            else
            {
                string s = (string) info.GetValue("XmlSchema", typeof(string));
                if (base.DetermineSchemaSerializationMode(info, context) == System.Data.SchemaSerializationMode.IncludeSchema)
                {
                    DataSet dataSet = new DataSet();
                    dataSet.ReadXmlSchema(new XmlTextReader(new StringReader(s)));
                    if (dataSet.Tables["Comgroup"] != null)
                    {
                        base.Tables.Add(new ComgroupDataTable(dataSet.Tables["Comgroup"]));
                    }
                    if (dataSet.Tables["khadamat"] != null)
                    {
                        base.Tables.Add(new khadamatDataTable(dataSet.Tables["khadamat"]));
                    }
                    if (dataSet.Tables["usersetting"] != null)
                    {
                        base.Tables.Add(new usersettingDataTable(dataSet.Tables["usersetting"]));
                    }
                    if (dataSet.Tables["faktorkharid"] != null)
                    {
                        base.Tables.Add(new faktorkharidDataTable(dataSet.Tables["faktorkharid"]));
                    }
                    if (dataSet.Tables["shfaktor"] != null)
                    {
                        base.Tables.Add(new shfaktorDataTable(dataSet.Tables["shfaktor"]));
                    }
                    if (dataSet.Tables["tovzihpish"] != null)
                    {
                        base.Tables.Add(new tovzihpishDataTable(dataSet.Tables["tovzihpish"]));
                    }
                    base.DataSetName = dataSet.DataSetName;
                    base.Prefix = dataSet.Prefix;
                    base.Namespace = dataSet.Namespace;
                    base.Locale = dataSet.Locale;
                    base.CaseSensitive = dataSet.CaseSensitive;
                    base.EnforceConstraints = dataSet.EnforceConstraints;
                    base.Merge(dataSet, false, MissingSchemaAction.Add);
                    this.method_0();
                }
                else
                {
                    base.ReadXmlSchema(new XmlTextReader(new StringReader(s)));
                }
                base.GetSerializationData(info, context);
                CollectionChangeEventHandler handler2 = new CollectionChangeEventHandler(this.method_9);
                base.Tables.CollectionChanged += handler2;
                this.Relations.CollectionChanged += handler2;
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public override DataSet Clone()
        {
            n_hesabdataDataSet set = (n_hesabdataDataSet) base.Clone();
            set.method_0();
            set.SchemaSerializationMode = this.SchemaSerializationMode;
            return set;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        protected override XmlSchema GetSchemaSerializable()
        {
            MemoryStream w = new MemoryStream();
            base.WriteXmlSchema(new XmlTextWriter(w, null));
            w.Position = 0L;
            return XmlSchema.Read(new XmlTextReader(w), null);
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
        {
            n_hesabdataDataSet set = new n_hesabdataDataSet();
            XmlSchemaComplexType type = new XmlSchemaComplexType();
            XmlSchemaSequence sequence = new XmlSchemaSequence();
            XmlSchemaAny item = new XmlSchemaAny {
                Namespace = set.Namespace
            };
            sequence.Items.Add(item);
            type.Particle = sequence;
            XmlSchema schemaSerializable = set.GetSchemaSerializable();
            if (xs.Contains(schemaSerializable.TargetNamespace))
            {
                XmlSchemaComplexType type2;
                MemoryStream stream = new MemoryStream();
                MemoryStream stream2 = new MemoryStream();
                try
                {
                    XmlSchema current = null;
                    schemaSerializable.Write(stream);
                    IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                    while (enumerator.MoveNext())
                    {
                        current = (XmlSchema) enumerator.Current;
                        stream2.SetLength(0L);
                        current.Write(stream2);
                        if (stream.Length == stream2.Length)
                        {
                            stream.Position = 0L;
                            stream2.Position = 0L;
                            while (stream.Position != stream.Length)
                            {
                                if (stream.ReadByte() != stream2.ReadByte())
                                {
                                    break;
                                }
                            }
                            if (stream.Position == stream.Length)
                            {
                                goto Label_0122;
                            }
                        }
                    }
                    goto Label_0141;
                Label_0122:
                    type2 = type;
                }
                finally
                {
                    if (stream != null)
                    {
                        stream.Close();
                    }
                    if (stream2 != null)
                    {
                        stream2.Close();
                    }
                }
                return type2;
            }
        Label_0141:
            xs.Add(schemaSerializable);
            return type;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        protected override void InitializeDerivedDataSet()
        {
            base.BeginInit();
            this.method_2();
            base.EndInit();
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        internal void method_0()
        {
            this.method_1(true);
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        internal void method_1(bool bool_0)
        {
            this.comgroupDataTable_0 = (ComgroupDataTable) base.Tables["Comgroup"];
            if (bool_0 && (this.comgroupDataTable_0 != null))
            {
                this.comgroupDataTable_0.method_0();
            }
            this.khadamatDataTable_0 = (khadamatDataTable) base.Tables["khadamat"];
            if (bool_0 && (this.khadamatDataTable_0 != null))
            {
                this.khadamatDataTable_0.method_0();
            }
            this.usersettingDataTable_0 = (usersettingDataTable) base.Tables["usersetting"];
            if (bool_0 && (this.usersettingDataTable_0 != null))
            {
                this.usersettingDataTable_0.method_0();
            }
            this.faktorkharidDataTable_0 = (faktorkharidDataTable) base.Tables["faktorkharid"];
            if (bool_0 && (this.faktorkharidDataTable_0 != null))
            {
                this.faktorkharidDataTable_0.method_0();
            }
            this.shfaktorDataTable_0 = (shfaktorDataTable) base.Tables["shfaktor"];
            if (bool_0 && (this.shfaktorDataTable_0 != null))
            {
                this.shfaktorDataTable_0.method_0();
            }
            this.tovzihpishDataTable_0 = (tovzihpishDataTable) base.Tables["tovzihpish"];
            if (bool_0 && (this.tovzihpishDataTable_0 != null))
            {
                this.tovzihpishDataTable_0.method_0();
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private void method_2()
        {
            base.DataSetName = "n_hesabdataDataSet";
            base.Prefix = "";
            base.Namespace = "http://tempuri.org/n_hesabdataDataSet.xsd";
            base.EnforceConstraints = true;
            this.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            this.comgroupDataTable_0 = new ComgroupDataTable();
            base.Tables.Add(this.comgroupDataTable_0);
            this.khadamatDataTable_0 = new khadamatDataTable();
            base.Tables.Add(this.khadamatDataTable_0);
            this.usersettingDataTable_0 = new usersettingDataTable();
            base.Tables.Add(this.usersettingDataTable_0);
            this.faktorkharidDataTable_0 = new faktorkharidDataTable();
            base.Tables.Add(this.faktorkharidDataTable_0);
            this.shfaktorDataTable_0 = new shfaktorDataTable();
            base.Tables.Add(this.shfaktorDataTable_0);
            this.tovzihpishDataTable_0 = new tovzihpishDataTable();
            base.Tables.Add(this.tovzihpishDataTable_0);
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private bool method_3()
        {
            return false;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        private bool method_4()
        {
            return false;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        private bool method_5()
        {
            return false;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        private bool method_6()
        {
            return false;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private bool method_7()
        {
            return false;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private bool method_8()
        {
            return false;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        private void method_9(object sender, CollectionChangeEventArgs e)
        {
            if (e.Action == CollectionChangeAction.Remove)
            {
                this.method_0();
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        protected override void ReadXmlSerializable(XmlReader reader)
        {
            if (base.DetermineSchemaSerializationMode(reader) == System.Data.SchemaSerializationMode.IncludeSchema)
            {
                this.Reset();
                DataSet dataSet = new DataSet();
                dataSet.ReadXml(reader);
                if (dataSet.Tables["Comgroup"] != null)
                {
                    base.Tables.Add(new ComgroupDataTable(dataSet.Tables["Comgroup"]));
                }
                if (dataSet.Tables["khadamat"] != null)
                {
                    base.Tables.Add(new khadamatDataTable(dataSet.Tables["khadamat"]));
                }
                if (dataSet.Tables["usersetting"] != null)
                {
                    base.Tables.Add(new usersettingDataTable(dataSet.Tables["usersetting"]));
                }
                if (dataSet.Tables["faktorkharid"] != null)
                {
                    base.Tables.Add(new faktorkharidDataTable(dataSet.Tables["faktorkharid"]));
                }
                if (dataSet.Tables["shfaktor"] != null)
                {
                    base.Tables.Add(new shfaktorDataTable(dataSet.Tables["shfaktor"]));
                }
                if (dataSet.Tables["tovzihpish"] != null)
                {
                    base.Tables.Add(new tovzihpishDataTable(dataSet.Tables["tovzihpish"]));
                }
                base.DataSetName = dataSet.DataSetName;
                base.Prefix = dataSet.Prefix;
                base.Namespace = dataSet.Namespace;
                base.Locale = dataSet.Locale;
                base.CaseSensitive = dataSet.CaseSensitive;
                base.EnforceConstraints = dataSet.EnforceConstraints;
                base.Merge(dataSet, false, MissingSchemaAction.Add);
                this.method_0();
            }
            else
            {
                base.ReadXml(reader);
                this.method_0();
            }
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        protected override bool ShouldSerializeRelations()
        {
            return false;
        }

        [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        protected override bool ShouldSerializeTables()
        {
            return false;
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Browsable(false), DebuggerNonUserCode, DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ComgroupDataTable Comgroup
        {
            get
            {
                return this.comgroupDataTable_0;
            }
        }

        [Browsable(false), DebuggerNonUserCode, DesignerSerializationVisibility(DesignerSerializationVisibility.Content), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public faktorkharidDataTable faktorkharid
        {
            get
            {
                return this.faktorkharidDataTable_0;
            }
        }

        [Browsable(false), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public khadamatDataTable khadamat
        {
            get
            {
                return this.khadamatDataTable_0;
            }
        }

        [DebuggerNonUserCode, DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public DataRelationCollection Relations
        {
            get
            {
                return base.Relations;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Browsable(true), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public override System.Data.SchemaSerializationMode SchemaSerializationMode
        {
            get
            {
                return this.schemaSerializationMode_0;
            }
            set
            {
                this.schemaSerializationMode_0 = value;
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DebuggerNonUserCode, Browsable(false)]
        public shfaktorDataTable shfaktor
        {
            get
            {
                return this.shfaktorDataTable_0;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
        public DataTableCollection Tables
        {
            get
            {
                return base.Tables;
            }
        }

        [DebuggerNonUserCode, Browsable(false), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public tovzihpishDataTable tovzihpish
        {
            get
            {
                return this.tovzihpishDataTable_0;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(false), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public usersettingDataTable usersetting
        {
            get
            {
                return this.usersettingDataTable_0;
            }
        }

        [Serializable, XmlSchemaProvider("GetTypedTableSchema")]
        public class ComgroupDataTable : TypedTableBase<n_hesabdataDataSet.ComgroupRow>
        {
            private DataColumn dataColumn_0;
            private DataColumn dataColumn_1;
            private DataColumn dataColumn_10;
            private DataColumn dataColumn_11;
            private DataColumn dataColumn_12;
            private DataColumn dataColumn_2;
            private DataColumn dataColumn_3;
            private DataColumn dataColumn_4;
            private DataColumn dataColumn_5;
            private DataColumn dataColumn_6;
            private DataColumn dataColumn_7;
            private DataColumn dataColumn_8;
            private DataColumn dataColumn_9;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.ComgroupRowChangeEventHandler ComgroupRowChanged;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.ComgroupRowChangeEventHandler ComgroupRowChanging;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.ComgroupRowChangeEventHandler ComgroupRowDeleted;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.ComgroupRowChangeEventHandler ComgroupRowDeleting;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public ComgroupDataTable()
            {
                Class16.AhRyqQNzr6TmT();
                base.TableName = "Comgroup";
                this.BeginInit();
                this.method_1();
                this.EndInit();
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal ComgroupDataTable(DataTable table)
            {
                Class16.AhRyqQNzr6TmT();
                base.TableName = table.TableName;
                if (table.CaseSensitive != table.DataSet.CaseSensitive)
                {
                    base.CaseSensitive = table.CaseSensitive;
                }
                if (table.Locale.ToString() != table.DataSet.Locale.ToString())
                {
                    base.Locale = table.Locale;
                }
                if (table.Namespace != table.DataSet.Namespace)
                {
                    base.Namespace = table.Namespace;
                }
                base.Prefix = table.Prefix;
                base.MinimumCapacity = table.MinimumCapacity;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected ComgroupDataTable(SerializationInfo info, StreamingContext context) : base(info, context)
            {
                Class16.AhRyqQNzr6TmT();
                this.method_0();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void AddComgroupRow(n_hesabdataDataSet.ComgroupRow row)
            {
                base.Rows.Add(row);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public n_hesabdataDataSet.ComgroupRow AddComgroupRow(int Firstid, string Groupname, int Idfar, int Number1, string Txtname1, int Number2, int Number3, string Txtname2, int Number4, int Number5, int Number6, int Number7)
            {
                n_hesabdataDataSet.ComgroupRow row = (n_hesabdataDataSet.ComgroupRow) base.NewRow();
                object[] objArray2 = new object[13];
                objArray2[1] = Firstid;
                objArray2[2] = Groupname;
                objArray2[3] = Idfar;
                objArray2[4] = Number1;
                objArray2[5] = Txtname1;
                objArray2[6] = Number2;
                objArray2[7] = Number3;
                objArray2[8] = Txtname2;
                objArray2[9] = Number4;
                objArray2[10] = Number5;
                objArray2[11] = Number6;
                objArray2[12] = Number7;
                object[] objArray = objArray2;
                row.ItemArray = objArray;
                base.Rows.Add(row);
                return row;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public override DataTable Clone()
            {
                n_hesabdataDataSet.ComgroupDataTable table = (n_hesabdataDataSet.ComgroupDataTable) base.Clone();
                table.method_0();
                return table;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override DataTable CreateInstance()
            {
                return new n_hesabdataDataSet.ComgroupDataTable();
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.ComgroupRow FindByGroupname(string Groupname)
            {
                return (n_hesabdataDataSet.ComgroupRow) base.Rows.Find(new object[] { Groupname });
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override Type GetRowType()
            {
                return typeof(n_hesabdataDataSet.ComgroupRow);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
            {
                XmlSchemaComplexType type = new XmlSchemaComplexType();
                XmlSchemaSequence sequence = new XmlSchemaSequence();
                n_hesabdataDataSet set = new n_hesabdataDataSet();
                XmlSchemaAny item = new XmlSchemaAny {
                    Namespace = "http://www.w3.org/2001/XMLSchema",
                    MinOccurs = 0M,
                    MaxOccurs = 79228162514264337593543950335M,
                    ProcessContents = XmlSchemaContentProcessing.Lax
                };
                sequence.Items.Add(item);
                XmlSchemaAny any2 = new XmlSchemaAny {
                    Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1",
                    MinOccurs = 1M,
                    ProcessContents = XmlSchemaContentProcessing.Lax
                };
                sequence.Items.Add(any2);
                XmlSchemaAttribute attribute = new XmlSchemaAttribute {
                    Name = "namespace",
                    FixedValue = set.Namespace
                };
                type.Attributes.Add(attribute);
                XmlSchemaAttribute attribute2 = new XmlSchemaAttribute {
                    Name = "tableTypeName",
                    FixedValue = "ComgroupDataTable"
                };
                type.Attributes.Add(attribute2);
                type.Particle = sequence;
                XmlSchema schemaSerializable = set.GetSchemaSerializable();
                if (xs.Contains(schemaSerializable.TargetNamespace))
                {
                    XmlSchemaComplexType type2;
                    MemoryStream stream = new MemoryStream();
                    MemoryStream stream2 = new MemoryStream();
                    try
                    {
                        XmlSchema current = null;
                        schemaSerializable.Write(stream);
                        IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            current = (XmlSchema) enumerator.Current;
                            stream2.SetLength(0L);
                            current.Write(stream2);
                            if (stream.Length == stream2.Length)
                            {
                                stream.Position = 0L;
                                stream2.Position = 0L;
                                while (stream.Position != stream.Length)
                                {
                                    if (stream.ReadByte() != stream2.ReadByte())
                                    {
                                        break;
                                    }
                                }
                                if (stream.Position == stream.Length)
                                {
                                    goto Label_01D5;
                                }
                            }
                        }
                        goto Label_01F4;
                    Label_01D5:
                        type2 = type;
                    }
                    finally
                    {
                        if (stream != null)
                        {
                            stream.Close();
                        }
                        if (stream2 != null)
                        {
                            stream2.Close();
                        }
                    }
                    return type2;
                }
            Label_01F4:
                xs.Add(schemaSerializable);
                return type;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal void method_0()
            {
                this.dataColumn_0 = base.Columns["ID"];
                this.dataColumn_1 = base.Columns["Firstid"];
                this.dataColumn_2 = base.Columns["Groupname"];
                this.dataColumn_3 = base.Columns["Idfar"];
                this.dataColumn_4 = base.Columns["Number1"];
                this.dataColumn_5 = base.Columns["Txtname1"];
                this.dataColumn_6 = base.Columns["Number2"];
                this.dataColumn_7 = base.Columns["Number3"];
                this.dataColumn_8 = base.Columns["Txtname2"];
                this.dataColumn_9 = base.Columns["Number4"];
                this.dataColumn_10 = base.Columns["Number5"];
                this.dataColumn_11 = base.Columns["Number6"];
                this.dataColumn_12 = base.Columns["Number7"];
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            private void method_1()
            {
                this.dataColumn_0 = new DataColumn("ID", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_0);
                this.dataColumn_1 = new DataColumn("Firstid", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_1);
                this.dataColumn_2 = new DataColumn("Groupname", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_2);
                this.dataColumn_3 = new DataColumn("Idfar", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_3);
                this.dataColumn_4 = new DataColumn("Number1", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_4);
                this.dataColumn_5 = new DataColumn("Txtname1", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_5);
                this.dataColumn_6 = new DataColumn("Number2", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_6);
                this.dataColumn_7 = new DataColumn("Number3", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_7);
                this.dataColumn_8 = new DataColumn("Txtname2", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_8);
                this.dataColumn_9 = new DataColumn("Number4", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_9);
                this.dataColumn_10 = new DataColumn("Number5", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_10);
                this.dataColumn_11 = new DataColumn("Number6", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_11);
                this.dataColumn_12 = new DataColumn("Number7", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_12);
                base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[] { this.dataColumn_2 }, true));
                this.dataColumn_0.AutoIncrement = true;
                this.dataColumn_0.AutoIncrementSeed = -1L;
                this.dataColumn_0.AutoIncrementStep = -1L;
                this.dataColumn_0.AllowDBNull = false;
                this.dataColumn_0.ReadOnly = true;
                this.dataColumn_2.AllowDBNull = false;
                this.dataColumn_2.Unique = true;
                this.dataColumn_2.MaxLength = 0xff;
                this.dataColumn_5.MaxLength = 0xff;
                this.dataColumn_8.MaxLength = 0xff;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.ComgroupRow NewComgroupRow()
            {
                return (n_hesabdataDataSet.ComgroupRow) base.NewRow();
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new n_hesabdataDataSet.ComgroupRow(builder);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override void OnRowChanged(DataRowChangeEventArgs e)
            {
                base.OnRowChanged(e);
                if (this.comgroupRowChangeEventHandler_1 != null)
                {
                    this.comgroupRowChangeEventHandler_1(this, new n_hesabdataDataSet.ComgroupRowChangeEvent((n_hesabdataDataSet.ComgroupRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowChanging(DataRowChangeEventArgs e)
            {
                base.OnRowChanging(e);
                if (this.comgroupRowChangeEventHandler_0 != null)
                {
                    this.comgroupRowChangeEventHandler_0(this, new n_hesabdataDataSet.ComgroupRowChangeEvent((n_hesabdataDataSet.ComgroupRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowDeleted(DataRowChangeEventArgs e)
            {
                base.OnRowDeleted(e);
                if (this.comgroupRowChangeEventHandler_3 != null)
                {
                    this.comgroupRowChangeEventHandler_3(this, new n_hesabdataDataSet.ComgroupRowChangeEvent((n_hesabdataDataSet.ComgroupRow) e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override void OnRowDeleting(DataRowChangeEventArgs e)
            {
                base.OnRowDeleting(e);
                if (this.comgroupRowChangeEventHandler_2 != null)
                {
                    this.comgroupRowChangeEventHandler_2(this, new n_hesabdataDataSet.ComgroupRowChangeEvent((n_hesabdataDataSet.ComgroupRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void RemoveComgroupRow(n_hesabdataDataSet.ComgroupRow row)
            {
                base.Rows.Remove(row);
            }

            [Browsable(false), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int Count
            {
                get
                {
                    return base.Rows.Count;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn FirstidColumn
            {
                get
                {
                    return this.dataColumn_1;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn GroupnameColumn
            {
                get
                {
                    return this.dataColumn_2;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn IDColumn
            {
                get
                {
                    return this.dataColumn_0;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn IdfarColumn
            {
                get
                {
                    return this.dataColumn_3;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.ComgroupRow this[int index]
            {
                get
                {
                    return (n_hesabdataDataSet.ComgroupRow) base.Rows[index];
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Number1Column
            {
                get
                {
                    return this.dataColumn_4;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Number2Column
            {
                get
                {
                    return this.dataColumn_6;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Number3Column
            {
                get
                {
                    return this.dataColumn_7;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Number4Column
            {
                get
                {
                    return this.dataColumn_9;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Number5Column
            {
                get
                {
                    return this.dataColumn_10;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Number6Column
            {
                get
                {
                    return this.dataColumn_11;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Number7Column
            {
                get
                {
                    return this.dataColumn_12;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Txtname1Column
            {
                get
                {
                    return this.dataColumn_5;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Txtname2Column
            {
                get
                {
                    return this.dataColumn_8;
                }
            }
        }

        public class ComgroupRow : DataRow
        {
            private n_hesabdataDataSet.ComgroupDataTable comgroupDataTable_0;

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal ComgroupRow(DataRowBuilder rb) : base(rb)
            {
                Class16.AhRyqQNzr6TmT();
                this.comgroupDataTable_0 = (n_hesabdataDataSet.ComgroupDataTable) base.Table;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsFirstidNull()
            {
                return base.IsNull(this.comgroupDataTable_0.FirstidColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsIdfarNull()
            {
                return base.IsNull(this.comgroupDataTable_0.IdfarColumn);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsNumber1Null()
            {
                return base.IsNull(this.comgroupDataTable_0.Number1Column);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsNumber2Null()
            {
                return base.IsNull(this.comgroupDataTable_0.Number2Column);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsNumber3Null()
            {
                return base.IsNull(this.comgroupDataTable_0.Number3Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsNumber4Null()
            {
                return base.IsNull(this.comgroupDataTable_0.Number4Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsNumber5Null()
            {
                return base.IsNull(this.comgroupDataTable_0.Number5Column);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsNumber6Null()
            {
                return base.IsNull(this.comgroupDataTable_0.Number6Column);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsNumber7Null()
            {
                return base.IsNull(this.comgroupDataTable_0.Number7Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsTxtname1Null()
            {
                return base.IsNull(this.comgroupDataTable_0.Txtname1Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsTxtname2Null()
            {
                return base.IsNull(this.comgroupDataTable_0.Txtname2Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetFirstidNull()
            {
                base[this.comgroupDataTable_0.FirstidColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetIdfarNull()
            {
                base[this.comgroupDataTable_0.IdfarColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetNumber1Null()
            {
                base[this.comgroupDataTable_0.Number1Column] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetNumber2Null()
            {
                base[this.comgroupDataTable_0.Number2Column] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetNumber3Null()
            {
                base[this.comgroupDataTable_0.Number3Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetNumber4Null()
            {
                base[this.comgroupDataTable_0.Number4Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetNumber5Null()
            {
                base[this.comgroupDataTable_0.Number5Column] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetNumber6Null()
            {
                base[this.comgroupDataTable_0.Number6Column] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetNumber7Null()
            {
                base[this.comgroupDataTable_0.Number7Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetTxtname1Null()
            {
                base[this.comgroupDataTable_0.Txtname1Column] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetTxtname2Null()
            {
                base[this.comgroupDataTable_0.Txtname2Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int Firstid
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.comgroupDataTable_0.FirstidColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Firstid' in table 'Comgroup' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.comgroupDataTable_0.FirstidColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string Groupname
            {
                get
                {
                    return (string) base[this.comgroupDataTable_0.GroupnameColumn];
                }
                set
                {
                    base[this.comgroupDataTable_0.GroupnameColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int ID
            {
                get
                {
                    return (int) base[this.comgroupDataTable_0.IDColumn];
                }
                set
                {
                    base[this.comgroupDataTable_0.IDColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Idfar
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.comgroupDataTable_0.IdfarColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Idfar' in table 'Comgroup' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.comgroupDataTable_0.IdfarColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Number1
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.comgroupDataTable_0.Number1Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number1' in table 'Comgroup' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.comgroupDataTable_0.Number1Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Number2
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.comgroupDataTable_0.Number2Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number2' in table 'Comgroup' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.comgroupDataTable_0.Number2Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int Number3
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.comgroupDataTable_0.Number3Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number3' in table 'Comgroup' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.comgroupDataTable_0.Number3Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int Number4
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.comgroupDataTable_0.Number4Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number4' in table 'Comgroup' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.comgroupDataTable_0.Number4Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int Number5
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.comgroupDataTable_0.Number5Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number5' in table 'Comgroup' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.comgroupDataTable_0.Number5Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int Number6
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.comgroupDataTable_0.Number6Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number6' in table 'Comgroup' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.comgroupDataTable_0.Number6Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Number7
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.comgroupDataTable_0.Number7Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number7' in table 'Comgroup' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.comgroupDataTable_0.Number7Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string Txtname1
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.comgroupDataTable_0.Txtname1Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Txtname1' in table 'Comgroup' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.comgroupDataTable_0.Txtname1Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public string Txtname2
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.comgroupDataTable_0.Txtname2Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Txtname2' in table 'Comgroup' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.comgroupDataTable_0.Txtname2Column] = value;
                }
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public class ComgroupRowChangeEvent : EventArgs
        {
            private n_hesabdataDataSet.ComgroupRow comgroupRow_0;
            private DataRowAction dataRowAction_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public ComgroupRowChangeEvent(n_hesabdataDataSet.ComgroupRow row, DataRowAction action)
            {
                Class16.AhRyqQNzr6TmT();
                this.comgroupRow_0 = row;
                this.dataRowAction_0 = action;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataRowAction Action
            {
                get
                {
                    return this.dataRowAction_0;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.ComgroupRow Row
            {
                get
                {
                    return this.comgroupRow_0;
                }
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public delegate void ComgroupRowChangeEventHandler(object sender, n_hesabdataDataSet.ComgroupRowChangeEvent e);

        [Serializable, XmlSchemaProvider("GetTypedTableSchema")]
        public class faktorkharidDataTable : TypedTableBase<n_hesabdataDataSet.faktorkharidRow>
        {
            private DataColumn dataColumn_0;
            private DataColumn dataColumn_1;
            private DataColumn dataColumn_10;
            private DataColumn dataColumn_11;
            private DataColumn dataColumn_12;
            private DataColumn dataColumn_13;
            private DataColumn dataColumn_14;
            private DataColumn dataColumn_15;
            private DataColumn dataColumn_16;
            private DataColumn dataColumn_17;
            private DataColumn dataColumn_2;
            private DataColumn dataColumn_3;
            private DataColumn dataColumn_4;
            private DataColumn dataColumn_5;
            private DataColumn dataColumn_6;
            private DataColumn dataColumn_7;
            private DataColumn dataColumn_8;
            private DataColumn dataColumn_9;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.faktorkharidRowChangeEventHandler faktorkharidRowChanged;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.faktorkharidRowChangeEventHandler faktorkharidRowChanging;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.faktorkharidRowChangeEventHandler faktorkharidRowDeleted;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.faktorkharidRowChangeEventHandler faktorkharidRowDeleting;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public faktorkharidDataTable()
            {
                Class16.AhRyqQNzr6TmT();
                base.TableName = "faktorkharid";
                this.BeginInit();
                this.method_1();
                this.EndInit();
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal faktorkharidDataTable(DataTable table)
            {
                Class16.AhRyqQNzr6TmT();
                base.TableName = table.TableName;
                if (table.CaseSensitive != table.DataSet.CaseSensitive)
                {
                    base.CaseSensitive = table.CaseSensitive;
                }
                if (table.Locale.ToString() != table.DataSet.Locale.ToString())
                {
                    base.Locale = table.Locale;
                }
                if (table.Namespace != table.DataSet.Namespace)
                {
                    base.Namespace = table.Namespace;
                }
                base.Prefix = table.Prefix;
                base.MinimumCapacity = table.MinimumCapacity;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected faktorkharidDataTable(SerializationInfo info, StreamingContext context) : base(info, context)
            {
                Class16.AhRyqQNzr6TmT();
                this.method_0();
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void AddfaktorkharidRow(n_hesabdataDataSet.faktorkharidRow row)
            {
                base.Rows.Add(row);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.faktorkharidRow AddfaktorkharidRow(string Com_Name, int Com_Count, string Com_Shop, string Com_PDate, double Com_PPrice, double Com_SPrice, double ComPPrice_Sum, double ComSPrice_Sum, string Barcode, int Number1, bool Tick1, string Text1, string Richtext1, string Text2, int Number2, int Number3, string Richtext2)
            {
                n_hesabdataDataSet.faktorkharidRow row = (n_hesabdataDataSet.faktorkharidRow) base.NewRow();
                object[] objArray2 = new object[0x12];
                objArray2[1] = Com_Name;
                objArray2[2] = Com_Count;
                objArray2[3] = Com_Shop;
                objArray2[4] = Com_PDate;
                objArray2[5] = Com_PPrice;
                objArray2[6] = Com_SPrice;
                objArray2[7] = ComPPrice_Sum;
                objArray2[8] = ComSPrice_Sum;
                objArray2[9] = Barcode;
                objArray2[10] = Number1;
                objArray2[11] = Tick1;
                objArray2[12] = Text1;
                objArray2[13] = Richtext1;
                objArray2[14] = Text2;
                objArray2[15] = Number2;
                objArray2[0x10] = Number3;
                objArray2[0x11] = Richtext2;
                object[] objArray = objArray2;
                row.ItemArray = objArray;
                base.Rows.Add(row);
                return row;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public override DataTable Clone()
            {
                n_hesabdataDataSet.faktorkharidDataTable table = (n_hesabdataDataSet.faktorkharidDataTable) base.Clone();
                table.method_0();
                return table;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override DataTable CreateInstance()
            {
                return new n_hesabdataDataSet.faktorkharidDataTable();
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.faktorkharidRow FindByID(int ID)
            {
                return (n_hesabdataDataSet.faktorkharidRow) base.Rows.Find(new object[] { ID });
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override Type GetRowType()
            {
                return typeof(n_hesabdataDataSet.faktorkharidRow);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
            {
                XmlSchemaComplexType type = new XmlSchemaComplexType();
                XmlSchemaSequence sequence = new XmlSchemaSequence();
                n_hesabdataDataSet set = new n_hesabdataDataSet();
                XmlSchemaAny item = new XmlSchemaAny {
                    Namespace = "http://www.w3.org/2001/XMLSchema",
                    MinOccurs = 0M,
                    MaxOccurs = 79228162514264337593543950335M,
                    ProcessContents = XmlSchemaContentProcessing.Lax
                };
                sequence.Items.Add(item);
                XmlSchemaAny any2 = new XmlSchemaAny {
                    Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1",
                    MinOccurs = 1M,
                    ProcessContents = XmlSchemaContentProcessing.Lax
                };
                sequence.Items.Add(any2);
                XmlSchemaAttribute attribute = new XmlSchemaAttribute {
                    Name = "namespace",
                    FixedValue = set.Namespace
                };
                type.Attributes.Add(attribute);
                XmlSchemaAttribute attribute2 = new XmlSchemaAttribute {
                    Name = "tableTypeName",
                    FixedValue = "faktorkharidDataTable"
                };
                type.Attributes.Add(attribute2);
                type.Particle = sequence;
                XmlSchema schemaSerializable = set.GetSchemaSerializable();
                if (xs.Contains(schemaSerializable.TargetNamespace))
                {
                    XmlSchemaComplexType type2;
                    MemoryStream stream = new MemoryStream();
                    MemoryStream stream2 = new MemoryStream();
                    try
                    {
                        XmlSchema current = null;
                        schemaSerializable.Write(stream);
                        IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            current = (XmlSchema) enumerator.Current;
                            stream2.SetLength(0L);
                            current.Write(stream2);
                            if (stream.Length == stream2.Length)
                            {
                                stream.Position = 0L;
                                stream2.Position = 0L;
                                while (stream.Position != stream.Length)
                                {
                                    if (stream.ReadByte() != stream2.ReadByte())
                                    {
                                        break;
                                    }
                                }
                                if (stream.Position == stream.Length)
                                {
                                    goto Label_01D5;
                                }
                            }
                        }
                        goto Label_01F4;
                    Label_01D5:
                        type2 = type;
                    }
                    finally
                    {
                        if (stream != null)
                        {
                            stream.Close();
                        }
                        if (stream2 != null)
                        {
                            stream2.Close();
                        }
                    }
                    return type2;
                }
            Label_01F4:
                xs.Add(schemaSerializable);
                return type;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal void method_0()
            {
                this.dataColumn_0 = base.Columns["ID"];
                this.dataColumn_1 = base.Columns["Com_Name"];
                this.dataColumn_2 = base.Columns["Com_Count"];
                this.dataColumn_3 = base.Columns["Com_Shop"];
                this.dataColumn_4 = base.Columns["Com_PDate"];
                this.dataColumn_5 = base.Columns["Com_PPrice"];
                this.dataColumn_6 = base.Columns["Com_SPrice"];
                this.dataColumn_7 = base.Columns["ComPPrice_Sum"];
                this.dataColumn_8 = base.Columns["ComSPrice_Sum"];
                this.dataColumn_9 = base.Columns["Barcode"];
                this.dataColumn_10 = base.Columns["Number1"];
                this.dataColumn_11 = base.Columns["Tick1"];
                this.dataColumn_12 = base.Columns["Text1"];
                this.dataColumn_13 = base.Columns["Richtext1"];
                this.dataColumn_14 = base.Columns["Text2"];
                this.dataColumn_15 = base.Columns["Number2"];
                this.dataColumn_16 = base.Columns["Number3"];
                this.dataColumn_17 = base.Columns["Richtext2"];
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                this.dataColumn_0 = new DataColumn("ID", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_0);
                this.dataColumn_1 = new DataColumn("Com_Name", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_1);
                this.dataColumn_2 = new DataColumn("Com_Count", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_2);
                this.dataColumn_3 = new DataColumn("Com_Shop", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_3);
                this.dataColumn_4 = new DataColumn("Com_PDate", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_4);
                this.dataColumn_5 = new DataColumn("Com_PPrice", typeof(double), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_5);
                this.dataColumn_6 = new DataColumn("Com_SPrice", typeof(double), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_6);
                this.dataColumn_7 = new DataColumn("ComPPrice_Sum", typeof(double), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_7);
                this.dataColumn_8 = new DataColumn("ComSPrice_Sum", typeof(double), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_8);
                this.dataColumn_9 = new DataColumn("Barcode", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_9);
                this.dataColumn_10 = new DataColumn("Number1", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_10);
                this.dataColumn_11 = new DataColumn("Tick1", typeof(bool), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_11);
                this.dataColumn_12 = new DataColumn("Text1", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_12);
                this.dataColumn_13 = new DataColumn("Richtext1", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_13);
                this.dataColumn_14 = new DataColumn("Text2", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_14);
                this.dataColumn_15 = new DataColumn("Number2", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_15);
                this.dataColumn_16 = new DataColumn("Number3", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_16);
                this.dataColumn_17 = new DataColumn("Richtext2", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_17);
                base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[] { this.dataColumn_0 }, true));
                this.dataColumn_0.AutoIncrement = true;
                this.dataColumn_0.AutoIncrementSeed = -1L;
                this.dataColumn_0.AutoIncrementStep = -1L;
                this.dataColumn_0.AllowDBNull = false;
                this.dataColumn_0.ReadOnly = true;
                this.dataColumn_0.Unique = true;
                this.dataColumn_1.MaxLength = 0xff;
                this.dataColumn_3.MaxLength = 0xff;
                this.dataColumn_4.MaxLength = 0xff;
                this.dataColumn_9.MaxLength = 0xff;
                this.dataColumn_12.MaxLength = 0xff;
                this.dataColumn_13.MaxLength = 0x7fffffff;
                this.dataColumn_14.MaxLength = 0xff;
                this.dataColumn_17.MaxLength = 0x7fffffff;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.faktorkharidRow NewfaktorkharidRow()
            {
                return (n_hesabdataDataSet.faktorkharidRow) base.NewRow();
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new n_hesabdataDataSet.faktorkharidRow(builder);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override void OnRowChanged(DataRowChangeEventArgs e)
            {
                base.OnRowChanged(e);
                if (this.faktorkharidRowChangeEventHandler_1 != null)
                {
                    this.faktorkharidRowChangeEventHandler_1(this, new n_hesabdataDataSet.faktorkharidRowChangeEvent((n_hesabdataDataSet.faktorkharidRow) e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override void OnRowChanging(DataRowChangeEventArgs e)
            {
                base.OnRowChanging(e);
                if (this.faktorkharidRowChangeEventHandler_0 != null)
                {
                    this.faktorkharidRowChangeEventHandler_0(this, new n_hesabdataDataSet.faktorkharidRowChangeEvent((n_hesabdataDataSet.faktorkharidRow) e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override void OnRowDeleted(DataRowChangeEventArgs e)
            {
                base.OnRowDeleted(e);
                if (this.faktorkharidRowChangeEventHandler_3 != null)
                {
                    this.faktorkharidRowChangeEventHandler_3(this, new n_hesabdataDataSet.faktorkharidRowChangeEvent((n_hesabdataDataSet.faktorkharidRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowDeleting(DataRowChangeEventArgs e)
            {
                base.OnRowDeleting(e);
                if (this.faktorkharidRowChangeEventHandler_2 != null)
                {
                    this.faktorkharidRowChangeEventHandler_2(this, new n_hesabdataDataSet.faktorkharidRowChangeEvent((n_hesabdataDataSet.faktorkharidRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void RemovefaktorkharidRow(n_hesabdataDataSet.faktorkharidRow row)
            {
                base.Rows.Remove(row);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn BarcodeColumn
            {
                get
                {
                    return this.dataColumn_9;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Com_CountColumn
            {
                get
                {
                    return this.dataColumn_2;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Com_NameColumn
            {
                get
                {
                    return this.dataColumn_1;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Com_PDateColumn
            {
                get
                {
                    return this.dataColumn_4;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Com_PPriceColumn
            {
                get
                {
                    return this.dataColumn_5;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Com_ShopColumn
            {
                get
                {
                    return this.dataColumn_3;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Com_SPriceColumn
            {
                get
                {
                    return this.dataColumn_6;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn ComPPrice_SumColumn
            {
                get
                {
                    return this.dataColumn_7;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn ComSPrice_SumColumn
            {
                get
                {
                    return this.dataColumn_8;
                }
            }

            [DebuggerNonUserCode, Browsable(false), GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Count
            {
                get
                {
                    return base.Rows.Count;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn DataColumn_0
            {
                get
                {
                    return this.dataColumn_11;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn DataColumn_1
            {
                get
                {
                    return this.dataColumn_12;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn DataColumn_2
            {
                get
                {
                    return this.dataColumn_14;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn IDColumn
            {
                get
                {
                    return this.dataColumn_0;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.faktorkharidRow this[int index]
            {
                get
                {
                    return (n_hesabdataDataSet.faktorkharidRow) base.Rows[index];
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Number1Column
            {
                get
                {
                    return this.dataColumn_10;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Number2Column
            {
                get
                {
                    return this.dataColumn_15;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Number3Column
            {
                get
                {
                    return this.dataColumn_16;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Richtext1Column
            {
                get
                {
                    return this.dataColumn_13;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Richtext2Column
            {
                get
                {
                    return this.dataColumn_17;
                }
            }
        }

        public class faktorkharidRow : DataRow
        {
            private n_hesabdataDataSet.faktorkharidDataTable faktorkharidDataTable_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            internal faktorkharidRow(DataRowBuilder rb) : base(rb)
            {
                Class16.AhRyqQNzr6TmT();
                this.faktorkharidDataTable_0 = (n_hesabdataDataSet.faktorkharidDataTable) base.Table;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsBarcodeNull()
            {
                return base.IsNull(this.faktorkharidDataTable_0.BarcodeColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsCom_CountNull()
            {
                return base.IsNull(this.faktorkharidDataTable_0.Com_CountColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsCom_NameNull()
            {
                return base.IsNull(this.faktorkharidDataTable_0.Com_NameColumn);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsCom_PDateNull()
            {
                return base.IsNull(this.faktorkharidDataTable_0.Com_PDateColumn);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsCom_PPriceNull()
            {
                return base.IsNull(this.faktorkharidDataTable_0.Com_PPriceColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsCom_ShopNull()
            {
                return base.IsNull(this.faktorkharidDataTable_0.Com_ShopColumn);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsCom_SPriceNull()
            {
                return base.IsNull(this.faktorkharidDataTable_0.Com_SPriceColumn);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsComPPrice_SumNull()
            {
                return base.IsNull(this.faktorkharidDataTable_0.ComPPrice_SumColumn);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsComSPrice_SumNull()
            {
                return base.IsNull(this.faktorkharidDataTable_0.ComSPrice_SumColumn);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsNumber1Null()
            {
                return base.IsNull(this.faktorkharidDataTable_0.Number1Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsNumber2Null()
            {
                return base.IsNull(this.faktorkharidDataTable_0.Number2Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsNumber3Null()
            {
                return base.IsNull(this.faktorkharidDataTable_0.Number3Column);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsRichtext1Null()
            {
                return base.IsNull(this.faktorkharidDataTable_0.Richtext1Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsRichtext2Null()
            {
                return base.IsNull(this.faktorkharidDataTable_0.Richtext2Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool method_0()
            {
                return base.IsNull(this.faktorkharidDataTable_0.DataColumn_0);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool method_1()
            {
                return base.IsNull(this.faktorkharidDataTable_0.DataColumn_1);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool method_2()
            {
                return base.IsNull(this.faktorkharidDataTable_0.DataColumn_2);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetBarcodeNull()
            {
                base[this.faktorkharidDataTable_0.BarcodeColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetCom_CountNull()
            {
                base[this.faktorkharidDataTable_0.Com_CountColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetCom_NameNull()
            {
                base[this.faktorkharidDataTable_0.Com_NameColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetCom_PDateNull()
            {
                base[this.faktorkharidDataTable_0.Com_PDateColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetCom_PPriceNull()
            {
                base[this.faktorkharidDataTable_0.Com_PPriceColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetCom_ShopNull()
            {
                base[this.faktorkharidDataTable_0.Com_ShopColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetCom_SPriceNull()
            {
                base[this.faktorkharidDataTable_0.Com_SPriceColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetComPPrice_SumNull()
            {
                base[this.faktorkharidDataTable_0.ComPPrice_SumColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetComSPrice_SumNull()
            {
                base[this.faktorkharidDataTable_0.ComSPrice_SumColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetNumber1Null()
            {
                base[this.faktorkharidDataTable_0.Number1Column] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetNumber2Null()
            {
                base[this.faktorkharidDataTable_0.Number2Column] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetNumber3Null()
            {
                base[this.faktorkharidDataTable_0.Number3Column] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetRichtext1Null()
            {
                base[this.faktorkharidDataTable_0.Richtext1Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetRichtext2Null()
            {
                base[this.faktorkharidDataTable_0.Richtext2Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetText1Null()
            {
                base[this.faktorkharidDataTable_0.DataColumn_1] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetText2Null()
            {
                base[this.faktorkharidDataTable_0.DataColumn_2] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetTick1Null()
            {
                base[this.faktorkharidDataTable_0.DataColumn_0] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string Barcode
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.faktorkharidDataTable_0.BarcodeColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Barcode' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.BarcodeColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int Com_Count
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.faktorkharidDataTable_0.Com_CountColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Com_Count' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.Com_CountColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string Com_Name
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.faktorkharidDataTable_0.Com_NameColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Com_Name' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.Com_NameColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string Com_PDate
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.faktorkharidDataTable_0.Com_PDateColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Com_PDate' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.Com_PDateColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double Com_PPrice
            {
                get
                {
                    double num;
                    try
                    {
                        num = (double) base[this.faktorkharidDataTable_0.Com_PPriceColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Com_PPrice' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.Com_PPriceColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string Com_Shop
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.faktorkharidDataTable_0.Com_ShopColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Com_Shop' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.Com_ShopColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public double Com_SPrice
            {
                get
                {
                    double num;
                    try
                    {
                        num = (double) base[this.faktorkharidDataTable_0.Com_SPriceColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Com_SPrice' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.Com_SPriceColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double ComPPrice_Sum
            {
                get
                {
                    double num;
                    try
                    {
                        num = (double) base[this.faktorkharidDataTable_0.ComPPrice_SumColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'ComPPrice_Sum' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.ComPPrice_SumColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public double ComSPrice_Sum
            {
                get
                {
                    double num;
                    try
                    {
                        num = (double) base[this.faktorkharidDataTable_0.ComSPrice_SumColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'ComSPrice_Sum' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.ComSPrice_SumColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int ID
            {
                get
                {
                    return (int) base[this.faktorkharidDataTable_0.IDColumn];
                }
                set
                {
                    base[this.faktorkharidDataTable_0.IDColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Number1
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.faktorkharidDataTable_0.Number1Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number1' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.Number1Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int Number2
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.faktorkharidDataTable_0.Number2Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number2' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.Number2Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Number3
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.faktorkharidDataTable_0.Number3Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number3' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.Number3Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public string Richtext1
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.faktorkharidDataTable_0.Richtext1Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Richtext1' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.Richtext1Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string Richtext2
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.faktorkharidDataTable_0.Richtext2Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Richtext2' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.Richtext2Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public string Text1
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.faktorkharidDataTable_0.DataColumn_1];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Text1' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.DataColumn_1] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public string Text2
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.faktorkharidDataTable_0.DataColumn_2];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Text2' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.DataColumn_2] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool Tick1
            {
                get
                {
                    bool flag;
                    try
                    {
                        flag = (bool) base[this.faktorkharidDataTable_0.DataColumn_0];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Tick1' in table 'faktorkharid' is DBNull.", exception);
                    }
                    return flag;
                }
                set
                {
                    base[this.faktorkharidDataTable_0.DataColumn_0] = value;
                }
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public class faktorkharidRowChangeEvent : EventArgs
        {
            private DataRowAction dataRowAction_0;
            private n_hesabdataDataSet.faktorkharidRow faktorkharidRow_0;

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public faktorkharidRowChangeEvent(n_hesabdataDataSet.faktorkharidRow row, DataRowAction action)
            {
                Class16.AhRyqQNzr6TmT();
                this.faktorkharidRow_0 = row;
                this.dataRowAction_0 = action;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataRowAction Action
            {
                get
                {
                    return this.dataRowAction_0;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public n_hesabdataDataSet.faktorkharidRow Row
            {
                get
                {
                    return this.faktorkharidRow_0;
                }
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public delegate void faktorkharidRowChangeEventHandler(object sender, n_hesabdataDataSet.faktorkharidRowChangeEvent e);

        [Serializable, XmlSchemaProvider("GetTypedTableSchema")]
        public class khadamatDataTable : TypedTableBase<n_hesabdataDataSet.khadamatRow>
        {
            private DataColumn dataColumn_0;
            private DataColumn dataColumn_1;
            private DataColumn dataColumn_10;
            private DataColumn dataColumn_11;
            private DataColumn dataColumn_12;
            private DataColumn dataColumn_2;
            private DataColumn dataColumn_3;
            private DataColumn dataColumn_4;
            private DataColumn dataColumn_5;
            private DataColumn dataColumn_6;
            private DataColumn dataColumn_7;
            private DataColumn dataColumn_8;
            private DataColumn dataColumn_9;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.khadamatRowChangeEventHandler khadamatRowChanged;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.khadamatRowChangeEventHandler khadamatRowChanging;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.khadamatRowChangeEventHandler khadamatRowDeleted;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.khadamatRowChangeEventHandler khadamatRowDeleting;

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public khadamatDataTable()
            {
                Class16.AhRyqQNzr6TmT();
                base.TableName = "khadamat";
                this.BeginInit();
                this.method_1();
                this.EndInit();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            internal khadamatDataTable(DataTable table)
            {
                Class16.AhRyqQNzr6TmT();
                base.TableName = table.TableName;
                if (table.CaseSensitive != table.DataSet.CaseSensitive)
                {
                    base.CaseSensitive = table.CaseSensitive;
                }
                if (table.Locale.ToString() != table.DataSet.Locale.ToString())
                {
                    base.Locale = table.Locale;
                }
                if (table.Namespace != table.DataSet.Namespace)
                {
                    base.Namespace = table.Namespace;
                }
                base.Prefix = table.Prefix;
                base.MinimumCapacity = table.MinimumCapacity;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected khadamatDataTable(SerializationInfo info, StreamingContext context) : base(info, context)
            {
                Class16.AhRyqQNzr6TmT();
                this.method_0();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void AddkhadamatRow(n_hesabdataDataSet.khadamatRow row)
            {
                base.Rows.Add(row);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.khadamatRow AddkhadamatRow(int id_khadamat, string khadamatname, int id_order, int quantity1, double price, double sumprice, bool chk_1, string Txtname2, int Number4, int Number5, double Number6, double Number7)
            {
                n_hesabdataDataSet.khadamatRow row = (n_hesabdataDataSet.khadamatRow) base.NewRow();
                object[] objArray2 = new object[13];
                objArray2[1] = id_khadamat;
                objArray2[2] = khadamatname;
                objArray2[3] = id_order;
                objArray2[4] = quantity1;
                objArray2[5] = price;
                objArray2[6] = sumprice;
                objArray2[7] = chk_1;
                objArray2[8] = Txtname2;
                objArray2[9] = Number4;
                objArray2[10] = Number5;
                objArray2[11] = Number6;
                objArray2[12] = Number7;
                object[] objArray = objArray2;
                row.ItemArray = objArray;
                base.Rows.Add(row);
                return row;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public override DataTable Clone()
            {
                n_hesabdataDataSet.khadamatDataTable table = (n_hesabdataDataSet.khadamatDataTable) base.Clone();
                table.method_0();
                return table;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataTable CreateInstance()
            {
                return new n_hesabdataDataSet.khadamatDataTable();
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.khadamatRow FindByID(int ID)
            {
                return (n_hesabdataDataSet.khadamatRow) base.Rows.Find(new object[] { ID });
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override Type GetRowType()
            {
                return typeof(n_hesabdataDataSet.khadamatRow);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
            {
                XmlSchemaComplexType type = new XmlSchemaComplexType();
                XmlSchemaSequence sequence = new XmlSchemaSequence();
                n_hesabdataDataSet set = new n_hesabdataDataSet();
                XmlSchemaAny item = new XmlSchemaAny {
                    Namespace = "http://www.w3.org/2001/XMLSchema",
                    MinOccurs = 0M,
                    MaxOccurs = 79228162514264337593543950335M,
                    ProcessContents = XmlSchemaContentProcessing.Lax
                };
                sequence.Items.Add(item);
                XmlSchemaAny any2 = new XmlSchemaAny {
                    Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1",
                    MinOccurs = 1M,
                    ProcessContents = XmlSchemaContentProcessing.Lax
                };
                sequence.Items.Add(any2);
                XmlSchemaAttribute attribute = new XmlSchemaAttribute {
                    Name = "namespace",
                    FixedValue = set.Namespace
                };
                type.Attributes.Add(attribute);
                XmlSchemaAttribute attribute2 = new XmlSchemaAttribute {
                    Name = "tableTypeName",
                    FixedValue = "khadamatDataTable"
                };
                type.Attributes.Add(attribute2);
                type.Particle = sequence;
                XmlSchema schemaSerializable = set.GetSchemaSerializable();
                if (xs.Contains(schemaSerializable.TargetNamespace))
                {
                    XmlSchemaComplexType type2;
                    MemoryStream stream = new MemoryStream();
                    MemoryStream stream2 = new MemoryStream();
                    try
                    {
                        XmlSchema current = null;
                        schemaSerializable.Write(stream);
                        IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            current = (XmlSchema) enumerator.Current;
                            stream2.SetLength(0L);
                            current.Write(stream2);
                            if (stream.Length == stream2.Length)
                            {
                                stream.Position = 0L;
                                stream2.Position = 0L;
                                while (stream.Position != stream.Length)
                                {
                                    if (stream.ReadByte() != stream2.ReadByte())
                                    {
                                        break;
                                    }
                                }
                                if (stream.Position == stream.Length)
                                {
                                    goto Label_01D5;
                                }
                            }
                        }
                        goto Label_01F4;
                    Label_01D5:
                        type2 = type;
                    }
                    finally
                    {
                        if (stream != null)
                        {
                            stream.Close();
                        }
                        if (stream2 != null)
                        {
                            stream2.Close();
                        }
                    }
                    return type2;
                }
            Label_01F4:
                xs.Add(schemaSerializable);
                return type;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            internal void method_0()
            {
                this.dataColumn_0 = base.Columns["ID"];
                this.dataColumn_1 = base.Columns["id_khadamat"];
                this.dataColumn_2 = base.Columns["khadamatname"];
                this.dataColumn_3 = base.Columns["id_order"];
                this.dataColumn_4 = base.Columns["quantity1"];
                this.dataColumn_5 = base.Columns["price"];
                this.dataColumn_6 = base.Columns["sumprice"];
                this.dataColumn_7 = base.Columns["chk_1"];
                this.dataColumn_8 = base.Columns["Txtname2"];
                this.dataColumn_9 = base.Columns["Number4"];
                this.dataColumn_10 = base.Columns["Number5"];
                this.dataColumn_11 = base.Columns["Number6"];
                this.dataColumn_12 = base.Columns["Number7"];
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            private void method_1()
            {
                this.dataColumn_0 = new DataColumn("ID", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_0);
                this.dataColumn_1 = new DataColumn("id_khadamat", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_1);
                this.dataColumn_2 = new DataColumn("khadamatname", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_2);
                this.dataColumn_3 = new DataColumn("id_order", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_3);
                this.dataColumn_4 = new DataColumn("quantity1", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_4);
                this.dataColumn_5 = new DataColumn("price", typeof(double), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_5);
                this.dataColumn_6 = new DataColumn("sumprice", typeof(double), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_6);
                this.dataColumn_7 = new DataColumn("chk_1", typeof(bool), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_7);
                this.dataColumn_8 = new DataColumn("Txtname2", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_8);
                this.dataColumn_9 = new DataColumn("Number4", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_9);
                this.dataColumn_10 = new DataColumn("Number5", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_10);
                this.dataColumn_11 = new DataColumn("Number6", typeof(double), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_11);
                this.dataColumn_12 = new DataColumn("Number7", typeof(double), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_12);
                base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[] { this.dataColumn_0 }, true));
                this.dataColumn_0.AutoIncrement = true;
                this.dataColumn_0.AutoIncrementSeed = -1L;
                this.dataColumn_0.AutoIncrementStep = -1L;
                this.dataColumn_0.AllowDBNull = false;
                this.dataColumn_0.ReadOnly = true;
                this.dataColumn_0.Unique = true;
                this.dataColumn_2.MaxLength = 0x7fffffff;
                this.dataColumn_8.MaxLength = 0xff;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.khadamatRow NewkhadamatRow()
            {
                return (n_hesabdataDataSet.khadamatRow) base.NewRow();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new n_hesabdataDataSet.khadamatRow(builder);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowChanged(DataRowChangeEventArgs e)
            {
                base.OnRowChanged(e);
                if (this.khadamatRowChangeEventHandler_1 != null)
                {
                    this.khadamatRowChangeEventHandler_1(this, new n_hesabdataDataSet.khadamatRowChangeEvent((n_hesabdataDataSet.khadamatRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowChanging(DataRowChangeEventArgs e)
            {
                base.OnRowChanging(e);
                if (this.khadamatRowChangeEventHandler_0 != null)
                {
                    this.khadamatRowChangeEventHandler_0(this, new n_hesabdataDataSet.khadamatRowChangeEvent((n_hesabdataDataSet.khadamatRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowDeleted(DataRowChangeEventArgs e)
            {
                base.OnRowDeleted(e);
                if (this.khadamatRowChangeEventHandler_3 != null)
                {
                    this.khadamatRowChangeEventHandler_3(this, new n_hesabdataDataSet.khadamatRowChangeEvent((n_hesabdataDataSet.khadamatRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowDeleting(DataRowChangeEventArgs e)
            {
                base.OnRowDeleting(e);
                if (this.khadamatRowChangeEventHandler_2 != null)
                {
                    this.khadamatRowChangeEventHandler_2(this, new n_hesabdataDataSet.khadamatRowChangeEvent((n_hesabdataDataSet.khadamatRow) e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void RemovekhadamatRow(n_hesabdataDataSet.khadamatRow row)
            {
                base.Rows.Remove(row);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn chk_1Column
            {
                get
                {
                    return this.dataColumn_7;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode, Browsable(false)]
            public int Count
            {
                get
                {
                    return base.Rows.Count;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn id_khadamatColumn
            {
                get
                {
                    return this.dataColumn_1;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn id_orderColumn
            {
                get
                {
                    return this.dataColumn_3;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn IDColumn
            {
                get
                {
                    return this.dataColumn_0;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public n_hesabdataDataSet.khadamatRow this[int index]
            {
                get
                {
                    return (n_hesabdataDataSet.khadamatRow) base.Rows[index];
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn khadamatnameColumn
            {
                get
                {
                    return this.dataColumn_2;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Number4Column
            {
                get
                {
                    return this.dataColumn_9;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Number5Column
            {
                get
                {
                    return this.dataColumn_10;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Number6Column
            {
                get
                {
                    return this.dataColumn_11;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Number7Column
            {
                get
                {
                    return this.dataColumn_12;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn priceColumn
            {
                get
                {
                    return this.dataColumn_5;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn quantity1Column
            {
                get
                {
                    return this.dataColumn_4;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn sumpriceColumn
            {
                get
                {
                    return this.dataColumn_6;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Txtname2Column
            {
                get
                {
                    return this.dataColumn_8;
                }
            }
        }

        public class khadamatRow : DataRow
        {
            private n_hesabdataDataSet.khadamatDataTable khadamatDataTable_0;

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal khadamatRow(DataRowBuilder rb) : base(rb)
            {
                Class16.AhRyqQNzr6TmT();
                this.khadamatDataTable_0 = (n_hesabdataDataSet.khadamatDataTable) base.Table;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool Ischk_1Null()
            {
                return base.IsNull(this.khadamatDataTable_0.chk_1Column);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool Isid_khadamatNull()
            {
                return base.IsNull(this.khadamatDataTable_0.id_khadamatColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool Isid_orderNull()
            {
                return base.IsNull(this.khadamatDataTable_0.id_orderColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IskhadamatnameNull()
            {
                return base.IsNull(this.khadamatDataTable_0.khadamatnameColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsNumber4Null()
            {
                return base.IsNull(this.khadamatDataTable_0.Number4Column);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsNumber5Null()
            {
                return base.IsNull(this.khadamatDataTable_0.Number5Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsNumber6Null()
            {
                return base.IsNull(this.khadamatDataTable_0.Number6Column);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsNumber7Null()
            {
                return base.IsNull(this.khadamatDataTable_0.Number7Column);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IspriceNull()
            {
                return base.IsNull(this.khadamatDataTable_0.priceColumn);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool Isquantity1Null()
            {
                return base.IsNull(this.khadamatDataTable_0.quantity1Column);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IssumpriceNull()
            {
                return base.IsNull(this.khadamatDataTable_0.sumpriceColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsTxtname2Null()
            {
                return base.IsNull(this.khadamatDataTable_0.Txtname2Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void Setchk_1Null()
            {
                base[this.khadamatDataTable_0.chk_1Column] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void Setid_khadamatNull()
            {
                base[this.khadamatDataTable_0.id_khadamatColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void Setid_orderNull()
            {
                base[this.khadamatDataTable_0.id_orderColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetkhadamatnameNull()
            {
                base[this.khadamatDataTable_0.khadamatnameColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetNumber4Null()
            {
                base[this.khadamatDataTable_0.Number4Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetNumber5Null()
            {
                base[this.khadamatDataTable_0.Number5Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetNumber6Null()
            {
                base[this.khadamatDataTable_0.Number6Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetNumber7Null()
            {
                base[this.khadamatDataTable_0.Number7Column] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetpriceNull()
            {
                base[this.khadamatDataTable_0.priceColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void Setquantity1Null()
            {
                base[this.khadamatDataTable_0.quantity1Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetsumpriceNull()
            {
                base[this.khadamatDataTable_0.sumpriceColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetTxtname2Null()
            {
                base[this.khadamatDataTable_0.Txtname2Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool chk_1
            {
                get
                {
                    bool flag;
                    try
                    {
                        flag = (bool) base[this.khadamatDataTable_0.chk_1Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'chk_1' in table 'khadamat' is DBNull.", exception);
                    }
                    return flag;
                }
                set
                {
                    base[this.khadamatDataTable_0.chk_1Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int ID
            {
                get
                {
                    return (int) base[this.khadamatDataTable_0.IDColumn];
                }
                set
                {
                    base[this.khadamatDataTable_0.IDColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int id_khadamat
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.khadamatDataTable_0.id_khadamatColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'id_khadamat' in table 'khadamat' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.khadamatDataTable_0.id_khadamatColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int id_order
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.khadamatDataTable_0.id_orderColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'id_order' in table 'khadamat' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.khadamatDataTable_0.id_orderColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public string khadamatname
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.khadamatDataTable_0.khadamatnameColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'khadamatname' in table 'khadamat' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.khadamatDataTable_0.khadamatnameColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Number4
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.khadamatDataTable_0.Number4Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number4' in table 'khadamat' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.khadamatDataTable_0.Number4Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int Number5
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.khadamatDataTable_0.Number5Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number5' in table 'khadamat' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.khadamatDataTable_0.Number5Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public double Number6
            {
                get
                {
                    double num;
                    try
                    {
                        num = (double) base[this.khadamatDataTable_0.Number6Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number6' in table 'khadamat' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.khadamatDataTable_0.Number6Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double Number7
            {
                get
                {
                    double num;
                    try
                    {
                        num = (double) base[this.khadamatDataTable_0.Number7Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number7' in table 'khadamat' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.khadamatDataTable_0.Number7Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double price
            {
                get
                {
                    double num;
                    try
                    {
                        num = (double) base[this.khadamatDataTable_0.priceColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'price' in table 'khadamat' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.khadamatDataTable_0.priceColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int quantity1
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.khadamatDataTable_0.quantity1Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'quantity1' in table 'khadamat' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.khadamatDataTable_0.quantity1Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double sumprice
            {
                get
                {
                    double num;
                    try
                    {
                        num = (double) base[this.khadamatDataTable_0.sumpriceColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'sumprice' in table 'khadamat' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.khadamatDataTable_0.sumpriceColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string Txtname2
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.khadamatDataTable_0.Txtname2Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Txtname2' in table 'khadamat' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.khadamatDataTable_0.Txtname2Column] = value;
                }
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public class khadamatRowChangeEvent : EventArgs
        {
            private DataRowAction dataRowAction_0;
            private n_hesabdataDataSet.khadamatRow khadamatRow_0;

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public khadamatRowChangeEvent(n_hesabdataDataSet.khadamatRow row, DataRowAction action)
            {
                Class16.AhRyqQNzr6TmT();
                this.khadamatRow_0 = row;
                this.dataRowAction_0 = action;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataRowAction Action
            {
                get
                {
                    return this.dataRowAction_0;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public n_hesabdataDataSet.khadamatRow Row
            {
                get
                {
                    return this.khadamatRow_0;
                }
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public delegate void khadamatRowChangeEventHandler(object sender, n_hesabdataDataSet.khadamatRowChangeEvent e);

        [Serializable, XmlSchemaProvider("GetTypedTableSchema")]
        public class shfaktorDataTable : TypedTableBase<n_hesabdataDataSet.shfaktorRow>
        {
            private DataColumn dataColumn_0;
            private DataColumn dataColumn_1;
            private DataColumn dataColumn_10;
            private DataColumn dataColumn_11;
            private DataColumn dataColumn_12;
            private DataColumn dataColumn_13;
            private DataColumn dataColumn_14;
            private DataColumn dataColumn_2;
            private DataColumn dataColumn_3;
            private DataColumn dataColumn_4;
            private DataColumn dataColumn_5;
            private DataColumn dataColumn_6;
            private DataColumn dataColumn_7;
            private DataColumn dataColumn_8;
            private DataColumn dataColumn_9;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.shfaktorRowChangeEventHandler shfaktorRowChanged;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.shfaktorRowChangeEventHandler shfaktorRowChanging;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.shfaktorRowChangeEventHandler shfaktorRowDeleted;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.shfaktorRowChangeEventHandler shfaktorRowDeleting;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public shfaktorDataTable()
            {
                Class16.AhRyqQNzr6TmT();
                base.TableName = "shfaktor";
                this.BeginInit();
                this.method_1();
                this.EndInit();
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal shfaktorDataTable(DataTable table)
            {
                Class16.AhRyqQNzr6TmT();
                base.TableName = table.TableName;
                if (table.CaseSensitive != table.DataSet.CaseSensitive)
                {
                    base.CaseSensitive = table.CaseSensitive;
                }
                if (table.Locale.ToString() != table.DataSet.Locale.ToString())
                {
                    base.Locale = table.Locale;
                }
                if (table.Namespace != table.DataSet.Namespace)
                {
                    base.Namespace = table.Namespace;
                }
                base.Prefix = table.Prefix;
                base.MinimumCapacity = table.MinimumCapacity;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected shfaktorDataTable(SerializationInfo info, StreamingContext context) : base(info, context)
            {
                Class16.AhRyqQNzr6TmT();
                this.method_0();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void AddshfaktorRow(n_hesabdataDataSet.shfaktorRow row)
            {
                base.Rows.Add(row);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public n_hesabdataDataSet.shfaktorRow AddshfaktorRow(int id_faktor, string sh_faktor, string ctm_name, int ctmid, string Com_PDate, double Com_JPrice, int Number1, bool Tick1, bool Tick2, string Text1, string Richtext1, string Text2, int Number3, string Richtext2)
            {
                n_hesabdataDataSet.shfaktorRow row = (n_hesabdataDataSet.shfaktorRow) base.NewRow();
                object[] objArray2 = new object[15];
                objArray2[1] = id_faktor;
                objArray2[2] = sh_faktor;
                objArray2[3] = ctm_name;
                objArray2[4] = ctmid;
                objArray2[5] = Com_PDate;
                objArray2[6] = Com_JPrice;
                objArray2[7] = Number1;
                objArray2[8] = Tick1;
                objArray2[9] = Tick2;
                objArray2[10] = Text1;
                objArray2[11] = Richtext1;
                objArray2[12] = Text2;
                objArray2[13] = Number3;
                objArray2[14] = Richtext2;
                object[] objArray = objArray2;
                row.ItemArray = objArray;
                base.Rows.Add(row);
                return row;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public override DataTable Clone()
            {
                n_hesabdataDataSet.shfaktorDataTable table = (n_hesabdataDataSet.shfaktorDataTable) base.Clone();
                table.method_0();
                return table;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override DataTable CreateInstance()
            {
                return new n_hesabdataDataSet.shfaktorDataTable();
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.shfaktorRow FindByID(int ID)
            {
                return (n_hesabdataDataSet.shfaktorRow) base.Rows.Find(new object[] { ID });
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override Type GetRowType()
            {
                return typeof(n_hesabdataDataSet.shfaktorRow);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
            {
                XmlSchemaComplexType type = new XmlSchemaComplexType();
                XmlSchemaSequence sequence = new XmlSchemaSequence();
                n_hesabdataDataSet set = new n_hesabdataDataSet();
                XmlSchemaAny item = new XmlSchemaAny {
                    Namespace = "http://www.w3.org/2001/XMLSchema",
                    MinOccurs = 0M,
                    MaxOccurs = 79228162514264337593543950335M,
                    ProcessContents = XmlSchemaContentProcessing.Lax
                };
                sequence.Items.Add(item);
                XmlSchemaAny any2 = new XmlSchemaAny {
                    Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1",
                    MinOccurs = 1M,
                    ProcessContents = XmlSchemaContentProcessing.Lax
                };
                sequence.Items.Add(any2);
                XmlSchemaAttribute attribute = new XmlSchemaAttribute {
                    Name = "namespace",
                    FixedValue = set.Namespace
                };
                type.Attributes.Add(attribute);
                XmlSchemaAttribute attribute2 = new XmlSchemaAttribute {
                    Name = "tableTypeName",
                    FixedValue = "shfaktorDataTable"
                };
                type.Attributes.Add(attribute2);
                type.Particle = sequence;
                XmlSchema schemaSerializable = set.GetSchemaSerializable();
                if (xs.Contains(schemaSerializable.TargetNamespace))
                {
                    XmlSchemaComplexType type2;
                    MemoryStream stream = new MemoryStream();
                    MemoryStream stream2 = new MemoryStream();
                    try
                    {
                        XmlSchema current = null;
                        schemaSerializable.Write(stream);
                        IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            current = (XmlSchema) enumerator.Current;
                            stream2.SetLength(0L);
                            current.Write(stream2);
                            if (stream.Length == stream2.Length)
                            {
                                stream.Position = 0L;
                                stream2.Position = 0L;
                                while (stream.Position != stream.Length)
                                {
                                    if (stream.ReadByte() != stream2.ReadByte())
                                    {
                                        break;
                                    }
                                }
                                if (stream.Position == stream.Length)
                                {
                                    goto Label_01D5;
                                }
                            }
                        }
                        goto Label_01F4;
                    Label_01D5:
                        type2 = type;
                    }
                    finally
                    {
                        if (stream != null)
                        {
                            stream.Close();
                        }
                        if (stream2 != null)
                        {
                            stream2.Close();
                        }
                    }
                    return type2;
                }
            Label_01F4:
                xs.Add(schemaSerializable);
                return type;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            internal void method_0()
            {
                this.dataColumn_0 = base.Columns["ID"];
                this.dataColumn_1 = base.Columns["id_faktor"];
                this.dataColumn_2 = base.Columns["sh_faktor"];
                this.dataColumn_3 = base.Columns["ctm_name"];
                this.dataColumn_4 = base.Columns["ctmid"];
                this.dataColumn_5 = base.Columns["Com_PDate"];
                this.dataColumn_6 = base.Columns["Com_JPrice"];
                this.dataColumn_7 = base.Columns["Number1"];
                this.dataColumn_8 = base.Columns["Tick1"];
                this.dataColumn_9 = base.Columns["Tick2"];
                this.dataColumn_10 = base.Columns["Text1"];
                this.dataColumn_11 = base.Columns["Richtext1"];
                this.dataColumn_12 = base.Columns["Text2"];
                this.dataColumn_13 = base.Columns["Number3"];
                this.dataColumn_14 = base.Columns["Richtext2"];
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            private void method_1()
            {
                this.dataColumn_0 = new DataColumn("ID", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_0);
                this.dataColumn_1 = new DataColumn("id_faktor", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_1);
                this.dataColumn_2 = new DataColumn("sh_faktor", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_2);
                this.dataColumn_3 = new DataColumn("ctm_name", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_3);
                this.dataColumn_4 = new DataColumn("ctmid", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_4);
                this.dataColumn_5 = new DataColumn("Com_PDate", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_5);
                this.dataColumn_6 = new DataColumn("Com_JPrice", typeof(double), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_6);
                this.dataColumn_7 = new DataColumn("Number1", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_7);
                this.dataColumn_8 = new DataColumn("Tick1", typeof(bool), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_8);
                this.dataColumn_9 = new DataColumn("Tick2", typeof(bool), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_9);
                this.dataColumn_10 = new DataColumn("Text1", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_10);
                this.dataColumn_11 = new DataColumn("Richtext1", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_11);
                this.dataColumn_12 = new DataColumn("Text2", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_12);
                this.dataColumn_13 = new DataColumn("Number3", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_13);
                this.dataColumn_14 = new DataColumn("Richtext2", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_14);
                base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[] { this.dataColumn_0 }, true));
                this.dataColumn_0.AutoIncrement = true;
                this.dataColumn_0.AutoIncrementSeed = -1L;
                this.dataColumn_0.AutoIncrementStep = -1L;
                this.dataColumn_0.AllowDBNull = false;
                this.dataColumn_0.ReadOnly = true;
                this.dataColumn_0.Unique = true;
                this.dataColumn_2.MaxLength = 0xff;
                this.dataColumn_3.MaxLength = 0xff;
                this.dataColumn_5.MaxLength = 0xff;
                this.dataColumn_10.MaxLength = 0xff;
                this.dataColumn_11.MaxLength = 0x7fffffff;
                this.dataColumn_12.MaxLength = 0xff;
                this.dataColumn_14.MaxLength = 0x7fffffff;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new n_hesabdataDataSet.shfaktorRow(builder);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public n_hesabdataDataSet.shfaktorRow NewshfaktorRow()
            {
                return (n_hesabdataDataSet.shfaktorRow) base.NewRow();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override void OnRowChanged(DataRowChangeEventArgs e)
            {
                base.OnRowChanged(e);
                if (this.shfaktorRowChangeEventHandler_1 != null)
                {
                    this.shfaktorRowChangeEventHandler_1(this, new n_hesabdataDataSet.shfaktorRowChangeEvent((n_hesabdataDataSet.shfaktorRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowChanging(DataRowChangeEventArgs e)
            {
                base.OnRowChanging(e);
                if (this.shfaktorRowChangeEventHandler_0 != null)
                {
                    this.shfaktorRowChangeEventHandler_0(this, new n_hesabdataDataSet.shfaktorRowChangeEvent((n_hesabdataDataSet.shfaktorRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowDeleted(DataRowChangeEventArgs e)
            {
                base.OnRowDeleted(e);
                if (this.shfaktorRowChangeEventHandler_3 != null)
                {
                    this.shfaktorRowChangeEventHandler_3(this, new n_hesabdataDataSet.shfaktorRowChangeEvent((n_hesabdataDataSet.shfaktorRow) e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override void OnRowDeleting(DataRowChangeEventArgs e)
            {
                base.OnRowDeleting(e);
                if (this.shfaktorRowChangeEventHandler_2 != null)
                {
                    this.shfaktorRowChangeEventHandler_2(this, new n_hesabdataDataSet.shfaktorRowChangeEvent((n_hesabdataDataSet.shfaktorRow) e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void RemoveshfaktorRow(n_hesabdataDataSet.shfaktorRow row)
            {
                base.Rows.Remove(row);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Com_JPriceColumn
            {
                get
                {
                    return this.dataColumn_6;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Com_PDateColumn
            {
                get
                {
                    return this.dataColumn_5;
                }
            }

            [Browsable(false), DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Count
            {
                get
                {
                    return base.Rows.Count;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn ctm_nameColumn
            {
                get
                {
                    return this.dataColumn_3;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn ctmidColumn
            {
                get
                {
                    return this.dataColumn_4;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn DataColumn_0
            {
                get
                {
                    return this.dataColumn_8;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn DataColumn_1
            {
                get
                {
                    return this.dataColumn_9;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn DataColumn_2
            {
                get
                {
                    return this.dataColumn_10;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn DataColumn_3
            {
                get
                {
                    return this.dataColumn_12;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn id_faktorColumn
            {
                get
                {
                    return this.dataColumn_1;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn IDColumn
            {
                get
                {
                    return this.dataColumn_0;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public n_hesabdataDataSet.shfaktorRow this[int index]
            {
                get
                {
                    return (n_hesabdataDataSet.shfaktorRow) base.Rows[index];
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Number1Column
            {
                get
                {
                    return this.dataColumn_7;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Number3Column
            {
                get
                {
                    return this.dataColumn_13;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Richtext1Column
            {
                get
                {
                    return this.dataColumn_11;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn Richtext2Column
            {
                get
                {
                    return this.dataColumn_14;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn sh_faktorColumn
            {
                get
                {
                    return this.dataColumn_2;
                }
            }
        }

        public class shfaktorRow : DataRow
        {
            private n_hesabdataDataSet.shfaktorDataTable shfaktorDataTable_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            internal shfaktorRow(DataRowBuilder rb) : base(rb)
            {
                Class16.AhRyqQNzr6TmT();
                this.shfaktorDataTable_0 = (n_hesabdataDataSet.shfaktorDataTable) base.Table;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsCom_JPriceNull()
            {
                return base.IsNull(this.shfaktorDataTable_0.Com_JPriceColumn);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsCom_PDateNull()
            {
                return base.IsNull(this.shfaktorDataTable_0.Com_PDateColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool Isctm_nameNull()
            {
                return base.IsNull(this.shfaktorDataTable_0.ctm_nameColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsctmidNull()
            {
                return base.IsNull(this.shfaktorDataTable_0.ctmidColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool Isid_faktorNull()
            {
                return base.IsNull(this.shfaktorDataTable_0.id_faktorColumn);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsNumber1Null()
            {
                return base.IsNull(this.shfaktorDataTable_0.Number1Column);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsNumber3Null()
            {
                return base.IsNull(this.shfaktorDataTable_0.Number3Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsRichtext1Null()
            {
                return base.IsNull(this.shfaktorDataTable_0.Richtext1Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool IsRichtext2Null()
            {
                return base.IsNull(this.shfaktorDataTable_0.Richtext2Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool Issh_faktorNull()
            {
                return base.IsNull(this.shfaktorDataTable_0.sh_faktorColumn);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool method_0()
            {
                return base.IsNull(this.shfaktorDataTable_0.DataColumn_0);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool method_1()
            {
                return base.IsNull(this.shfaktorDataTable_0.DataColumn_1);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool method_2()
            {
                return base.IsNull(this.shfaktorDataTable_0.DataColumn_2);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool method_3()
            {
                return base.IsNull(this.shfaktorDataTable_0.DataColumn_3);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetCom_JPriceNull()
            {
                base[this.shfaktorDataTable_0.Com_JPriceColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetCom_PDateNull()
            {
                base[this.shfaktorDataTable_0.Com_PDateColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void Setctm_nameNull()
            {
                base[this.shfaktorDataTable_0.ctm_nameColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetctmidNull()
            {
                base[this.shfaktorDataTable_0.ctmidColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void Setid_faktorNull()
            {
                base[this.shfaktorDataTable_0.id_faktorColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetNumber1Null()
            {
                base[this.shfaktorDataTable_0.Number1Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetNumber3Null()
            {
                base[this.shfaktorDataTable_0.Number3Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetRichtext1Null()
            {
                base[this.shfaktorDataTable_0.Richtext1Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetRichtext2Null()
            {
                base[this.shfaktorDataTable_0.Richtext2Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void Setsh_faktorNull()
            {
                base[this.shfaktorDataTable_0.sh_faktorColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetText1Null()
            {
                base[this.shfaktorDataTable_0.DataColumn_2] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetText2Null()
            {
                base[this.shfaktorDataTable_0.DataColumn_3] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetTick1Null()
            {
                base[this.shfaktorDataTable_0.DataColumn_0] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void SetTick2Null()
            {
                base[this.shfaktorDataTable_0.DataColumn_1] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public double Com_JPrice
            {
                get
                {
                    double num;
                    try
                    {
                        num = (double) base[this.shfaktorDataTable_0.Com_JPriceColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Com_JPrice' in table 'shfaktor' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.shfaktorDataTable_0.Com_JPriceColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public string Com_PDate
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.shfaktorDataTable_0.Com_PDateColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Com_PDate' in table 'shfaktor' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.shfaktorDataTable_0.Com_PDateColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public string ctm_name
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.shfaktorDataTable_0.ctm_nameColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'ctm_name' in table 'shfaktor' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.shfaktorDataTable_0.ctm_nameColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int ctmid
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.shfaktorDataTable_0.ctmidColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'ctmid' in table 'shfaktor' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.shfaktorDataTable_0.ctmidColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int ID
            {
                get
                {
                    return (int) base[this.shfaktorDataTable_0.IDColumn];
                }
                set
                {
                    base[this.shfaktorDataTable_0.IDColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int id_faktor
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.shfaktorDataTable_0.id_faktorColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'id_faktor' in table 'shfaktor' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.shfaktorDataTable_0.id_faktorColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int Number1
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.shfaktorDataTable_0.Number1Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number1' in table 'shfaktor' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.shfaktorDataTable_0.Number1Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Number3
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.shfaktorDataTable_0.Number3Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Number3' in table 'shfaktor' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.shfaktorDataTable_0.Number3Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string Richtext1
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.shfaktorDataTable_0.Richtext1Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Richtext1' in table 'shfaktor' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.shfaktorDataTable_0.Richtext1Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public string Richtext2
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.shfaktorDataTable_0.Richtext2Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Richtext2' in table 'shfaktor' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.shfaktorDataTable_0.Richtext2Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string sh_faktor
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.shfaktorDataTable_0.sh_faktorColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'sh_faktor' in table 'shfaktor' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.shfaktorDataTable_0.sh_faktorColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public string Text1
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.shfaktorDataTable_0.DataColumn_2];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Text1' in table 'shfaktor' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.shfaktorDataTable_0.DataColumn_2] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string Text2
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.shfaktorDataTable_0.DataColumn_3];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Text2' in table 'shfaktor' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.shfaktorDataTable_0.DataColumn_3] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool Tick1
            {
                get
                {
                    bool flag;
                    try
                    {
                        flag = (bool) base[this.shfaktorDataTable_0.DataColumn_0];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Tick1' in table 'shfaktor' is DBNull.", exception);
                    }
                    return flag;
                }
                set
                {
                    base[this.shfaktorDataTable_0.DataColumn_0] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool Tick2
            {
                get
                {
                    bool flag;
                    try
                    {
                        flag = (bool) base[this.shfaktorDataTable_0.DataColumn_1];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Tick2' in table 'shfaktor' is DBNull.", exception);
                    }
                    return flag;
                }
                set
                {
                    base[this.shfaktorDataTable_0.DataColumn_1] = value;
                }
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public class shfaktorRowChangeEvent : EventArgs
        {
            private DataRowAction dataRowAction_0;
            private n_hesabdataDataSet.shfaktorRow shfaktorRow_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public shfaktorRowChangeEvent(n_hesabdataDataSet.shfaktorRow row, DataRowAction action)
            {
                Class16.AhRyqQNzr6TmT();
                this.shfaktorRow_0 = row;
                this.dataRowAction_0 = action;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataRowAction Action
            {
                get
                {
                    return this.dataRowAction_0;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.shfaktorRow Row
            {
                get
                {
                    return this.shfaktorRow_0;
                }
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public delegate void shfaktorRowChangeEventHandler(object sender, n_hesabdataDataSet.shfaktorRowChangeEvent e);

        [Serializable, XmlSchemaProvider("GetTypedTableSchema")]
        public class tovzihpishDataTable : TypedTableBase<n_hesabdataDataSet.tovzihpishRow>
        {
            private DataColumn dataColumn_0;
            private DataColumn dataColumn_1;
            private DataColumn dataColumn_2;
            private DataColumn dataColumn_3;
            private DataColumn dataColumn_4;
            private DataColumn dataColumn_5;
            private DataColumn dataColumn_6;
            private DataColumn dataColumn_7;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.tovzihpishRowChangeEventHandler tovzihpishRowChanged;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.tovzihpishRowChangeEventHandler tovzihpishRowChanging;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.tovzihpishRowChangeEventHandler tovzihpishRowDeleted;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.tovzihpishRowChangeEventHandler tovzihpishRowDeleting;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public tovzihpishDataTable()
            {
                Class16.AhRyqQNzr6TmT();
                base.TableName = "tovzihpish";
                this.BeginInit();
                this.method_1();
                this.EndInit();
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal tovzihpishDataTable(DataTable table)
            {
                Class16.AhRyqQNzr6TmT();
                base.TableName = table.TableName;
                if (table.CaseSensitive != table.DataSet.CaseSensitive)
                {
                    base.CaseSensitive = table.CaseSensitive;
                }
                if (table.Locale.ToString() != table.DataSet.Locale.ToString())
                {
                    base.Locale = table.Locale;
                }
                if (table.Namespace != table.DataSet.Namespace)
                {
                    base.Namespace = table.Namespace;
                }
                base.Prefix = table.Prefix;
                base.MinimumCapacity = table.MinimumCapacity;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected tovzihpishDataTable(SerializationInfo info, StreamingContext context) : base(info, context)
            {
                Class16.AhRyqQNzr6TmT();
                this.method_0();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void AddtovzihpishRow(n_hesabdataDataSet.tovzihpishRow row)
            {
                base.Rows.Add(row);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.tovzihpishRow AddtovzihpishRow(string sharh, int ess_id, int number1, string text1, double nfloat1, double nfloat2, string Richtext2)
            {
                n_hesabdataDataSet.tovzihpishRow row = (n_hesabdataDataSet.tovzihpishRow) base.NewRow();
                object[] objArray2 = new object[8];
                objArray2[1] = sharh;
                objArray2[2] = ess_id;
                objArray2[3] = number1;
                objArray2[4] = text1;
                objArray2[5] = nfloat1;
                objArray2[6] = nfloat2;
                objArray2[7] = Richtext2;
                object[] objArray = objArray2;
                row.ItemArray = objArray;
                base.Rows.Add(row);
                return row;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public override DataTable Clone()
            {
                n_hesabdataDataSet.tovzihpishDataTable table = (n_hesabdataDataSet.tovzihpishDataTable) base.Clone();
                table.method_0();
                return table;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override DataTable CreateInstance()
            {
                return new n_hesabdataDataSet.tovzihpishDataTable();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public n_hesabdataDataSet.tovzihpishRow FindByID(int ID)
            {
                return (n_hesabdataDataSet.tovzihpishRow) base.Rows.Find(new object[] { ID });
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override Type GetRowType()
            {
                return typeof(n_hesabdataDataSet.tovzihpishRow);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
            {
                XmlSchemaComplexType type = new XmlSchemaComplexType();
                XmlSchemaSequence sequence = new XmlSchemaSequence();
                n_hesabdataDataSet set = new n_hesabdataDataSet();
                XmlSchemaAny item = new XmlSchemaAny {
                    Namespace = "http://www.w3.org/2001/XMLSchema",
                    MinOccurs = 0M,
                    MaxOccurs = 79228162514264337593543950335M,
                    ProcessContents = XmlSchemaContentProcessing.Lax
                };
                sequence.Items.Add(item);
                XmlSchemaAny any2 = new XmlSchemaAny {
                    Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1",
                    MinOccurs = 1M,
                    ProcessContents = XmlSchemaContentProcessing.Lax
                };
                sequence.Items.Add(any2);
                XmlSchemaAttribute attribute = new XmlSchemaAttribute {
                    Name = "namespace",
                    FixedValue = set.Namespace
                };
                type.Attributes.Add(attribute);
                XmlSchemaAttribute attribute2 = new XmlSchemaAttribute {
                    Name = "tableTypeName",
                    FixedValue = "tovzihpishDataTable"
                };
                type.Attributes.Add(attribute2);
                type.Particle = sequence;
                XmlSchema schemaSerializable = set.GetSchemaSerializable();
                if (xs.Contains(schemaSerializable.TargetNamespace))
                {
                    XmlSchemaComplexType type2;
                    MemoryStream stream = new MemoryStream();
                    MemoryStream stream2 = new MemoryStream();
                    try
                    {
                        XmlSchema current = null;
                        schemaSerializable.Write(stream);
                        IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            current = (XmlSchema) enumerator.Current;
                            stream2.SetLength(0L);
                            current.Write(stream2);
                            if (stream.Length == stream2.Length)
                            {
                                stream.Position = 0L;
                                stream2.Position = 0L;
                                while (stream.Position != stream.Length)
                                {
                                    if (stream.ReadByte() != stream2.ReadByte())
                                    {
                                        break;
                                    }
                                }
                                if (stream.Position == stream.Length)
                                {
                                    goto Label_01D5;
                                }
                            }
                        }
                        goto Label_01F4;
                    Label_01D5:
                        type2 = type;
                    }
                    finally
                    {
                        if (stream != null)
                        {
                            stream.Close();
                        }
                        if (stream2 != null)
                        {
                            stream2.Close();
                        }
                    }
                    return type2;
                }
            Label_01F4:
                xs.Add(schemaSerializable);
                return type;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal void method_0()
            {
                this.dataColumn_0 = base.Columns["ID"];
                this.dataColumn_1 = base.Columns["sharh"];
                this.dataColumn_2 = base.Columns["ess_id"];
                this.dataColumn_3 = base.Columns["number1"];
                this.dataColumn_4 = base.Columns["text1"];
                this.dataColumn_5 = base.Columns["nfloat1"];
                this.dataColumn_6 = base.Columns["nfloat2"];
                this.dataColumn_7 = base.Columns["Richtext2"];
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            private void method_1()
            {
                this.dataColumn_0 = new DataColumn("ID", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_0);
                this.dataColumn_1 = new DataColumn("sharh", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_1);
                this.dataColumn_2 = new DataColumn("ess_id", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_2);
                this.dataColumn_3 = new DataColumn("number1", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_3);
                this.dataColumn_4 = new DataColumn("text1", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_4);
                this.dataColumn_5 = new DataColumn("nfloat1", typeof(double), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_5);
                this.dataColumn_6 = new DataColumn("nfloat2", typeof(double), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_6);
                this.dataColumn_7 = new DataColumn("Richtext2", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_7);
                base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[] { this.dataColumn_0 }, true));
                this.dataColumn_0.AutoIncrement = true;
                this.dataColumn_0.AutoIncrementSeed = -1L;
                this.dataColumn_0.AutoIncrementStep = -1L;
                this.dataColumn_0.AllowDBNull = false;
                this.dataColumn_0.ReadOnly = true;
                this.dataColumn_0.Unique = true;
                this.dataColumn_1.MaxLength = 0x7fffffff;
                this.dataColumn_4.MaxLength = 0xff;
                this.dataColumn_7.MaxLength = 0x7fffffff;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new n_hesabdataDataSet.tovzihpishRow(builder);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.tovzihpishRow NewtovzihpishRow()
            {
                return (n_hesabdataDataSet.tovzihpishRow) base.NewRow();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override void OnRowChanged(DataRowChangeEventArgs e)
            {
                base.OnRowChanged(e);
                if (this.tovzihpishRowChangeEventHandler_1 != null)
                {
                    this.tovzihpishRowChangeEventHandler_1(this, new n_hesabdataDataSet.tovzihpishRowChangeEvent((n_hesabdataDataSet.tovzihpishRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowChanging(DataRowChangeEventArgs e)
            {
                base.OnRowChanging(e);
                if (this.tovzihpishRowChangeEventHandler_0 != null)
                {
                    this.tovzihpishRowChangeEventHandler_0(this, new n_hesabdataDataSet.tovzihpishRowChangeEvent((n_hesabdataDataSet.tovzihpishRow) e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override void OnRowDeleted(DataRowChangeEventArgs e)
            {
                base.OnRowDeleted(e);
                if (this.tovzihpishRowChangeEventHandler_3 != null)
                {
                    this.tovzihpishRowChangeEventHandler_3(this, new n_hesabdataDataSet.tovzihpishRowChangeEvent((n_hesabdataDataSet.tovzihpishRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override void OnRowDeleting(DataRowChangeEventArgs e)
            {
                base.OnRowDeleting(e);
                if (this.tovzihpishRowChangeEventHandler_2 != null)
                {
                    this.tovzihpishRowChangeEventHandler_2(this, new n_hesabdataDataSet.tovzihpishRowChangeEvent((n_hesabdataDataSet.tovzihpishRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void RemovetovzihpishRow(n_hesabdataDataSet.tovzihpishRow row)
            {
                base.Rows.Remove(row);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Browsable(false), DebuggerNonUserCode]
            public int Count
            {
                get
                {
                    return base.Rows.Count;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn DataColumn_0
            {
                get
                {
                    return this.dataColumn_4;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn ess_idColumn
            {
                get
                {
                    return this.dataColumn_2;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn IDColumn
            {
                get
                {
                    return this.dataColumn_0;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public n_hesabdataDataSet.tovzihpishRow this[int index]
            {
                get
                {
                    return (n_hesabdataDataSet.tovzihpishRow) base.Rows[index];
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn nfloat1Column
            {
                get
                {
                    return this.dataColumn_5;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn nfloat2Column
            {
                get
                {
                    return this.dataColumn_6;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn number1Column
            {
                get
                {
                    return this.dataColumn_3;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn Richtext2Column
            {
                get
                {
                    return this.dataColumn_7;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn sharhColumn
            {
                get
                {
                    return this.dataColumn_1;
                }
            }
        }

        public class tovzihpishRow : DataRow
        {
            private n_hesabdataDataSet.tovzihpishDataTable tovzihpishDataTable_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            internal tovzihpishRow(DataRowBuilder rb) : base(rb)
            {
                Class16.AhRyqQNzr6TmT();
                this.tovzihpishDataTable_0 = (n_hesabdataDataSet.tovzihpishDataTable) base.Table;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool Isess_idNull()
            {
                return base.IsNull(this.tovzihpishDataTable_0.ess_idColumn);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool Isnfloat1Null()
            {
                return base.IsNull(this.tovzihpishDataTable_0.nfloat1Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool Isnfloat2Null()
            {
                return base.IsNull(this.tovzihpishDataTable_0.nfloat2Column);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool Isnumber1Null()
            {
                return base.IsNull(this.tovzihpishDataTable_0.number1Column);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IsRichtext2Null()
            {
                return base.IsNull(this.tovzihpishDataTable_0.Richtext2Column);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public bool IssharhNull()
            {
                return base.IsNull(this.tovzihpishDataTable_0.sharhColumn);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public bool method_0()
            {
                return base.IsNull(this.tovzihpishDataTable_0.DataColumn_0);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void Setess_idNull()
            {
                base[this.tovzihpishDataTable_0.ess_idColumn] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void Setnfloat1Null()
            {
                base[this.tovzihpishDataTable_0.nfloat1Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void Setnfloat2Null()
            {
                base[this.tovzihpishDataTable_0.nfloat2Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void Setnumber1Null()
            {
                base[this.tovzihpishDataTable_0.number1Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetRichtext2Null()
            {
                base[this.tovzihpishDataTable_0.Richtext2Column] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void SetsharhNull()
            {
                base[this.tovzihpishDataTable_0.sharhColumn] = Convert.DBNull;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void Settext1Null()
            {
                base[this.tovzihpishDataTable_0.DataColumn_0] = Convert.DBNull;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int ess_id
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.tovzihpishDataTable_0.ess_idColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'ess_id' in table 'tovzihpish' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.tovzihpishDataTable_0.ess_idColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int ID
            {
                get
                {
                    return (int) base[this.tovzihpishDataTable_0.IDColumn];
                }
                set
                {
                    base[this.tovzihpishDataTable_0.IDColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public double nfloat1
            {
                get
                {
                    double num;
                    try
                    {
                        num = (double) base[this.tovzihpishDataTable_0.nfloat1Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'nfloat1' in table 'tovzihpish' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.tovzihpishDataTable_0.nfloat1Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public double nfloat2
            {
                get
                {
                    double num;
                    try
                    {
                        num = (double) base[this.tovzihpishDataTable_0.nfloat2Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'nfloat2' in table 'tovzihpish' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.tovzihpishDataTable_0.nfloat2Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int number1
            {
                get
                {
                    int num;
                    try
                    {
                        num = (int) base[this.tovzihpishDataTable_0.number1Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'number1' in table 'tovzihpish' is DBNull.", exception);
                    }
                    return num;
                }
                set
                {
                    base[this.tovzihpishDataTable_0.number1Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string Richtext2
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.tovzihpishDataTable_0.Richtext2Column];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'Richtext2' in table 'tovzihpish' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.tovzihpishDataTable_0.Richtext2Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string sharh
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.tovzihpishDataTable_0.sharhColumn];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'sharh' in table 'tovzihpish' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.tovzihpishDataTable_0.sharhColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string text1
            {
                get
                {
                    string str;
                    try
                    {
                        str = (string) base[this.tovzihpishDataTable_0.DataColumn_0];
                    }
                    catch (InvalidCastException exception)
                    {
                        throw new StrongTypingException("The value for column 'text1' in table 'tovzihpish' is DBNull.", exception);
                    }
                    return str;
                }
                set
                {
                    base[this.tovzihpishDataTable_0.DataColumn_0] = value;
                }
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public class tovzihpishRowChangeEvent : EventArgs
        {
            private DataRowAction dataRowAction_0;
            private n_hesabdataDataSet.tovzihpishRow tovzihpishRow_0;

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public tovzihpishRowChangeEvent(n_hesabdataDataSet.tovzihpishRow row, DataRowAction action)
            {
                Class16.AhRyqQNzr6TmT();
                this.tovzihpishRow_0 = row;
                this.dataRowAction_0 = action;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataRowAction Action
            {
                get
                {
                    return this.dataRowAction_0;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.tovzihpishRow Row
            {
                get
                {
                    return this.tovzihpishRow_0;
                }
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public delegate void tovzihpishRowChangeEventHandler(object sender, n_hesabdataDataSet.tovzihpishRowChangeEvent e);

        [Serializable, XmlSchemaProvider("GetTypedTableSchema")]
        public class usersettingDataTable : TypedTableBase<n_hesabdataDataSet.usersettingRow>
        {
            private DataColumn dataColumn_0;
            private DataColumn dataColumn_1;
            private DataColumn dataColumn_10;
            private DataColumn dataColumn_11;
            private DataColumn dataColumn_12;
            private DataColumn dataColumn_13;
            private DataColumn dataColumn_14;
            private DataColumn dataColumn_15;
            private DataColumn dataColumn_16;
            private DataColumn dataColumn_17;
            private DataColumn dataColumn_18;
            private DataColumn dataColumn_2;
            private DataColumn dataColumn_3;
            private DataColumn dataColumn_4;
            private DataColumn dataColumn_5;
            private DataColumn dataColumn_6;
            private DataColumn dataColumn_7;
            private DataColumn dataColumn_8;
            private DataColumn dataColumn_9;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.usersettingRowChangeEventHandler usersettingRowChanged;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.usersettingRowChangeEventHandler usersettingRowChanging;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.usersettingRowChangeEventHandler usersettingRowDeleted;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public event n_hesabdataDataSet.usersettingRowChangeEventHandler usersettingRowDeleting;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public usersettingDataTable()
            {
                Class16.AhRyqQNzr6TmT();
                base.TableName = "usersetting";
                this.BeginInit();
                this.method_1();
                this.EndInit();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            internal usersettingDataTable(DataTable table)
            {
                Class16.AhRyqQNzr6TmT();
                base.TableName = table.TableName;
                if (table.CaseSensitive != table.DataSet.CaseSensitive)
                {
                    base.CaseSensitive = table.CaseSensitive;
                }
                if (table.Locale.ToString() != table.DataSet.Locale.ToString())
                {
                    base.Locale = table.Locale;
                }
                if (table.Namespace != table.DataSet.Namespace)
                {
                    base.Namespace = table.Namespace;
                }
                base.Prefix = table.Prefix;
                base.MinimumCapacity = table.MinimumCapacity;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected usersettingDataTable(SerializationInfo info, StreamingContext context) : base(info, context)
            {
                Class16.AhRyqQNzr6TmT();
                this.method_0();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public void AddusersettingRow(n_hesabdataDataSet.usersettingRow row)
            {
                base.Rows.Add(row);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public n_hesabdataDataSet.usersettingRow AddusersettingRow(int OrderIndex, string OrderName, int Orderidasli, int TahvilIndex, string TahvilName, int Tahvilidasli, int TamirIndex, string TamirName, int Tamiridasli, int UserIndex1, int UserIndex2, int UserIndex3, int UserIndex4, int UserIndex5, int UserIndex6, int UserIndex7, int UserIndex8, int UserIndex9)
            {
                n_hesabdataDataSet.usersettingRow row = (n_hesabdataDataSet.usersettingRow) base.NewRow();
                object[] objArray2 = new object[0x13];
                objArray2[1] = OrderIndex;
                objArray2[2] = OrderName;
                objArray2[3] = Orderidasli;
                objArray2[4] = TahvilIndex;
                objArray2[5] = TahvilName;
                objArray2[6] = Tahvilidasli;
                objArray2[7] = TamirIndex;
                objArray2[8] = TamirName;
                objArray2[9] = Tamiridasli;
                objArray2[10] = UserIndex1;
                objArray2[11] = UserIndex2;
                objArray2[12] = UserIndex3;
                objArray2[13] = UserIndex4;
                objArray2[14] = UserIndex5;
                objArray2[15] = UserIndex6;
                objArray2[0x10] = UserIndex7;
                objArray2[0x11] = UserIndex8;
                objArray2[0x12] = UserIndex9;
                object[] objArray = objArray2;
                row.ItemArray = objArray;
                base.Rows.Add(row);
                return row;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public override DataTable Clone()
            {
                n_hesabdataDataSet.usersettingDataTable table = (n_hesabdataDataSet.usersettingDataTable) base.Clone();
                table.method_0();
                return table;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override DataTable CreateInstance()
            {
                return new n_hesabdataDataSet.usersettingDataTable();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public n_hesabdataDataSet.usersettingRow FindByID(int ID)
            {
                return (n_hesabdataDataSet.usersettingRow) base.Rows.Find(new object[] { ID });
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            protected override Type GetRowType()
            {
                return typeof(n_hesabdataDataSet.usersettingRow);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
            {
                XmlSchemaComplexType type = new XmlSchemaComplexType();
                XmlSchemaSequence sequence = new XmlSchemaSequence();
                n_hesabdataDataSet set = new n_hesabdataDataSet();
                XmlSchemaAny item = new XmlSchemaAny {
                    Namespace = "http://www.w3.org/2001/XMLSchema",
                    MinOccurs = 0M,
                    MaxOccurs = 79228162514264337593543950335M,
                    ProcessContents = XmlSchemaContentProcessing.Lax
                };
                sequence.Items.Add(item);
                XmlSchemaAny any2 = new XmlSchemaAny {
                    Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1",
                    MinOccurs = 1M,
                    ProcessContents = XmlSchemaContentProcessing.Lax
                };
                sequence.Items.Add(any2);
                XmlSchemaAttribute attribute = new XmlSchemaAttribute {
                    Name = "namespace",
                    FixedValue = set.Namespace
                };
                type.Attributes.Add(attribute);
                XmlSchemaAttribute attribute2 = new XmlSchemaAttribute {
                    Name = "tableTypeName",
                    FixedValue = "usersettingDataTable"
                };
                type.Attributes.Add(attribute2);
                type.Particle = sequence;
                XmlSchema schemaSerializable = set.GetSchemaSerializable();
                if (xs.Contains(schemaSerializable.TargetNamespace))
                {
                    XmlSchemaComplexType type2;
                    MemoryStream stream = new MemoryStream();
                    MemoryStream stream2 = new MemoryStream();
                    try
                    {
                        XmlSchema current = null;
                        schemaSerializable.Write(stream);
                        IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            current = (XmlSchema) enumerator.Current;
                            stream2.SetLength(0L);
                            current.Write(stream2);
                            if (stream.Length == stream2.Length)
                            {
                                stream.Position = 0L;
                                stream2.Position = 0L;
                                while (stream.Position != stream.Length)
                                {
                                    if (stream.ReadByte() != stream2.ReadByte())
                                    {
                                        break;
                                    }
                                }
                                if (stream.Position == stream.Length)
                                {
                                    goto Label_01D5;
                                }
                            }
                        }
                        goto Label_01F4;
                    Label_01D5:
                        type2 = type;
                    }
                    finally
                    {
                        if (stream != null)
                        {
                            stream.Close();
                        }
                        if (stream2 != null)
                        {
                            stream2.Close();
                        }
                    }
                    return type2;
                }
            Label_01F4:
                xs.Add(schemaSerializable);
                return type;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            internal void method_0()
            {
                this.dataColumn_0 = base.Columns["ID"];
                this.dataColumn_1 = base.Columns["OrderIndex"];
                this.dataColumn_2 = base.Columns["OrderName"];
                this.dataColumn_3 = base.Columns["Orderidasli"];
                this.dataColumn_4 = base.Columns["TahvilIndex"];
                this.dataColumn_5 = base.Columns["TahvilName"];
                this.dataColumn_6 = base.Columns["Tahvilidasli"];
                this.dataColumn_7 = base.Columns["TamirIndex"];
                this.dataColumn_8 = base.Columns["TamirName"];
                this.dataColumn_9 = base.Columns["Tamiridasli"];
                this.dataColumn_10 = base.Columns["UserIndex1"];
                this.dataColumn_11 = base.Columns["UserIndex2"];
                this.dataColumn_12 = base.Columns["UserIndex3"];
                this.dataColumn_13 = base.Columns["UserIndex4"];
                this.dataColumn_14 = base.Columns["UserIndex5"];
                this.dataColumn_15 = base.Columns["UserIndex6"];
                this.dataColumn_16 = base.Columns["UserIndex7"];
                this.dataColumn_17 = base.Columns["UserIndex8"];
                this.dataColumn_18 = base.Columns["UserIndex9"];
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            private void method_1()
            {
                this.dataColumn_0 = new DataColumn("ID", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_0);
                this.dataColumn_1 = new DataColumn("OrderIndex", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_1);
                this.dataColumn_2 = new DataColumn("OrderName", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_2);
                this.dataColumn_3 = new DataColumn("Orderidasli", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_3);
                this.dataColumn_4 = new DataColumn("TahvilIndex", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_4);
                this.dataColumn_5 = new DataColumn("TahvilName", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_5);
                this.dataColumn_6 = new DataColumn("Tahvilidasli", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_6);
                this.dataColumn_7 = new DataColumn("TamirIndex", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_7);
                this.dataColumn_8 = new DataColumn("TamirName", typeof(string), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_8);
                this.dataColumn_9 = new DataColumn("Tamiridasli", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_9);
                this.dataColumn_10 = new DataColumn("UserIndex1", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_10);
                this.dataColumn_11 = new DataColumn("UserIndex2", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_11);
                this.dataColumn_12 = new DataColumn("UserIndex3", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_12);
                this.dataColumn_13 = new DataColumn("UserIndex4", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_13);
                this.dataColumn_14 = new DataColumn("UserIndex5", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_14);
                this.dataColumn_15 = new DataColumn("UserIndex6", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_15);
                this.dataColumn_16 = new DataColumn("UserIndex7", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_16);
                this.dataColumn_17 = new DataColumn("UserIndex8", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_17);
                this.dataColumn_18 = new DataColumn("UserIndex9", typeof(int), null, MappingType.Element);
                base.Columns.Add(this.dataColumn_18);
                base.Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[] { this.dataColumn_0 }, true));
                this.dataColumn_0.AutoIncrement = true;
                this.dataColumn_0.AutoIncrementSeed = -1L;
                this.dataColumn_0.AutoIncrementStep = -1L;
                this.dataColumn_0.AllowDBNull = false;
                this.dataColumn_0.ReadOnly = true;
                this.dataColumn_0.Unique = true;
                this.dataColumn_1.AllowDBNull = false;
                this.dataColumn_2.AllowDBNull = false;
                this.dataColumn_2.MaxLength = 0xff;
                this.dataColumn_3.AllowDBNull = false;
                this.dataColumn_4.AllowDBNull = false;
                this.dataColumn_5.AllowDBNull = false;
                this.dataColumn_5.MaxLength = 0xff;
                this.dataColumn_6.AllowDBNull = false;
                this.dataColumn_7.AllowDBNull = false;
                this.dataColumn_8.AllowDBNull = false;
                this.dataColumn_8.MaxLength = 0xff;
                this.dataColumn_9.AllowDBNull = false;
                this.dataColumn_10.AllowDBNull = false;
                this.dataColumn_11.AllowDBNull = false;
                this.dataColumn_12.AllowDBNull = false;
                this.dataColumn_13.AllowDBNull = false;
                this.dataColumn_14.AllowDBNull = false;
                this.dataColumn_15.AllowDBNull = false;
                this.dataColumn_16.AllowDBNull = false;
                this.dataColumn_17.AllowDBNull = false;
                this.dataColumn_18.AllowDBNull = false;
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
            {
                return new n_hesabdataDataSet.usersettingRow(builder);
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.usersettingRow NewusersettingRow()
            {
                return (n_hesabdataDataSet.usersettingRow) base.NewRow();
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override void OnRowChanged(DataRowChangeEventArgs e)
            {
                base.OnRowChanged(e);
                if (this.usersettingRowChangeEventHandler_1 != null)
                {
                    this.usersettingRowChangeEventHandler_1(this, new n_hesabdataDataSet.usersettingRowChangeEvent((n_hesabdataDataSet.usersettingRow) e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override void OnRowChanging(DataRowChangeEventArgs e)
            {
                base.OnRowChanging(e);
                if (this.usersettingRowChangeEventHandler_0 != null)
                {
                    this.usersettingRowChangeEventHandler_0(this, new n_hesabdataDataSet.usersettingRowChangeEvent((n_hesabdataDataSet.usersettingRow) e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override void OnRowDeleted(DataRowChangeEventArgs e)
            {
                base.OnRowDeleted(e);
                if (this.usersettingRowChangeEventHandler_3 != null)
                {
                    this.usersettingRowChangeEventHandler_3(this, new n_hesabdataDataSet.usersettingRowChangeEvent((n_hesabdataDataSet.usersettingRow) e.Row, e.Action));
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            protected override void OnRowDeleting(DataRowChangeEventArgs e)
            {
                base.OnRowDeleting(e);
                if (this.usersettingRowChangeEventHandler_2 != null)
                {
                    this.usersettingRowChangeEventHandler_2(this, new n_hesabdataDataSet.usersettingRowChangeEvent((n_hesabdataDataSet.usersettingRow) e.Row, e.Action));
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public void RemoveusersettingRow(n_hesabdataDataSet.usersettingRow row)
            {
                base.Rows.Remove(row);
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), Browsable(false), DebuggerNonUserCode]
            public int Count
            {
                get
                {
                    return base.Rows.Count;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn IDColumn
            {
                get
                {
                    return this.dataColumn_0;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public n_hesabdataDataSet.usersettingRow this[int index]
            {
                get
                {
                    return (n_hesabdataDataSet.usersettingRow) base.Rows[index];
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn OrderidasliColumn
            {
                get
                {
                    return this.dataColumn_3;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OrderIndexColumn
            {
                get
                {
                    return this.dataColumn_1;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn OrderNameColumn
            {
                get
                {
                    return this.dataColumn_2;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn TahvilidasliColumn
            {
                get
                {
                    return this.dataColumn_6;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn TahvilIndexColumn
            {
                get
                {
                    return this.dataColumn_4;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn TahvilNameColumn
            {
                get
                {
                    return this.dataColumn_5;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn TamiridasliColumn
            {
                get
                {
                    return this.dataColumn_9;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn TamirIndexColumn
            {
                get
                {
                    return this.dataColumn_7;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn TamirNameColumn
            {
                get
                {
                    return this.dataColumn_8;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn UserIndex1Column
            {
                get
                {
                    return this.dataColumn_10;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn UserIndex2Column
            {
                get
                {
                    return this.dataColumn_11;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn UserIndex3Column
            {
                get
                {
                    return this.dataColumn_12;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn UserIndex4Column
            {
                get
                {
                    return this.dataColumn_13;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn UserIndex5Column
            {
                get
                {
                    return this.dataColumn_14;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn UserIndex6Column
            {
                get
                {
                    return this.dataColumn_15;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn UserIndex7Column
            {
                get
                {
                    return this.dataColumn_16;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public DataColumn UserIndex8Column
            {
                get
                {
                    return this.dataColumn_17;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataColumn UserIndex9Column
            {
                get
                {
                    return this.dataColumn_18;
                }
            }
        }

        public class usersettingRow : DataRow
        {
            private n_hesabdataDataSet.usersettingDataTable usersettingDataTable_0;

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            internal usersettingRow(DataRowBuilder rb) : base(rb)
            {
                Class16.AhRyqQNzr6TmT();
                this.usersettingDataTable_0 = (n_hesabdataDataSet.usersettingDataTable) base.Table;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int ID
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.IDColumn];
                }
                set
                {
                    base[this.usersettingDataTable_0.IDColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Orderidasli
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.OrderidasliColumn];
                }
                set
                {
                    base[this.usersettingDataTable_0.OrderidasliColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int OrderIndex
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.OrderIndexColumn];
                }
                set
                {
                    base[this.usersettingDataTable_0.OrderIndexColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public string OrderName
            {
                get
                {
                    return (string) base[this.usersettingDataTable_0.OrderNameColumn];
                }
                set
                {
                    base[this.usersettingDataTable_0.OrderNameColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Tahvilidasli
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.TahvilidasliColumn];
                }
                set
                {
                    base[this.usersettingDataTable_0.TahvilidasliColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int TahvilIndex
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.TahvilIndexColumn];
                }
                set
                {
                    base[this.usersettingDataTable_0.TahvilIndexColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string TahvilName
            {
                get
                {
                    return (string) base[this.usersettingDataTable_0.TahvilNameColumn];
                }
                set
                {
                    base[this.usersettingDataTable_0.TahvilNameColumn] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int Tamiridasli
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.TamiridasliColumn];
                }
                set
                {
                    base[this.usersettingDataTable_0.TamiridasliColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int TamirIndex
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.TamirIndexColumn];
                }
                set
                {
                    base[this.usersettingDataTable_0.TamirIndexColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public string TamirName
            {
                get
                {
                    return (string) base[this.usersettingDataTable_0.TamirNameColumn];
                }
                set
                {
                    base[this.usersettingDataTable_0.TamirNameColumn] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int UserIndex1
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.UserIndex1Column];
                }
                set
                {
                    base[this.usersettingDataTable_0.UserIndex1Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int UserIndex2
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.UserIndex2Column];
                }
                set
                {
                    base[this.usersettingDataTable_0.UserIndex2Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int UserIndex3
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.UserIndex3Column];
                }
                set
                {
                    base[this.usersettingDataTable_0.UserIndex3Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int UserIndex4
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.UserIndex4Column];
                }
                set
                {
                    base[this.usersettingDataTable_0.UserIndex4Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int UserIndex5
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.UserIndex5Column];
                }
                set
                {
                    base[this.usersettingDataTable_0.UserIndex5Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int UserIndex6
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.UserIndex6Column];
                }
                set
                {
                    base[this.usersettingDataTable_0.UserIndex6Column] = value;
                }
            }

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public int UserIndex7
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.UserIndex7Column];
                }
                set
                {
                    base[this.usersettingDataTable_0.UserIndex7Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int UserIndex8
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.UserIndex8Column];
                }
                set
                {
                    base[this.usersettingDataTable_0.UserIndex8Column] = value;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public int UserIndex9
            {
                get
                {
                    return (int) base[this.usersettingDataTable_0.UserIndex9Column];
                }
                set
                {
                    base[this.usersettingDataTable_0.UserIndex9Column] = value;
                }
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public class usersettingRowChangeEvent : EventArgs
        {
            private DataRowAction dataRowAction_0;
            private n_hesabdataDataSet.usersettingRow usersettingRow_0;

            [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0"), DebuggerNonUserCode]
            public usersettingRowChangeEvent(n_hesabdataDataSet.usersettingRow row, DataRowAction action)
            {
                Class16.AhRyqQNzr6TmT();
                this.usersettingRow_0 = row;
                this.dataRowAction_0 = action;
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public DataRowAction Action
            {
                get
                {
                    return this.dataRowAction_0;
                }
            }

            [DebuggerNonUserCode, GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
            public n_hesabdataDataSet.usersettingRow Row
            {
                get
                {
                    return this.usersettingRow_0;
                }
            }
        }

        [GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
        public delegate void usersettingRowChangeEventHandler(object sender, n_hesabdataDataSet.usersettingRowChangeEvent e);
    }
}

