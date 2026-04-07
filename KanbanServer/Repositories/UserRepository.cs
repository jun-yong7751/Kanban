using KanbanServer.Models;
using KanbanShared.Enums;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace KanbanServer.Repositories
{
    public class UserRepository
    {
        public bool ExistsByUserId(string userId)
        {
            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        SELECT COUNT(*)
                        FROM users
                        WHERE UserId = @userId;
                    ";

                    command.Parameters.AddWithValue("@userId", userId);

                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public void Insert(UserModel user)
        {
            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        INSERT INTO users
                        (
                            UserId,
                            Password,
                            Name,
                            UserRank,
                            IsApproved,
                            IsAdmin
                        )
                        VALUES
                        (
                            @userId,
                            @password,
                            @name,
                            @userRank,
                            @isApproved,
                            @isAdmin
                        );
                    ";

                    command.Parameters.AddWithValue("@userId", user.UserId);
                    command.Parameters.AddWithValue("@password", user.Password);
                    command.Parameters.AddWithValue("@name", user.Name);
                    command.Parameters.AddWithValue("@userRank", (int)user.Rank);
                    command.Parameters.AddWithValue("@isApproved", user.IsApproved);
                    command.Parameters.AddWithValue("@isAdmin", user.IsAdmin);

                    command.ExecuteNonQuery();
                }
            }
        }

        public UserModel GetByUserId(string userId)
        {
            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        SELECT
                            Id,
                            UserId,
                            Password,
                            Name,
                            UserRank,
                            IsApproved,
                            IsAdmin,
                            CreatedAt,
                            UpdatedAt
                        FROM users
                        WHERE UserId = @userId;
                    ";

                    command.Parameters.AddWithValue("@userId", userId);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read() == false)
                            return null;

                        UserModel user = CreateUserModel(reader);
                        return user;
                    }
                }
            }
        }

        public List<UserModel> GetPendingUsers()
        {
            List<UserModel> users = new List<UserModel>();

            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        SELECT
                            Id,
                            UserId,
                            Password,
                            Name,
                            UserRank,
                            IsApproved,
                            IsAdmin,
                            CreatedAt,
                            UpdatedAt
                        FROM users
                        WHERE IsApproved = 0
                        ORDER BY Id ASC;
                    ";

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            UserModel user = CreateUserModel(reader);
                            users.Add(user);
                        }
                    }
                }
            }

            return users;
        }

        public UserModel GetById(int id)
        {
            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        SELECT
                            Id,
                            UserId,
                            Password,
                            Name,
                            UserRank,
                            IsApproved,
                            IsAdmin,
                            CreatedAt,
                            UpdatedAt
                        FROM users
                        WHERE Id = @id;
                    ";

                    command.Parameters.AddWithValue("@id", id);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read() == false)
                            return null;

                        UserModel user = CreateUserModel(reader);
                        return user;
                    }
                }
            }
        }

        public void ApproveUser(int id, UserRank rank, bool isAdmin)
        {
            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        UPDATE users
                        SET
                            UserRank = @userRank,
                            IsApproved = 1,
                            IsAdmin = @isAdmin
                        WHERE Id = @id;
                    ";

                    command.Parameters.AddWithValue("@userRank", (int)rank);
                    command.Parameters.AddWithValue("@isAdmin", isAdmin);
                    command.Parameters.AddWithValue("@id", id);

                    command.ExecuteNonQuery();
                }
            }
        }

        private UserModel CreateUserModel(MySqlDataReader reader)
        {
            UserModel user = new UserModel();
            user.Id = Convert.ToInt32(reader["Id"]);
            user.UserId = reader["UserId"].ToString();
            user.Password = reader["Password"].ToString();
            user.Name = reader["Name"].ToString();
            user.Rank = (UserRank)Convert.ToInt32(reader["UserRank"]);
            user.IsApproved = Convert.ToBoolean(reader["IsApproved"]);
            user.IsAdmin = Convert.ToBoolean(reader["IsAdmin"]);
            user.CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);
            user.UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"]);

            return user;
        }
    }
}