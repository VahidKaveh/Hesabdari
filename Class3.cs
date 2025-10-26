using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

internal class Class3
{
    private static Class2 class2_0;
    private DataGridView dataGridView_0;
    private SqlCommand sqlCommand_0;
    private SqlConnection sqlConnection_0;
    public string string_0;
    public static string string_1;
    public static string string_2;

    static Class3()
    {
        Class16.AhRyqQNzr6TmT();
        class2_0 = new Class2();
        string_1 = @"Data Source =.\NHWMSI; Initial Catalog = n_hesabdata ; user id = sa;password = nhesabwmsco";
        string_2 = class2_0.method_5("SELECT Text10 FROM ZTabel1 where ID = 1");
    }

    public Class3()
    {
        Class16.AhRyqQNzr6TmT();
        this.string_0 = @"Data Source =.\NHWMSI; Initial Catalog = n_hesabdata ; user id = sa;password = nhesabwmsco";
        this.dataGridView_0 = new DataGridView();
        this.sqlCommand_0 = new SqlCommand();
        this.sqlConnection_0 = new SqlConnection();
    }

    public void method_0(string string_3)
    {
        try
        {
            this.sqlConnection_0.Close();
        }
        catch
        {
        }
        this.sqlConnection_0.ConnectionString = this.string_0;
        this.sqlConnection_0.Open();
        this.sqlCommand_0.CommandText = string_3;
        this.sqlCommand_0.Connection = this.sqlConnection_0;
        this.sqlCommand_0.ExecuteNonQuery();
        this.sqlCommand_0.Dispose();
        this.sqlConnection_0.Close();
    }

    public void method_1(string string_3, DataGridView dataGridView_1)
    {
        try
        {
            this.sqlConnection_0.Close();
        }
        catch
        {
        }
        this.sqlConnection_0.ConnectionString = this.string_0;
        this.sqlConnection_0.Open();
        SqlDataAdapter adapter = new SqlDataAdapter(string_3, this.sqlConnection_0);
        DataTable dataTable = new DataTable();
        adapter.Fill(dataTable);
        dataGridView_1.DataSource = dataTable;
        this.sqlConnection_0.Close();
    }

    public void method_2(string string_3, ComboBox comboBox_0)
    {
        try
        {
            this.sqlConnection_0.Close();
        }
        catch
        {
        }
        comboBox_0.Items.Clear();
        new DataGridView();
        this.sqlConnection_0.ConnectionString = this.string_0;
        this.sqlConnection_0.Open();
        SqlDataAdapter adapter = new SqlDataAdapter(string_3, this.sqlConnection_0);
        DataTable dataTable = new DataTable();
        adapter.Fill(dataTable);
        for (int i = 0; i < dataTable.Rows.Count; i++)
        {
            comboBox_0.Items.Add(dataTable.Rows[i][0].ToString());
        }
        this.sqlConnection_0.Close();
    }

    public string method_3(string string_3)
    {
        try
        {
            this.sqlConnection_0.Close();
        }
        catch
        {
        }
        new DataGridView();
        this.sqlConnection_0.ConnectionString = this.string_0;
        this.sqlConnection_0.Open();
        SqlDataAdapter adapter = new SqlDataAdapter(string_3, this.sqlConnection_0);
        DataTable dataTable = new DataTable();
        adapter.Fill(dataTable);
        string str = dataTable.Rows[0][0].ToString();
        this.sqlConnection_0.Close();
        this.sqlConnection_0.Close();
        return str;
    }
}

