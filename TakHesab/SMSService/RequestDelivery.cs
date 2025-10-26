namespace TakHesab.SMSService
{
    using System;
    using System.CodeDom.Compiler;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Xml.Serialization;

    [Serializable, DesignerCategory("code"), DebuggerStepThrough, XmlType(Namespace="http://tempuri.org/"), GeneratedCode("System.Xml", "4.0.30319.34209")]
    public class RequestDelivery
    {
        private long kwDrgXkguxu;
        private long long_0;

        public RequestDelivery()
        {
            Class16.AhRyqQNzr6TmT();
        }

        public long statusCount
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

        public long statusId
        {
            get
            {
                return this.kwDrgXkguxu;
            }
            set
            {
                this.kwDrgXkguxu = value;
            }
        }
    }
}

