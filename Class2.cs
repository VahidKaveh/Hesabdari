using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

internal class Class2
{
    private DataGridView dataGridView_0;
    private SqlCommand sqlCommand_0;
    private SqlConnection sqlConnection_0;
    public string string_0;
    public static string string_1;

    static Class2()
    {
        Class16.AhRyqQNzr6TmT();
        string_1 = @"Data Source =.\NHWMSI; Initial Catalog = n_hesabdata ; user id = sa;password = nhesabwmsco";
    }

    public Class2()
    {
        Class16.AhRyqQNzr6TmT();
        this.string_0 = @"Data Source =.\NHWMSI; Initial Catalog = n_hesabdata ; user id = sa;password = nhesabwmsco";
        this.dataGridView_0 = new DataGridView();
        this.sqlCommand_0 = new SqlCommand();
        this.sqlConnection_0 = new SqlConnection();
    }

    public int method_0(string string_2, List<SqlParameter> list_0)
    {
        int num2;
        using (SqlConnection connection = new SqlConnection(@"Data Source =.\NHWMSI; Initial Catalog = n_hesabdata ; user id = sa;password = nhesabwmsco"))
        {
            using (SqlCommand command = new SqlCommand(string_2 + ";SELECT SCOPE_IDENTITY();", connection))
            {
                try
                {
                    connection.Close();
                }
                catch
                {
                }
                connection.Open();
                if ((list_0 != null) && (list_0.Count > 0))
                {
                    command.Parameters.AddRange(list_0.ToArray());
                }
                int num = Convert.ToInt32(command.ExecuteScalar());
                connection.Close();
                num2 = num;
            }
        }
        return num2;
    }

    public void method_1(string string_2)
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
        this.sqlCommand_0.CommandText = string_2;
        this.sqlCommand_0.Connection = this.sqlConnection_0;
        this.sqlCommand_0.ExecuteNonQuery();
        this.sqlCommand_0.Dispose();
        this.sqlConnection_0.Close();
    }

    public void method_2(string string_2, DataGridView dataGridView_1)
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
        SqlDataAdapter adapter = new SqlDataAdapter(string_2, this.sqlConnection_0);
        DataTable dataTable = new DataTable();
        adapter.Fill(dataTable);
        dataGridView_1.DataSource = dataTable;
        this.sqlConnection_0.Close();
    }

    public void method_3(string string_2, ComboBox comboBox_0)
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
        SqlDataAdapter adapter = new SqlDataAdapter(string_2, this.sqlConnection_0);
        DataTable dataTable = new DataTable();
        adapter.Fill(dataTable);
        for (int i = 0; i < dataTable.Rows.Count; i++)
        {
            comboBox_0.Items.Add(dataTable.Rows[i][0].ToString());
        }
        this.sqlConnection_0.Close();
    }

    public void method_4(string string_2, ComboBox comboBox_0)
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
        SqlDataAdapter adapter = new SqlDataAdapter(string_2, this.sqlConnection_0);
        DataTable dataTable = new DataTable();
        adapter.Fill(dataTable);
        for (int i = 0; i < dataTable.Rows.Count; i++)
        {
            comboBox_0.Items.Add(string.Format("{0}-{1}", dataTable.Rows[i][0], dataTable.Rows[i][1]));
        }
        this.sqlConnection_0.Close();
    }

    public string method_5(string string_2)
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
        SqlDataAdapter adapter = new SqlDataAdapter(string_2, this.sqlConnection_0);
        DataTable dataTable = new DataTable();
        adapter.Fill(dataTable);
        string str = dataTable.Rows[0][0].ToString();
        this.sqlConnection_0.Close();
        this.sqlConnection_0.Close();
        return str;
    }
}

