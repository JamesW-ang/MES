using System;
using System.Collections.Generic;
using MESFrame.DAL;
using MESFrame.Models;

namespace MESFrame.BLL
{
    public static class AlertBLL
    {
        public static List<Alert> GetUnreadAlerts(int top = 50) => AlertDAL.GetUnreadAlerts(top);
        public static List<Alert> GetAllAlerts(DateTime? from, DateTime? to, int limit = 200) 
            => AlertDAL.GetAllAlerts(from, to, limit);
        public static List<AlertRule> GetAlertRules() => AlertDAL.GetAlertRules();
        public static void MarkRead(int alertId) => AlertDAL.MarkRead(alertId);

        public static void RaiseAlert(string ruleCode, string level, string title, string? content = null, string? sourceId = null)
        {
            AlertDAL.InsertAlert(new Alert
            {
                RuleCode = ruleCode,
                AlertLevel = level,
                Title = title,
                Content = content,
                SourceId = sourceId,
                CreateTime = DateTime.Now
            });
        }

        /// <summary>检查良率预警：低于规则阈值则产生预警</summary>
        public static void CheckYieldAlert(string orderNo, double yieldPercent)
        {
            var rules = AlertDAL.GetAlertRules();
            foreach (var r in rules)
            {
                if (!r.IsEnabled || r.RuleType != "YIELD" || !r.ThresholdPercent.HasValue) continue;
                bool trigger = r.CompareType == "LT" && yieldPercent < r.ThresholdPercent.Value;
                if (trigger)
                    RaiseAlert(r.RuleCode, "警告", "良率过低", $"订单 {orderNo} 当前良率 {yieldPercent:F1}% 低于阈值 {r.ThresholdPercent}%", orderNo);
            }
        }

        /// <summary>检查订单交期预警：剩余天数小于等于规则阈值</summary>
        public static void CheckOrderDueAlert(ProductionOrder order)
        {
            if (order.EndTime == null) return;
            var rules = AlertDAL.GetAlertRules();
            foreach (var r in rules)
            {
                if (!r.IsEnabled || r.RuleType != "ORDER_DUE" || !r.ThresholdValue.HasValue) continue;
                var daysLeft = (order.EndTime.Value - DateTime.Now).TotalDays;
                bool trigger = r.CompareType == "LE" && daysLeft <= r.ThresholdValue.Value;
                if (trigger)
                    RaiseAlert(r.RuleCode, "提醒", "订单交期临近", $"订单 {order.OrderNo} 计划完成时间 {order.EndTime:yyyy-MM-dd}，剩余约 {daysLeft:F0} 天", order.OrderNo);
            }
        }

        /// <summary>设备异常预警</summary>
        public static void RaiseEquipmentAlert(string equipmentCode, string message)
        {
            var rules = AlertDAL.GetAlertRules();
            foreach (var r in rules)
            {
                if (!r.IsEnabled || r.RuleType != "EQUIPMENT") continue;
                RaiseAlert(r.RuleCode, "警告", "设备异常", $"{equipmentCode}: {message}", equipmentCode);
                break;
            }
        }
    }
}
