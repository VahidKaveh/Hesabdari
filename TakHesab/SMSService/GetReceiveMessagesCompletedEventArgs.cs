namespace TakHesab.SMSService
{
    using System;
    using System.CodeDom.Compiler;
    using System.ComponentModel;
    using System.Diagnostics;

    [DesignerCategory("code"), GeneratedCode("System.Web.Services", "4.0.30319.34209"), DebuggerStepThrough]
    public class GetReceiveMessagesCompletedEventArgs : AsyncCompletedEventArgs
    {
        private object[] object_0;

        internal GetReceiveMessagesCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState) : base(exception, cancelled, userState)
        {
            Class16.AhRyqQNzr6TmT();
            this.object_0 = results;
        }

        public Messages[] Result
        {
            get
            {
                base.RaiseExceptionIfNecessary();
                return (Messages[]) this.object_0[0];
            }
        }
    }
}

