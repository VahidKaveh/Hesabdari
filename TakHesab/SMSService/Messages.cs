namespace TakHesab.SMSService
{
    using System;
    using System.CodeDom.Compiler;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Xml.Serialization;

    [Serializable, XmlType(Namespace="http://tempuri.org/"), GeneratedCode("System.Xml", "4.0.30319.34209"), DebuggerStepThrough, DesignerCategory("code")]
    public class Messages
    {
        private long long_0;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;

        public Messages()
        {
            Class16.AhRyqQNzr6TmT();
        }

        public string Body
        {
            get
            {
                return this.string_2;
            }
            set
            {
                this.string_2 = value;
            }
        }

        public long MessageID
        {
            get
            {
                return this.long_0;
            }
            set
            {
                this.long_0 = value;
            }
        }

        public string ReceiveDate
        {
            get
            {
                return this.string_3;
            }
            set
            {
                this.string_3 = value;
            }
        }

        public string RecipientNumber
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

        public string SenderNumber
        {
            get
            {
                return this.string_1;
            }
            set
            {
                this.string_1 = value;
            }
        }
    }
}

