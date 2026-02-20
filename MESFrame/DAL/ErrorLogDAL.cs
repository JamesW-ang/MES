using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using MESFrame.Models;

namespace MESFrame.DAL
{
    /// <summary>
    /// 错误日志数据访问层
    /// </summary>
    public static class ErrorLogDAL
    {
        public static int InsertErrorLog(ErrorLog log)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = @"INSERT INTO ErrorLogs 
                    (Level, Module, Message, ExceptionType, ExceptionMessage, StackTrace, UserName, EquipmentCode, OrderNo, CreateTime, IsResolved)
                    VALUES (@Level, @Module, @Message, @ExceptionType, @ExceptionMessage, @StackTrace, @UserName, @EquipmentCode, @OrderNo, @CreateTime, 0);
                    SELECT last_insert_rowid();";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Level", log.Level);
                    cmd.Parameters.AddWithValue("@Module", log.Module);
                    cmd.Parameters.AddWithValue("@Message", log.Message);
                    cmd.Parameters.AddWithValue("@ExceptionType", log.ExceptionType ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ExceptionMessage", log.ExceptionMessage ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@StackTrace", log.StackTrace ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserName", log.UserName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@EquipmentCode", log.EquipmentCode ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@OrderNo", log.OrderNo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreateTime", log.CreateTime);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static List<ErrorLog> GetErrorLogs(DateTime? from, DateTime? to, string? level = null, string? module = null, bool unresolvedOnly = false, int limit = 500)
        {
            var list = new List<ErrorLog>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = "SELECT * FROM ErrorLogs WHERE 1=1 ";
                if (from.HasValue) sql += " AND CreateTime >= @From ";
                if (to.HasValue) sql += " AND CreateTime <= @To ";
                if (!string.IsNullOrEmpty(level)) sql += " AND Level = @Level ";
                if (!string.IsNullOrEmpty(module)) sql += " AND Module = @Module ";
                if (unresolvedOnly) sql += " AND IsResolved = 0 ";
                sql += " ORDER BY CreateTime DESC LIMIT @Limit ";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    if (from.HasValue) cmd.Parameters.AddWithValue("@From", from.Value);
                    if (to.HasValue) cmd.Parameters.AddWithValue("@To", to.Value);
                    if (!string.IsNullOrEmpty(level)) cmd.Parameters.AddWithValue("@Level", level);
                    if (!string.IsNullOrEmpty(module)) cmd.Parameters.AddWithValue("@Module", module);
                    cmd.Parameters.AddWithValue("@Limit", limit);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(MapErrorLog(r));
                }
            }
            return list;
        }

        public static ErrorLog? GetErrorLogById(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqliteCommand("SELECT * FROM ErrorLogs WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    using (var r = cmd.ExecuteReader())
                        if (r.Read())
                            return MapErrorLog(r);
                }
            }
            return null;
        }

        public static void MarkResolved(int id, string? note = null)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = "UPDATE ErrorLogs SET IsResolved=1, ResolveNote=@Note, ResolveTime=datetime('now') WHERE Id=@Id";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Note", note ?? (object)DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static Dictionary<string, int> GetErrorStatistics(DateTime? from, DateTime? to)
        {
            var stats = new Dictionary<string, int>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = "SELECT Level, COUNT(*) as C FROM ErrorLogs WHERE 1=1 ";
                if (from.HasValue) sql += " AND CreateTime >= @From ";
                if (to.HasValue) sql += " AND CreateTime <= @To ";
                sql += " GROUP BY Level";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    if (from.HasValue) cmd.Parameters.AddWithValue("@From", from.Value);
                    if (to.HasValue) cmd.Parameters.AddWithValue("@To", to.Value);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            stats[r["Level"].ToString() ?? ""] = Convert.ToInt32(r["C"]);
                }
            }
            return stats;
        }

        private static ErrorLog MapErrorLog(SqliteDataReader r)
        {
            return new ErrorLog
            {
                Id = Convert.ToInt32(r["Id"]),
                Level = r["Level"].ToString() ?? "",
                Module = r["Module"].ToString() ?? "",
                Message = r["Message"].ToString() ?? "",
                ExceptionType = r["ExceptionType"] == DBNull.Value ? null : r["ExceptionType"].ToString(),
                ExceptionMessage = r["ExceptionMessage"] == DBNull.Value ? null : r["ExceptionMessage"].ToString(),
                StackTrace = r["StackTrace"] == DBNull.Value ? null : r["StackTrace"].ToString(),
                UserName = r["UserName"] == DBNull.Value ? null : r["UserName"].ToString(),
                EquipmentCode = r["EquipmentCode"] == DBNull.Value ? null : r["EquipmentCode"].ToString(),
                OrderNo = r["OrderNo"] == DBNull.Value ? null : r["OrderNo"].ToString(),
                CreateTime = Convert.ToDateTime(r["CreateTime"]),
                IsResolved = Convert.ToInt32(r["IsResolved"]) == 1,
                ResolveNote = r["ResolveNote"] == DBNull.Value ? null : r["ResolveNote"].ToString(),
                ResolveTime = r["ResolveTime"] == DBNull.Value ? null : Convert.ToDateTime(r["ResolveTime"])
            };
        }
    }
}
