using Npgsql;
using Models;

namespace DataAccessLayer;

public class UserRepository
{
    private readonly DbConnection _dbConnection;

    public UserRepository()
    {
        _dbConnection = new DbConnection();
    }

    // CREATE USER
    public User Create(User user)
    {   
        // We should not let our connections open. we should close it.There are two ways of doing it.
        // 1. we can manually close it by using try,catch and in finally block we wll write Conn.Close().
        // 2. other method we can do it by using.. it automatically closes for us.
        using var conn = _dbConnection.GetConnection();
        conn.Open();

        // with the help of @ symbol we can write multiple lines like as
        // shown below to improve the readablity of the code for sql query.
        
        string query = @"
            INSERT INTO users (name, email, phone)
            VALUES (@name, @email, @phone)
        ";

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@name", user.Name);
        cmd.Parameters.AddWithValue("@email", user.Email);
        cmd.Parameters.AddWithValue("@phone", user.Phone);
        cmd.ExecuteNonQuery();
        return user;
    }

    // GET USER BY ID
    public User? GetUser(int id)
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();

        string query = "SELECT * FROM users WHERE userid = @Id";

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
            return null;

        return new User
        {
            UserId = Convert.ToInt32(reader["userid"]),
            Name = reader["name"].ToString(),
            Email = reader["email"].ToString(),
            Phone = reader["phone"]?.ToString()
        };
    }

    // GET ALL USERS
    public List<User> GetUsers()
    {
        var users = new List<User>();

        using var conn = _dbConnection.GetConnection();
        conn.Open();

        string query = "SELECT * FROM users";

        using var cmd = new NpgsqlCommand(query, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            users.Add(new User
            {
                UserId = Convert.ToInt32(reader["userid"]),
                Name = reader["name"].ToString(),
                Email = reader["email"].ToString(),
                Phone = reader["phone"]?.ToString()
            });
        }

        return users;
    }

    // DELETE USER
    public User? Delete(int id)
    {
        var user = GetUser(id);
        if (user == null) return null;

        using var conn = _dbConnection.GetConnection();
        conn.Open();

        string query = "DELETE FROM users WHERE userid = @Id";

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Id", id);

        cmd.ExecuteNonQuery();

        return user;
    }

    // UPDATE USER
    public User? Update(int id, User user)
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();

        string query = @"
            UPDATE users
            SET name = @Name,
                email = @Email,
                phone = @Phone
            WHERE userid = @Id
        ";

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.Parameters.AddWithValue("@Name", user.Name);
        cmd.Parameters.AddWithValue("@Email", user.Email);
        cmd.Parameters.AddWithValue("@Phone", user.Phone );

        var rows = cmd.ExecuteNonQuery();

        return rows > 0 ? user : null;
    }

    // GET BY EMAIL
    public User? GetUserByEmail(string email)
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();

        string query = "SELECT * FROM users WHERE email = @Email";

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Email", email);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read()) return null;

        return new User
        {
            UserId = Convert.ToInt32(reader["userid"]),
            Name = reader["name"].ToString(),
            Email = reader["email"].ToString(),
            Phone = reader["phone"]?.ToString()
        };
    }

    // GET BY PHONE
    public User? GetUserByPhone(string phone)
    {
        using var conn = _dbConnection.GetConnection();
        conn.Open();

        string query = "SELECT * FROM users WHERE phone = @Phone";

        using var cmd = new NpgsqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Phone", phone);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read()) return null;

        return new User
        {
            UserId = Convert.ToInt32(reader["userid"]),
            Name = reader["name"].ToString(),
            Email = reader["email"].ToString(),
            Phone = reader["phone"]?.ToString()
        };
    }
}