using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using MESFrame.Models;

namespace MESFrame.DAL
{
    public static class AlertDAL
    {
        public static List<Alert> GetUnreadAlerts(int top = 50)
        {
            var list = new List<Alert>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = "SELECT * FROM Alerts WHERE IsRead = 0 ORDER BY CreateTime DESC LIMIT @Top";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Top", top);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(MapAlert(r));
                }
            }
            return list;
        }

        public static List<Alert> GetAllAlerts(DateTime? from, DateTime? to, int limit = 200)
        {
            var list = new List<Alert>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Alerts WHERE 1=1 ";
                if (from.HasValue) sql += " AND CreateTime >= @From ";
                if (to.HasValue) sql += " AND CreateTime <= @To ";
                sql += " ORDER BY CreateTime DESC LIMIT @Limit ";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    if (from.HasValue) cmd.Parameters.AddWithValue("@From", from.Value);
                    if (to.HasValue) cmd.Parameters.AddWithValue("@To", to.Value);
                    cmd.Parameters.AddWithValue("@Limit", limit);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(MapAlert(r));
                }
            }
            return list;
        }

        public static int InsertAlert(Alert a)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = @"INSERT INTO Alerts (RuleCode, AlertLevel, Title, Content, SourceId, IsRead, CreateTime)
                    VALUES (@RuleCode, @AlertLevel, @Title, @Content, @SourceId, 0, @CreateTime);
                    SELECT last_insert_rowid();";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@RuleCode", a.RuleCode);
                    cmd.Parameters.AddWithValue("@AlertLevel", a.AlertLevel);
                    cmd.Parameters.AddWithValue("@Title", a.Title);
                    cmd.Parameters.AddWithValue("@Content", a.Content ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@SourceId", a.SourceId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreateTime", a.CreateTime);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void MarkRead(int alertId)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqliteCommand("UPDATE Alerts SET IsRead=1, ReadTime=datetime('now') WHERE Id=@Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", alertId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<AlertRule> GetAlertRules()
        {
            var list = new List<AlertRule>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqliteCommand("SELECT * FROM AlertRules ORDER BY RuleCode", conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(MapRule(r));
            }
            return list;
        }

        private static Alert MapAlert(SqliteDataReader r)
        {
            return new Alert
            {
                Id = Convert.ToInt32(r["Id"]),
                RuleCode = r["RuleCode"].ToString() ?? "",
                AlertLevel = r["AlertLevel"].ToString() ?? "",
                Title = r["Title"].ToString() ?? "",
                Content = r["Content"] == DBNull.Value ? null : r["Content"].ToString(),
                SourceId = r["SourceId"] == DBNull.Value ? null : r["SourceId"].ToString(),
                IsRead = Convert.ToInt32(r["IsRead"]) == 1,
                CreateTime = Convert.ToDateTime(r["CreateTime"]),
                ReadTime = r["ReadTime"] == DBNull.Value ? null : Convert.ToDateTime(r["ReadTime"])
            };
        }

        private static AlertRule MapRule(SqliteDataReader r)
        {
            return new AlertRule
            {
                Id = Convert.ToInt32(r["Id"]),
                RuleCode = r["RuleCode"].ToString() ?? "",
                RuleName = r["RuleName"].ToString() ?? "",
                RuleType = r["RuleType"].ToString() ?? "",
                ThresholdValue = r["ThresholdValue"] == DBNull.Value ? null : Convert.ToDouble(r["ThresholdValue"]),
                ThresholdPercent = r["ThresholdPercent"] == DBNull.Value ? null : Convert.ToDouble(r["ThresholdPercent"]),
                CompareType = r["CompareType"] == DBNull.Value ? null : r["CompareType"].ToString(),
                IsEnabled = Convert.ToInt32(r["IsEnabled"]) == 1,
                CreateTime = Convert.ToDateTime(r["CreateTime"]),
                Remarks = r["Remarks"] == DBNull.Value ? null : r["Remarks"].ToString()
            };
        }
    }
}
