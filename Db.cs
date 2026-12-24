using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHuyChuong;

static class Db
{
    // Sửa Server cho đúng máy của bạn
    const string Cs = @"Server=(localdb)\MSSQLLocalDB;Database=QL_HUYCHUONG;Integrated Security=True;TrustServerCertificate=True";

    static SqlCommand Cmd(SqlConnection c, string sql, (string, object?)[] ps)
    {
        var cmd = new SqlCommand(sql, c);
        foreach (var (name, value) in ps) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    public static DataTable Query(string sql, params (string, object?)[] ps)
    {
        using var c = new SqlConnection(Cs);
        using var da = new SqlDataAdapter(Cmd(c, sql, ps));
        var table = new DataTable();
        da.Fill(table);
        return table;
    }

    public static void Exec(string sql, params (string, object?)[] ps)
    {
        using var c = new SqlConnection(Cs);
        c.Open();
        using var cmd = Cmd(c, sql, ps);
        cmd.ExecuteNonQuery();
    }
}
