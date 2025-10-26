namespace TakHesab.SMSService
{
    using System;
    using System.CodeDom.Compiler;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Xml.Serialization;

    [Serializable, XmlType(Namespace="http://tempuri.org/"), GeneratedCode("System.Xml", "4.0.30319.34209"), DebuggerStepThrough, DesignerCategory("code")]
    public class News
    {
        private DateTime dateTime_0;
        private int int_0;
        private int int_1;
        private int int_2;
        private int int_3;
        private int int_4;
        private int int_5;
        private string string_0;
        private DateTime ubIrgxauke3;
        private string YkSrgRvNixU;

        public News()
        {
            Class16.AhRyqQNzr6TmT();
        }

        public int ByResellerId
        {
            get
            {
                return this.int_3;
            }
            set
            {
                this.int_3 = value;
            }
        }

        public DateTime ExpireDate
        {
            get
            {
                return this.ubIrgxauke3;
            }
            set
            {
                this.ubIrgxauke3 = value;
            }
        }

        public int Id
        {
            get
            {
                return this.int_0;
            }
            set
            {
                this.int_0 = value;
            }
        }

        public DateTime PostDate
        {
            get
            {
                return this.dateTime_0;
            }
            set
            {
                this.dateTime_0 = value;
            }
        }

        public int PostType
        {
            get
            {
                return this.int_2;
            }
            set
            {
                this.int_2 = value;
            }
        }

        public int Priority
        {
            get
            {
                return this.int_5;
            }
            set
            {
                this.int_5 = value;
            }
        }

        public string Subject
        {
            get
            {
                return this.string_0;
            }
            set
            {
                this.string_0 = value;
            }
        }

        public int Target
        {
            get
            {
                return this.int_1;
            }
            set
            {
                this.int_1 = value;
            }
        }

        public string Text
        {
            get
            {
                return this.YkSrgRvNixU;
            }
            set
            {
                this.YkSrgRvNixU = value;
            }
        }

        public int UserId
        {
            get
            {
                return this.int_4;
            }
            set
            {
                this.int_4 = value;
            }
        }
    }
}

