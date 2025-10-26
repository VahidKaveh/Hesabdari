namespace TakHesab.SMSService
{
    using System;
    using System.CodeDom.Compiler;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Threading;
    using System.Web.Services;
    using System.Web.Services.Description;
    using System.Web.Services.Protocols;

    [WebServiceBinding(Name="v2Soap", Namespace="http://tempuri.org/"), DesignerCategory("code"), DebuggerStepThrough, GeneratedCode("System.Web.Services", "4.0.30319.34209")]
    public class v2 : SoapHttpClientProtocol
    {
        private bool bool_0;
        private SendOrPostCallback sendOrPostCallback_0;
        private SendOrPostCallback sendOrPostCallback_1;
        private SendOrPostCallback sendOrPostCallback_2;
        private SendOrPostCallback sendOrPostCallback_3;
        private SendOrPostCallback sendOrPostCallback_4;
        private SendOrPostCallback sendOrPostCallback_5;
        private SendOrPostCallback sendOrPostCallback_6;
        private SendOrPostCallback sendOrPostCallback_7;
        private SendOrPostCallback sendOrPostCallback_8;

        public event CheckMessageIDsCompletedEventHandler CheckMessageIDsCompleted;

        public event GetBulkRequestInfoCompletedEventHandler GetBulkRequestInfoCompleted;

        public event GetCountForPostalCodeCompletedEventHandler GetCountForPostalCodeCompleted;

        public event GetCreditCompletedEventHandler GetCreditCompleted;

        public event GetMessageStatusCompletedEventHandler GetMessageStatusCompleted;

        public event GetNewsListCompletedEventHandler GetNewsListCompleted;

        public event GetReceiveMessagesCompletedEventHandler GetReceiveMessagesCompleted;

        public event SendBulkSmsToPostalCodeCompletedEventHandler SendBulkSmsToPostalCodeCompleted;

        public event SendSMSCompletedEventHandler SendSMSCompleted;

        public v2()
        {
            Class16.AhRyqQNzr6TmT();
            this.Url = Class3.string_2;
            if (this.method_9(this.Url))
            {
                this.UseDefaultCredentials = true;
                this.bool_0 = false;
            }
            else
            {
                this.bool_0 = true;
            }
        }

        public void CancelAsync(object userState)
        {
            base.CancelAsync(userState);
        }

        [SoapDocumentMethod("http://tempuri.org/CheckMessageIDs", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=SoapBindingUse.Literal, ParameterStyle=SoapParameterStyle.Wrapped)]
        public long[] CheckMessageIDs(string username, string password, long[] checkingids)
        {
            return (long[]) base.Invoke("CheckMessageIDs", new object[] { username, password, checkingids })[0];
        }

        public void CheckMessageIDsAsync(string username, string password, long[] checkingids)
        {
            this.CheckMessageIDsAsync(username, password, checkingids, null);
        }

        public void CheckMessageIDsAsync(string username, string password, long[] checkingids, object userState)
        {
            if (this.sendOrPostCallback_3 == null)
            {
                this.sendOrPostCallback_3 = new SendOrPostCallback(this.method_3);
            }
            base.InvokeAsync("CheckMessageIDs", new object[] { username, password, checkingids }, this.sendOrPostCallback_3, userState);
        }

        [SoapDocumentMethod("http://tempuri.org/GetBulkRequestInfo", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=SoapBindingUse.Literal, ParameterStyle=SoapParameterStyle.Wrapped)]
        public RequestInfo GetBulkRequestInfo(string username, string password, long requestId)
        {
            return (RequestInfo) base.Invoke("GetBulkRequestInfo", new object[] { username, password, requestId })[0];
        }

        public void GetBulkRequestInfoAsync(string username, string password, long requestId)
        {
            this.GetBulkRequestInfoAsync(username, password, requestId, null);
        }

        public void GetBulkRequestInfoAsync(string username, string password, long requestId, object userState)
        {
            if (this.sendOrPostCallback_7 == null)
            {
                this.sendOrPostCallback_7 = new SendOrPostCallback(this.method_7);
            }
            base.InvokeAsync("GetBulkRequestInfo", new object[] { username, password, requestId }, this.sendOrPostCallback_7, userState);
        }

        [SoapDocumentMethod("http://tempuri.org/GetCountForPostalCode", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=SoapBindingUse.Literal, ParameterStyle=SoapParameterStyle.Wrapped)]
        public int GetCountForPostalCode(string username, string password, string postalcode)
        {
            return (int) base.Invoke("GetCountForPostalCode", new object[] { username, password, postalcode })[0];
        }

        public void GetCountForPostalCodeAsync(string username, string password, string postalcode)
        {
            this.GetCountForPostalCodeAsync(username, password, postalcode, null);
        }

        public void GetCountForPostalCodeAsync(string username, string password, string postalcode, object userState)
        {
            if (this.sendOrPostCallback_5 == null)
            {
                this.sendOrPostCallback_5 = new SendOrPostCallback(this.method_5);
            }
            base.InvokeAsync("GetCountForPostalCode", new object[] { username, password, postalcode }, this.sendOrPostCallback_5, userState);
        }

        [SoapDocumentMethod("http://tempuri.org/GetCredit", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=SoapBindingUse.Literal, ParameterStyle=SoapParameterStyle.Wrapped)]
        public double GetCredit(string username, string password)
        {
            return (double) base.Invoke("GetCredit", new object[] { username, password })[0];
        }

        public void GetCreditAsync(string username, string password)
        {
            this.GetCreditAsync(username, password, null);
        }

        public void GetCreditAsync(string username, string password, object userState)
        {
            if (this.sendOrPostCallback_2 == null)
            {
                this.sendOrPostCallback_2 = new SendOrPostCallback(this.method_2);
            }
            base.InvokeAsync("GetCredit", new object[] { username, password }, this.sendOrPostCallback_2, userState);
        }

        [SoapDocumentMethod("http://tempuri.org/GetMessageStatus", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=SoapBindingUse.Literal, ParameterStyle=SoapParameterStyle.Wrapped)]
        public int[] GetMessageStatus(string username, string password, long[] long_0)
        {
            return (int[]) base.Invoke("GetMessageStatus", new object[] { username, password, long_0 })[0];
        }

        public void GetMessageStatusAsync(string username, string password, long[] long_0)
        {
            this.GetMessageStatusAsync(username, password, long_0, null);
        }

        public void GetMessageStatusAsync(string username, string password, long[] long_0, object userState)
        {
            if (this.sendOrPostCallback_1 == null)
            {
                this.sendOrPostCallback_1 = new SendOrPostCallback(this.method_1);
            }
            base.InvokeAsync("GetMessageStatus", new object[] { username, password, long_0 }, this.sendOrPostCallback_1, userState);
        }

        [SoapDocumentMethod("http://tempuri.org/GetNewsList", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=SoapBindingUse.Literal, ParameterStyle=SoapParameterStyle.Wrapped)]
        public News[] GetNewsList(string username, string password)
        {
            return (News[]) base.Invoke("GetNewsList", new object[] { username, password })[0];
        }

        public void GetNewsListAsync(string username, string password)
        {
            this.GetNewsListAsync(username, password, null);
        }

        public void GetNewsListAsync(string username, string password, object userState)
        {
            if (this.sendOrPostCallback_8 == null)
            {
                this.sendOrPostCallback_8 = new SendOrPostCallback(this.method_8);
            }
            base.InvokeAsync("GetNewsList", new object[] { username, password }, this.sendOrPostCallback_8, userState);
        }

        [SoapDocumentMethod("http://tempuri.org/GetReceiveMessages", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=SoapBindingUse.Literal, ParameterStyle=SoapParameterStyle.Wrapped)]
        public Messages[] GetReceiveMessages(string username, string password, string destNumber, int isRead)
        {
            return (Messages[]) base.Invoke("GetReceiveMessages", new object[] { username, password, destNumber, isRead })[0];
        }

        public void GetReceiveMessagesAsync(string username, string password, string destNumber, int isRead)
        {
            this.GetReceiveMessagesAsync(username, password, destNumber, isRead, null);
        }

        public void GetReceiveMessagesAsync(string username, string password, string destNumber, int isRead, object userState)
        {
            if (this.sendOrPostCallback_4 == null)
            {
                this.sendOrPostCallback_4 = new SendOrPostCallback(this.method_4);
            }
            base.InvokeAsync("GetReceiveMessages", new object[] { username, password, destNumber, isRead }, this.sendOrPostCallback_4, userState);
        }

        private void method_0(object object_0)
        {
            if (this.sendSMSCompletedEventHandler_0 != null)
            {
                InvokeCompletedEventArgs args = (InvokeCompletedEventArgs) object_0;
                this.sendSMSCompletedEventHandler_0(this, new SendSMSCompletedEventArgs(args.Results, args.Error, args.Cancelled, args.UserState));
            }
        }

        private void method_1(object object_0)
        {
            if (this.getMessageStatusCompletedEventHandler_0 != null)
            {
                InvokeCompletedEventArgs args = (InvokeCompletedEventArgs) object_0;
                this.getMessageStatusCompletedEventHandler_0(this, new GetMessageStatusCompletedEventArgs(args.Results, args.Error, args.Cancelled, args.UserState));
            }
        }

        private void method_2(object object_0)
        {
            if (this.getCreditCompletedEventHandler_0 != null)
            {
                InvokeCompletedEventArgs args = (InvokeCompletedEventArgs) object_0;
                this.getCreditCompletedEventHandler_0(this, new GetCreditCompletedEventArgs(args.Results, args.Error, args.Cancelled, args.UserState));
            }
        }

        private void method_3(object object_0)
        {
            if (this.HqTrgtsbLyx != null)
            {
                InvokeCompletedEventArgs args = (InvokeCompletedEventArgs) object_0;
                this.HqTrgtsbLyx(this, new CheckMessageIDsCompletedEventArgs(args.Results, args.Error, args.Cancelled, args.UserState));
            }
        }

        private void method_4(object object_0)
        {
            if (this.getReceiveMessagesCompletedEventHandler_0 != null)
            {
                InvokeCompletedEventArgs args = (InvokeCompletedEventArgs) object_0;
                this.getReceiveMessagesCompletedEventHandler_0(this, new GetReceiveMessagesCompletedEventArgs(args.Results, args.Error, args.Cancelled, args.UserState));
            }
        }

        private void method_5(object object_0)
        {
            if (this.getCountForPostalCodeCompletedEventHandler_0 != null)
            {
                InvokeCompletedEventArgs args = (InvokeCompletedEventArgs) object_0;
                this.getCountForPostalCodeCompletedEventHandler_0(this, new GetCountForPostalCodeCompletedEventArgs(args.Results, args.Error, args.Cancelled, args.UserState));
            }
        }

        private void method_6(object object_0)
        {
            if (this.sendBulkSmsToPostalCodeCompletedEventHandler_0 != null)
            {
                InvokeCompletedEventArgs args = (InvokeCompletedEventArgs) object_0;
                this.sendBulkSmsToPostalCodeCompletedEventHandler_0(this, new SendBulkSmsToPostalCodeCompletedEventArgs(args.Results, args.Error, args.Cancelled, args.UserState));
            }
        }

        private void method_7(object object_0)
        {
            if (this.getBulkRequestInfoCompletedEventHandler_0 != null)
            {
                InvokeCompletedEventArgs args = (InvokeCompletedEventArgs) object_0;
                this.getBulkRequestInfoCompletedEventHandler_0(this, new GetBulkRequestInfoCompletedEventArgs(args.Results, args.Error, args.Cancelled, args.UserState));
            }
        }

        private void method_8(object object_0)
        {
            if (this.getNewsListCompletedEventHandler_0 != null)
            {
                InvokeCompletedEventArgs args = (InvokeCompletedEventArgs) object_0;
                this.getNewsListCompletedEventHandler_0(this, new GetNewsListCompletedEventArgs(args.Results, args.Error, args.Cancelled, args.UserState));
            }
        }

        private bool method_9(string string_0)
        {
            if ((string_0 == null) || (string_0 == string.Empty))
            {
                return false;
            }
            Uri uri = new Uri(string_0);
            return ((uri.Port >= 0x400) && (string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0));
        }

        [SoapDocumentMethod("http://tempuri.org/SendBulkSmsToPostalCode", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=SoapBindingUse.Literal, ParameterStyle=SoapParameterStyle.Wrapped)]
        public long SendBulkSmsToPostalCode(string username, string password, string postalcode, string originator, string content, SendType sendType, DateTime sendDate, int startIndex, int count)
        {
            return (long) base.Invoke("SendBulkSmsToPostalCode", new object[] { username, password, postalcode, originator, content, sendType, sendDate, startIndex, count })[0];
        }

        public void SendBulkSmsToPostalCodeAsync(string username, string password, string postalcode, string originator, string content, SendType sendType, DateTime sendDate, int startIndex, int count)
        {
            this.SendBulkSmsToPostalCodeAsync(username, password, postalcode, originator, content, sendType, sendDate, startIndex, count, null);
        }

        public void SendBulkSmsToPostalCodeAsync(string username, string password, string postalcode, string originator, string content, SendType sendType, DateTime sendDate, int startIndex, int count, object userState)
        {
            if (this.sendOrPostCallback_6 == null)
            {
                this.sendOrPostCallback_6 = new SendOrPostCallback(this.method_6);
            }
            base.InvokeAsync("SendBulkSmsToPostalCode", new object[] { username, password, postalcode, originator, content, sendType, sendDate, startIndex, count }, this.sendOrPostCallback_6, userState);
        }

        [SoapDocumentMethod("http://tempuri.org/SendSMS", RequestNamespace="http://tempuri.org/", ResponseNamespace="http://tempuri.org/", Use=SoapBindingUse.Literal, ParameterStyle=SoapParameterStyle.Wrapped)]
        public long[] SendSMS(string username, string password, string[] senderNumbers, string[] recipientNumbers, string[] messageBodies, string[] sendDate, int[] messageClasses, long[] checkingMessageIds)
        {
            return (long[]) base.Invoke("SendSMS", new object[] { username, password, senderNumbers, recipientNumbers, messageBodies, sendDate, messageClasses, checkingMessageIds })[0];
        }

        public void SendSMSAsync(string username, string password, string[] senderNumbers, string[] recipientNumbers, string[] messageBodies, string[] sendDate, int[] messageClasses, long[] checkingMessageIds)
        {
            this.SendSMSAsync(username, password, senderNumbers, recipientNumbers, messageBodies, sendDate, messageClasses, checkingMessageIds, null);
        }

        public void SendSMSAsync(string username, string password, string[] senderNumbers, string[] recipientNumbers, string[] messageBodies, string[] sendDate, int[] messageClasses, long[] checkingMessageIds, object userState)
        {
            if (this.sendOrPostCallback_0 == null)
            {
                this.sendOrPostCallback_0 = new SendOrPostCallback(this.method_0);
            }
            base.InvokeAsync("SendSMS", new object[] { username, password, senderNumbers, recipientNumbers, messageBodies, sendDate, messageClasses, checkingMessageIds }, this.sendOrPostCallback_0, userState);
        }

        public string Url
        {
            get
            {
                return base.Url;
            }
            set
            {
                if ((this.method_9(base.Url) && !this.bool_0) && !this.method_9(value))
                {
                    base.UseDefaultCredentials = false;
                }
                base.Url = value;
            }
        }

        public bool UseDefaultCredentials
        {
            get
            {
                return base.UseDefaultCredentials;
            }
            set
            {
                base.UseDefaultCredentials = value;
                this.bool_0 = true;
            }
        }
    }
}

