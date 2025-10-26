namespace TakHesab.SMSService
{
    using System;
    using System.CodeDom.Compiler;
    using System.ComponentModel;
    using System.Diagnostics;

    [GeneratedCode("System.Web.Services", "4.0.30319.34209"), DesignerCategory("code"), DebuggerStepThrough]
    public class GetBulkRequestInfoCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] object_0;

        internal GetBulkRequestInfoCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
        {
            Class16.AhRyqQNzr6TmT();
            this.object_0 = results;
        }

        public RequestInfo Result
        {
            get
            {
                base.RaiseExceptionIfNecessary();
                return (RequestInfo) this.object_0[0];
            }
        }
    }
}

