using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public static class Db
{
    private static string ConnectionString
    {
        get { return ConfigurationManager.ConnectionStrings["AppointmentDB"].ConnectionString; }
    }

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }

    public static DataTable GetTable(string sql, params SqlParameter[] parameters)
    {
        using (SqlConnection con = GetConnection())
        using (SqlCommand cmd = new SqlCommand(sql, con))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using (SqlConnection con = GetConnection())
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            con.Open();
            return cmd.ExecuteNonQuery();
        }
    }

    public static object Scalar(string sql, params SqlParameter[] parameters)
    {
        using (SqlConnection con = GetConnection())
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            con.Open();
            return cmd.ExecuteScalar();
        }
    }
}
