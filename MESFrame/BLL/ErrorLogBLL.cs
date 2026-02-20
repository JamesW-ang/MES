using System;
using System.Collections.Generic;
using MESFrame.DAL;
using MESFrame.Models;

namespace MESFrame.BLL
{
    /// <summary>
    /// 错误日志业务逻辑层
    /// </summary>
    public static class ErrorLogBLL
    {
        public static List<ErrorLog> GetErrorLogs(DateTime? from, DateTime? to, string? level = null, string? module = null, bool unresolvedOnly = false, int limit = 500)
            => ErrorLogDAL.GetErrorLogs(from, to, level, module, unresolvedOnly, limit);

        public static ErrorLog? GetErrorLogById(int id) => ErrorLogDAL.GetErrorLogById(id);

        public static void MarkResolved(int id, string? note = null) => ErrorLogDAL.MarkResolved(id, note);

        public static Dictionary<string, int> GetErrorStatistics(DateTime? from, DateTime? to)
            => ErrorLogDAL.GetErrorStatistics(from, to);

        public static int GetUnresolvedCount() => GetErrorLogs(null, null, null, null, true, 1000).Count;
    }
}
