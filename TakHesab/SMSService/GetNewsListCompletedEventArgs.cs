namespace TakHesab.SMSService
{
    using System;
    using System.CodeDom.Compiler;
    using System.ComponentModel;
    using System.Diagnostics;

    [DebuggerStepThrough, DesignerCategory("code"), GeneratedCode("System.Web.Services", "4.0.30319.34209")]
    public class GetNewsListCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] object_0;

        internal GetNewsListCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
        {
            Class16.AhRyqQNzr6TmT();
            this.object_0 = results;
        }

        public News[] Result
        {
            get
            {
                base.RaiseExceptionIfNecessary();
                return (News[]) this.object_0[0];
            }
        }
    }
}

