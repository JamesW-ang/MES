using System;

namespace MESFrame.Models
{
    /// <summary>
    /// 错误日志模型（用于数据库存储）
    /// </summary>
    public class ErrorLog
    {
        public int Id { get; set; }
        public string Level { get; set; } = string.Empty;
        public string Module { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? ExceptionType { get; set; }
        public string? ExceptionMessage { get; set; }
        public string? StackTrace { get; set; }
        public string? UserName { get; set; }
        public string? EquipmentCode { get; set; }
        public string? OrderNo { get; set; }
        public DateTime CreateTime { get; set; }
        public bool IsResolved { get; set; }
        public string? ResolveNote { get; set; }
        public DateTime? ResolveTime { get; set; }
    }
}
