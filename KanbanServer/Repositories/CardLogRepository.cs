using KanbanServer.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace KanbanServer.Repositories
{
    public class CardLogRepository
    {
        public List<CardLogModel> GetLogs(int limit)
        {
            List<CardLogModel> logs = new List<CardLogModel>();

            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        SELECT
                            id,
                            card_id,
                            title,
                            action,
                            from_status,
                            to_status,
                            message,
                            created_at
                        FROM card_logs
                        ORDER BY id DESC
                        LIMIT @limit;
                    ";

                    command.Parameters.AddWithValue("@limit", limit);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CardLogModel log = new CardLogModel();
                            log.Id = Convert.ToInt32(reader["id"]);

                            if (reader["card_id"] == DBNull.Value)
                                log.CardId = null;
                            else
                                log.CardId = Convert.ToInt32(reader["card_id"]);

                            log.Title = reader["title"].ToString();
                            log.Action = reader["action"].ToString();

                            if (reader["from_status"] == DBNull.Value)
                                log.FromStatus = null;
                            else
                                log.FromStatus = Convert.ToInt32(reader["from_status"]);

                            if (reader["to_status"] == DBNull.Value)
                                log.ToStatus = null;
                            else
                                log.ToStatus = Convert.ToInt32(reader["to_status"]);

                            log.Message = reader["message"].ToString();
                            log.CreatedAt = Convert.ToDateTime(reader["created_at"]);

                            logs.Add(log);
                        }
                    }
                }
            }

            return logs;
        }

        public void Insert(int cardId, string title, string action, int? fromStatus, int? toStatus, string message)
        {
            using (MySqlConnection connection = Db.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        INSERT INTO card_logs
                        (
                            card_id,
                            title,
                            action,
                            from_status,
                            to_status,
                            message,
                            created_at
                        )
                        VALUES
                        (
                            @cardId,
                            @title,
                            @action,
                            @fromStatus,
                            @toStatus,
                            @message,
                            NOW()
                        );
                    ";

                    command.Parameters.AddWithValue("@cardId", cardId);

                    if (string.IsNullOrWhiteSpace(title))
                        command.Parameters.AddWithValue("@title", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@title", title);

                    if (string.IsNullOrWhiteSpace(action))
                        command.Parameters.AddWithValue("@action", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@action", action);

                    if (fromStatus == null)
                        command.Parameters.AddWithValue("@fromStatus", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@fromStatus", fromStatus.Value);

                    if (toStatus == null)
                        command.Parameters.AddWithValue("@toStatus", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@toStatus", toStatus.Value);

                    if (string.IsNullOrWhiteSpace(message))
                        command.Parameters.AddWithValue("@message", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@message", message);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}