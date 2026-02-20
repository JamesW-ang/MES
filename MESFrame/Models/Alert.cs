using System;

namespace MESFrame.Models
{
    public class Alert
    {
        public int Id { get; set; }
        public string RuleCode { get; set; } = string.Empty;
        public string AlertLevel { get; set; } = "一般";
        public string Title { get; set; } = string.Empty;
        public string? Content { get; set; }
        public string? SourceId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime? ReadTime { get; set; }
    }

    public class AlertRule
    {
        public int Id { get; set; }
        public string RuleCode { get; set; } = string.Empty;
        public string RuleName { get; set; } = string.Empty;
        public string RuleType { get; set; } = string.Empty;
        public double? ThresholdValue { get; set; }
        public double? ThresholdPercent { get; set; }
        public string? CompareType { get; set; }
        public bool IsEnabled { get; set; } = true;
        public DateTime CreateTime { get; set; }
        public string? Remarks { get; set; }
    }
}
