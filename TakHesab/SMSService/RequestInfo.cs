namespace TakHesab.SMSService
{
    using System;
    using System.CodeDom.Compiler;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Xml.Serialization;

    [Serializable, DesignerCategory("code"), GeneratedCode("System.Xml", "4.0.30319.34209"), XmlType(Namespace="http://tempuri.org/"), DebuggerStepThrough]
    public class RequestInfo
    {
        private DateTime dateTime_0;
        private int int_0;
        private int int_1;
        private int int_2;
        private long long_0;
        private string string_0;
        private string string_1;
        private string string_2;
        private RequestDelivery[] vnnrgKhuxua;

        public RequestInfo()
        {
            Class16.AhRyqQNzr6TmT();
        }

        public RequestDelivery[] deliveryReport
        {
            get
            {
                return this.vnnrgKhuxua;
            }
            set
            {
                this.vnnrgKhuxua = value;
            }
        }

        public long id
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

        public string message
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

        public int price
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

        public DateTime sendDate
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

        public string senderNumber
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

        public int status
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

        public string statusDescription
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

        public int totalSms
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
    }
}

