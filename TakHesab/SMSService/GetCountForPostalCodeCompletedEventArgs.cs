namespace TakHesab.SMSService
{
    using System;
    using System.CodeDom.Compiler;
    using System.ComponentModel;
    using System.Diagnostics;

    [DebuggerStepThrough, GeneratedCode("System.Web.Services", "4.0.30319.34209"), DesignerCategory("code")]
    public class GetCountForPostalCodeCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] object_0;

        internal GetCountForPostalCodeCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
        {
            Class16.AhRyqQNzr6TmT();
            this.object_0 = results;
        }

        public int Result
        {
            get
            {
                base.RaiseExceptionIfNecessary();
                return (int) this.object_0[0];
            }
        }
    }
}

