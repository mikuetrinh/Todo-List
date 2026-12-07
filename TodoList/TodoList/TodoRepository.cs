using System.Globalization;
using Microsoft.Data.Sqlite;

namespace TodoList;

internal sealed class TodoItem
{
    public int STT { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public string Detail { get; set; } = string.Empty;
    public bool Done { get; set; }
}

internal sealed class TodoRepository
{
    private readonly string _connectionString;

    public string DatabasePath { get; }

    public TodoRepository()
    {
        var dataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TodoList");
        Directory.CreateDirectory(dataDirectory);
        DatabasePath = Path.Combine(dataDirectory, "todos.db");
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath
        }.ToString();

        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Todos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                StartDate TEXT NOT NULL,
                Detail TEXT NOT NULL DEFAULT '',
                Done INTEGER NOT NULL DEFAULT 0
            );
            """;
        command.ExecuteNonQuery();
    }

    public int GetNextId()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COALESCE((SELECT seq FROM sqlite_sequence WHERE name = 'Todos'), 0) + 1;";
        return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    public List<TodoItem> GetAll()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Title, StartDate, Detail, Done FROM Todos ORDER BY Id ASC;";

        using var reader = command.ExecuteReader();
        var items = new List<TodoItem>();
        while (reader.Read())
        {
            items.Add(new TodoItem
            {
                STT = reader.GetInt32(0),
                Title = reader.GetString(1),
                StartDate = DateTime.ParseExact(reader.GetString(2), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                Detail = reader.GetString(3),
                Done = reader.GetInt64(4) != 0
            });
        }

        return items;
    }

    public int Add(TodoItem item)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Todos (Title, StartDate, Detail, Done)
            VALUES ($title, $startDate, $detail, $done);
            SELECT last_insert_rowid();
            """;
        AddParameters(command, item);
        return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    public void Update(TodoItem item)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Todos
            SET Title = $title, StartDate = $startDate, Detail = $detail, Done = $done
            WHERE Id = $id;
            """;
        AddParameters(command, item);
        command.Parameters.AddWithValue("$id", item.STT);
        command.ExecuteNonQuery();
    }

    public void SetDone(int id, bool done)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Todos SET Done = $done WHERE Id = $id;";
        command.Parameters.AddWithValue("$done", done ? 1 : 0);
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Todos WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private static void AddParameters(SqliteCommand command, TodoItem item)
    {
        command.Parameters.AddWithValue("$title", item.Title);
        command.Parameters.AddWithValue("$startDate", item.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$detail", item.Detail);
        command.Parameters.AddWithValue("$done", item.Done ? 1 : 0);
    }
}
