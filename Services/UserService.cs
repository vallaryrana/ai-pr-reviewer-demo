using System.Data.SqlClient;

namespace Demo.Services;

public class UserService
{
    private string _connString = "Server=myserver;Database=mydb;User=sa;Password=MyPass123!";

    public List<string> SearchUsers(string name)
    {
        // SQL injection vulnerability
        var sql = $"SELECT * FROM Users WHERE Name = '{name}'";
        var results = new List<string>();

        using var conn = new SqlConnection(_connString);
        conn.Open();
        // execute sql...
        return results;
    }

    public string GetUser(int id)
    {
        // .Result deadlock risk
        return GetUserAsync(id).Result;
    }

    private async Task<string> GetUserAsync(int id)
    {
        await Task.Delay(100);
        return $"User {id}";
    }

    // Magic number
    public bool IsSessionValid(DateTime loginTime)
        => (DateTime.UtcNow - loginTime).TotalMinutes < 30;
}
