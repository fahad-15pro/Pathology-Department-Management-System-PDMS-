using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace PDMS_GR1;

public partial class DataAccess
{
    private readonly string connectionString =
        "Server=(localdb)\\MSSQLLocalDB;Database=PDMS_DB;Trusted_Connection=True;TrustServerCertificate=True;";

    public void TestConnection()
    {
        using var connection = CreateConnection();
        connection.Open();
    }

    public DataTable Query(string sql, params SqlParameter[] parameters)
    {
        using var connection = CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);

        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public DataTable ExecuteQuery(string query)
    {
        return Query(query, Array.Empty<SqlParameter>());
    }

    public DataTable ExecuteQuery(string query, SqlParameter[] parameters)
    {
        return Query(query, parameters);
    }

    public int Execute(string sql, params SqlParameter[] parameters)
    {
        using var connection = CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        connection.Open();
        return command.ExecuteNonQuery();
    }

    public int ExecuteNonQuery(string query)
    {
        return Execute(query, Array.Empty<SqlParameter>());
    }

    public int ExecuteNonQuery(string query, SqlParameter[] parameters)
    {
        return Execute(query, parameters);
    }

    public object Scalar(string sql, params SqlParameter[] parameters)
    {
        using var connection = CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        connection.Open();

        var value = command.ExecuteScalar();
        if (value == null || value == DBNull.Value)
        {
            return DBNull.Value;
        }

        return value;
    }

    public object ExecuteScalar(string query)
    {
        return Scalar(query, Array.Empty<SqlParameter>());
    }

    public object ExecuteScalar(string query, SqlParameter[] parameters)
    {
        return Scalar(query, parameters);
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(connectionString);
    }

    private SqlParameter Param(string name, object value)
    {
        if (value == null || value == DBNull.Value)
        {
            return new SqlParameter(name, DBNull.Value);
        }

        return new SqlParameter(name, value);
    }

    private object EmptyToNull(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return DBNull.Value;
        }

        return value.Trim();
    }

    private int ScalarInt(string sql, params SqlParameter[] parameters)
    {
        object value = Scalar(sql, parameters);
        if (value == null || value == DBNull.Value)
        {
            return 0;
        }

        return Convert.ToInt32(value);
    }

    private decimal ScalarDecimal(string sql, params SqlParameter[] parameters)
    {
        object value = Scalar(sql, parameters);
        if (value == null || value == DBNull.Value)
        {
            return 0m;
        }

        return Convert.ToDecimal(value);
    }
}

