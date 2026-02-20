using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using MESFrame.Models;

namespace MESFrame.DAL
{
    /// <summary>
    /// 用户数据访问层
    /// </summary>
    public class UserDAL
    {
        public static bool ValidateUser(string username, string password)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password AND IsActive = 1";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);
                    var count = Convert.ToInt32(command.ExecuteScalar());
                    if (count > 0)
                    {
                        UpdateLastLoginTime(username);
                        return true;
                    }
                }
            }
            return false;
        }

        public static string GetUserRole(string username)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "SELECT Role FROM Users WHERE Username = @Username";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    var result = command.ExecuteScalar();
                    return result != null ? result.ToString()! : string.Empty;
                }
            }
        }

        public static List<User> GetAllUsers()
        {
            var list = new List<User>();
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "SELECT Id, Username, Password, Role, CreateTime, LastLoginTime, IsActive FROM Users ORDER BY Id";
                using (var command = new SqliteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new User
                        {
                            Id = reader.GetInt32(0),
                            Username = reader.GetString(1),
                            Password = reader.GetString(2),
                            Role = reader.IsDBNull(3) ? "操作员" : reader.GetString(3),
                            CreateTime = DateTime.Parse(reader.GetString(4)),
                            LastLoginTime = reader.IsDBNull(5) ? null : DateTime.Parse(reader.GetString(5)),
                            IsActive = reader.GetInt32(6) != 0
                        });
                    }
                }
            }
            return list;
        }

        public static bool AddUser(string username, string password, string role)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "INSERT INTO Users (Username, Password, Role, CreateTime, IsActive) VALUES (@Username, @Password, @Role, datetime('now'), 1)";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);
                    command.Parameters.AddWithValue("@Role", role ?? "操作员");
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool DeleteUser(int id)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "DELETE FROM Users WHERE Id = @Id";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool UpdatePassword(int id, string newPassword)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "UPDATE Users SET Password = @Password WHERE Id = @Id";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Password", newPassword);
                    command.Parameters.AddWithValue("@Id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool UpdateRole(int id, string role)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "UPDATE Users SET Role = @Role WHERE Id = @Id";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Role", role ?? "操作员");
                    command.Parameters.AddWithValue("@Id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        private static void UpdateLastLoginTime(string username)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "UPDATE Users SET LastLoginTime = datetime('now') WHERE Username = @Username";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
