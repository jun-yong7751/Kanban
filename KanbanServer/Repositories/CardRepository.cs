using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using KanbanServer.Models;
using KanbanShared.Enums;

namespace KanbanServer.Repositories
{
    public class CardRepository
    {
        public List<CardModel> GetCards()
        {
            List<CardModel> cards = new List<CardModel>();

            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        SELECT
                            id,
                            title,
                            description,
                            assignee,
                            status,
                            start_date,
                            due_date,
                            tags_text,
                            AuthorUserId,
                            AuthorName,
                            AuthorRank,
                            IsDeleted,
                            DeletedAt,
                            CreatedAt,
                            UpdatedAt
                        FROM cards
                        WHERE IsDeleted = 0
                        ORDER BY Id ASC;
                    ";

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CardModel card = CreateCardModel(reader);
                            cards.Add(card);
                        }
                    }
                }
            }

            return cards;
        }

        public int Insert(CardModel card)
        {
            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        INSERT INTO cards
                        (
                            title,
                            description,
                            assignee,
                            status,
                            start_date,
                            due_date,
                            tags_text,
                            AuthorUserId,
                            AuthorName,
                            AuthorRank,
                            IsDeleted
                        )
                        VALUES
                        (
                            @title,
                            @description,
                            @assignee,
                            @status,
                            @startDate,
                            @dueDate,
                            @tagsText,
                            @authorUserId,
                            @authorName,
                            @authorRank,
                            0
                        );

                        SELECT LAST_INSERT_ID();
                    ";

                    command.Parameters.AddWithValue("@title", card.Title);

                    if (card.Description == null)
                        command.Parameters.AddWithValue("@description", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@description", card.Description);

                    if (card.Assignee == null)
                        command.Parameters.AddWithValue("@assignee", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@assignee", card.Assignee);

                    command.Parameters.AddWithValue("@status", (int)card.Status);

                    if (card.StartDate == null)
                        command.Parameters.AddWithValue("@startDate", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@startDate", card.StartDate);

                    if (card.DueDate == null)
                        command.Parameters.AddWithValue("@dueDate", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@dueDate", card.DueDate);

                    if (card.TagsText == null)
                        command.Parameters.AddWithValue("@tagsText", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@tagsText", card.TagsText);

                    if (card.AuthorUserId == null)
                        command.Parameters.AddWithValue("@authorUserId", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@authorUserId", card.AuthorUserId);

                    if (card.AuthorName == null)
                        command.Parameters.AddWithValue("@authorName", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@authorName", card.AuthorName);

                    command.Parameters.AddWithValue("@authorRank", (int)card.AuthorRank);

                    int createdCardId = Convert.ToInt32(command.ExecuteScalar());
                    return createdCardId;
                }
            }
        }

        public void Update(CardModel card)
        {
            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        UPDATE cards
                        SET
                            title = @title,
                            description = @description,
                            assignee = @assignee,
                            status = @status,
                            start_date = @startDate,
                            due_date = @dueDate,
                            tags_text = @tagsText
                        WHERE id = @id;
                    ";

                    command.Parameters.AddWithValue("@title", card.Title);

                    if (card.Description == null)
                        command.Parameters.AddWithValue("@description", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@description", card.Description);

                    if (card.Assignee == null)
                        command.Parameters.AddWithValue("@assignee", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@assignee", card.Assignee);

                    command.Parameters.AddWithValue("@status", (int)card.Status);

                    if (card.StartDate == null)
                        command.Parameters.AddWithValue("@startDate", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@startDate", card.StartDate);

                    if (card.DueDate == null)
                        command.Parameters.AddWithValue("@dueDate", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@dueDate", card.DueDate);

                    if (card.TagsText == null)
                        command.Parameters.AddWithValue("@tagsText", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@tagsText", card.TagsText);

                    command.Parameters.AddWithValue("@id", card.Id);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        UPDATE cards
                        SET
                            IsDeleted = 1,
                            DeletedAt = NOW()
                        WHERE id = @id;
                    ";

                    command.Parameters.AddWithValue("@id", id);

                    command.ExecuteNonQuery();
                }
            }
        }

        public List<CardModel> GetDeletedCards()
        {
            List<CardModel> cards = new List<CardModel>();

            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        SELECT
                            id,
                            title,
                            description,
                            assignee,
                            status,
                            start_date,
                            due_date,
                            tags_text,
                            AuthorUserId,
                            AuthorName,
                            AuthorRank,
                            IsDeleted,
                            DeletedAt,
                            CreatedAt,
                            UpdatedAt
                        FROM cards
                        WHERE IsDeleted = 1
                        ORDER BY DeletedAt DESC, id DESC;
                    ";

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CardModel card = CreateCardModel(reader);
                            cards.Add(card);
                        }
                    }
                }
            }

            return cards;
        }

        public int DeleteExpiredDeletedCards()
        {
            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        DELETE FROM cards
                        WHERE IsDeleted = 1
                          AND DeletedAt IS NOT NULL
                          AND DeletedAt <= DATE_SUB(NOW(), INTERVAL 3 MONTH);
                    ";

                    int deletedCount = command.ExecuteNonQuery();
                    return deletedCount;
                }
            }
        }

        public CardModel GetById(int id)
        {
            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        SELECT
                            id,
                            title,
                            description,
                            assignee,
                            status,
                            start_date,
                            due_date,
                            tags_text,
                            AuthorUserId,
                            AuthorName,
                            AuthorRank,
                            IsDeleted,
                            DeletedAt,
                            CreatedAt,
                            UpdatedAt
                        FROM cards
                        WHERE id = @id;
                    ";

                    command.Parameters.AddWithValue("@id", id);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read() == false)
                            return null;

                        CardModel card = CreateCardModel(reader);
                        return card;
                    }
                }
            }
        }

        private CardModel CreateCardModel(MySqlDataReader reader)
        {
            CardModel card = new CardModel();

            card.Id = Convert.ToInt32(reader["id"]);
            card.Title = reader["title"].ToString();
            card.Description = reader["description"].ToString();
            card.Assignee = reader["assignee"].ToString();
            card.Status = (CardStatus)Convert.ToInt32(reader["status"]);

            if (reader["start_date"] == DBNull.Value)
                card.StartDate = null;
            else
                card.StartDate = Convert.ToDateTime(reader["start_date"]);

            if (reader["due_date"] == DBNull.Value)
                card.DueDate = null;
            else
                card.DueDate = Convert.ToDateTime(reader["due_date"]);

            card.TagsText = reader["tags_text"].ToString();
            card.AuthorUserId = reader["AuthorUserId"].ToString();
            card.AuthorName = reader["AuthorName"].ToString();
            card.AuthorRank = (UserRank)Convert.ToInt32(reader["AuthorRank"]);
            card.IsDeleted = Convert.ToBoolean(reader["IsDeleted"]);

            if (reader["DeletedAt"] == DBNull.Value)
                card.DeletedAt = null;
            else
                card.DeletedAt = Convert.ToDateTime(reader["DeletedAt"]);

            card.CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);
            card.UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"]);

            return card;
        }
    }
}