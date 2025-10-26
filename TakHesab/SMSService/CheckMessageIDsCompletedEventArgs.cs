namespace TakHesab.SMSService
{
    using System;
    using System.CodeDom.Compiler;
    using System.ComponentModel;
    using System.Diagnostics;

    [DesignerCategory("code"), GeneratedCode("System.Web.Services", "4.0.30319.34209"), DebuggerStepThrough]
    public class CheckMessageIDsCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] object_0;

        internal CheckMessageIDsCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
        {
            Class16.AhRyqQNzr6TmT();
            this.object_0 = results;
        }

        public long[] Result
        {
            get
            {
                base.RaiseExceptionIfNecessary();
                return (long[]) this.object_0[0];
            }
        }
    }
}

