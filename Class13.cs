using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using TakHesab;

internal static class Class13
{
    [STAThread]
    private static void Main()
    {
        Thread.CurrentThread.CurrentUICulture = new CultureInfo("fa-IR");
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Class16.AhRyqQNzr6TmT();
        try
        {
            Application.Run(new Splashscreen());
        }
        catch (Exception exception)
        {
            if (exception.Message.Contains("does not support style"))
            {
                MessageBox.Show("لطفا فونت های موردنیاز نرم افزار را به پوشه فونت ویندوز انتقال و رایانه خود را ری استارت نمایید");
            }
            if (exception.Message.Contains("80040154 Class not registered"))
            {
                if (Environment.Is64BitOperatingSystem)
                {
                    string contents = File.ReadAllText(Application.StartupPath + @"\...Hesab.exe.manifest").Replace("TinyX86(Ver5.1.4.1).ocx", "TinyX64(Ver5.1.4.1).ocx");
                    File.WriteAllText(Application.StartupPath + @"\...Hesab.exe.manifest", contents);
                }
                else
                {
                    string str2 = File.ReadAllText(Application.StartupPath + @"\...Hesab.exe.manifest").Replace("TinyX64(Ver5.1.4.1).ocx", "TinyX86(Ver5.1.4.1).ocx");
                    File.WriteAllText(Application.StartupPath + @"\...Hesab.exe.manifest", str2);
                }
                MessageBox.Show(exception.Message + "اکتیو ایکس ست شد.لطفا نرم افزار را مجددا اجرا نمایید");
                Application.Exit();
            }
            else
            {
                if (Environment.Is64BitOperatingSystem)
                {
                    string str3 = File.ReadAllText(Application.StartupPath + @"\...Hesab.exe.manifest").Replace("TinyX86(Ver5.1.4.1).ocx", "TinyX64(Ver5.1.4.1).ocx");
                    File.WriteAllText(Application.StartupPath + @"\...Hesab.exe.manifest", str3);
                }
                else
                {
                    string str4 = File.ReadAllText(Application.StartupPath + @"\...Hesab.exe.manifest").Replace("TinyX64(Ver5.1.4.1).ocx", "TinyX86(Ver5.1.4.1).ocx");
                    File.WriteAllText(Application.StartupPath + @"\...Hesab.exe.manifest", str4);
                }
                MessageBox.Show(exception.Message + "اکتیو ایکس ست شد.لطفا نرم افزار را مجددا اجرا نمایید");
                Application.Exit();
            }
        }
    }

    public class Class14
    {
        private DataTable dataTable_0;
        private SqlCommand sqlCommand_0;
        private SqlConnection sqlConnection_0;
        private SqlDataAdapter sqlDataAdapter_0;

        public Class14()
        {
            Class16.AhRyqQNzr6TmT();
        }

        public void method_0(string string_0)
        {
            try
            {
                this.sqlConnection_0.Close();
            }
            catch
            {
            }
            SqlTransaction transaction = null;
            this.sqlConnection_0 = new SqlConnection();
            this.sqlConnection_0.ConnectionString = @"Data Source =.\NHWMSI; Initial Catalog = n_hesabdata ; user id = sa;password = nhesabwmsco";
            this.sqlCommand_0 = new SqlCommand();
            this.sqlCommand_0.Connection = this.sqlConnection_0;
            this.sqlConnection_0.Open();
            this.sqlCommand_0.CommandText = string_0;
            transaction = this.sqlConnection_0.BeginTransaction(IsolationLevel.Serializable);
            this.sqlCommand_0.Transaction = transaction;
            this.sqlCommand_0.ExecuteNonQuery();
            transaction.Commit();
            this.sqlConnection_0.Close();
        }

        public DataTable method_1(string string_0)
        {
            try
            {
                this.sqlConnection_0.Close();
            }
            catch
            {
            }
            this.sqlConnection_0 = new SqlConnection();
            this.sqlConnection_0.ConnectionString = @"Data Source =.\NHWMSI; Initial Catalog = n_hesabdata ; user id = sa;password = nhesabwmsco";
            this.sqlCommand_0 = new SqlCommand();
            this.sqlCommand_0.Connection = this.sqlConnection_0;
            this.sqlDataAdapter_0 = new SqlDataAdapter(this.sqlCommand_0);
            this.dataTable_0 = new DataTable();
            this.sqlConnection_0.Open();
            this.sqlCommand_0.CommandText = string_0;
            this.sqlDataAdapter_0.Fill(this.dataTable_0);
            this.sqlConnection_0.Close();
            return this.dataTable_0;
        }
    }
}

