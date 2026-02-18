using System;
using System.Data.SqlClient;

class Program
{
    static string connectionString =
        "Server=localhost;Database=Movies;Trusted_Connection=True;";

    static void Main()
    {
        EnsureTables();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ГОЛОВНЕ МЕНЮ ===");
            Console.WriteLine("1. Реєстрація користувача");
            Console.WriteLine("2. Перегляд користувачів");
            Console.WriteLine("0. Вихід");
            Console.Write("Оберіть пункт: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RegisterUser();
                    break;
                case "2":
                    ShowUsers();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Невірний вибір");
                    Pause();
                    break;
            }
        }
    }

    static void EnsureTables()
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string query = @"
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
            CREATE TABLE Users (
                Id INT PRIMARY KEY IDENTITY(1,1),
                Name NVARCHAR(100) NOT NULL,
                Login NVARCHAR(50) NOT NULL UNIQUE,
                Password NVARCHAR(100) NOT NULL
            );

            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Titles' AND xtype='U')
            CREATE TABLE Titles (
                Id INT PRIMARY KEY IDENTITY(1,1),
                Name NVARCHAR(100) NOT NULL,
                Duration INT NOT NULL
            );";

            SqlCommand command = new SqlCommand(query, connection);
            command.ExecuteNonQuery();
        }
    }

    static void RegisterUser()
    {
        Console.Clear();
        Console.WriteLine("=== РЕЄСТРАЦІЯ ===");

        Console.Write("Ім’я: ");
        string name = Console.ReadLine();

        Console.Write("Логін: ");
        string login = Console.ReadLine();

        Console.Write("Пароль: ");
        string password = Console.ReadLine();

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string query = "INSERT INTO Users (Name, Login, Password) VALUES (@Name, @Login, @Password)";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@Login", login);
            command.Parameters.AddWithValue("@Password", password);

            try
            {
                command.ExecuteNonQuery();
                Console.WriteLine("Користувача зареєстровано!");
            }
            catch
            {
                Console.WriteLine("Помилка. Можливо, такий логін уже існує.");
            }
        }

        Pause();
    }

    static void ShowUsers()
    {
        Console.Clear();
        Console.WriteLine("=== СПИСОК КОРИСТУВАЧІВ ===");

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();

            string query = "SELECT Id, Name, Login FROM Users";

            SqlCommand command = new SqlCommand(query, connection);
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine($"ID: {reader["Id"]}");
                Console.WriteLine($"Ім’я: {reader["Name"]}");
                Console.WriteLine($"Логін: {reader["Login"]}");
                Console.WriteLine("-----------------------");
            }

            reader.Close();
        }

        Pause();
    }

    static void Pause()
    {
        Console.WriteLine("Натисніть будь-яку клавішу для повернення...");
        Console.ReadKey();
    }
}
