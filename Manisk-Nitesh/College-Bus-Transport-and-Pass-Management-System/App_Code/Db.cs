using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public static class Db
{
    public static SqlConnection Open()
    {
        var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["CampusDb"].ConnectionString);
        connection.Open();
        return connection;
    }

    public static SqlParameter P(string name, object value)
    {
        return new SqlParameter(name, value ?? DBNull.Value);
    }

    public static DataTable Table(string query, params SqlParameter[] parameters)
    {
        using (var connection = Open())
        using (var command = new SqlCommand(query, connection))
        using (var adapter = new SqlDataAdapter(command))
        {
            command.Parameters.AddRange(parameters);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }

    public static int Run(string query, params SqlParameter[] parameters)
    {
        using (var connection = Open())
        using (var command = new SqlCommand(query, connection))
        {
            command.Parameters.AddRange(parameters);
            return command.ExecuteNonQuery();
        }
    }

    public static object Scalar(string query, params SqlParameter[] parameters)
    {
        using (var connection = Open())
        using (var command = new SqlCommand(query, connection))
        {
            command.Parameters.AddRange(parameters);
            return command.ExecuteScalar();
        }
    }
}
