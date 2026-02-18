using System;
using Microsoft.Data.SqlClient; 
internal class connectDB
{

    public static SqlConnection ConnectMinimart()
    {
        string serverName = "XD\\SQLEXPRESS";
        string databaseName = "Minimart";
        string connectionString = $"Data Source={serverName};Initial Catalog={databaseName};Integrated Security=True;Encrypt=False;";
        var conn = new SqlConnection(connectionString);
        conn.Open();
        return conn; // caller must Dispose/Close when done
    }
}