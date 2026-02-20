using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using MESFrame.Models;
using MESFrame.Common;

namespace MESFrame.Communication
{
    /// <summary>
    /// 设备端JSON报文解析与数据清洗（兼容A项目设备端标准）
    /// </summary>
    public static class DeviceMessageParser
    {
        private static readonly Regex JsonObjectRegex = new Regex(@"\{[^{}]*(?:\{[^{}]*\}[^{}]*)*\}", RegexOptions.Singleline);

        /// <summary>
        /// 从原始字节/字符串中提取并解析JSON（支持粘包、换行分隔）
        /// </summary>
        public static List<DeviceMessage> ParseAndClean(string rawPayload)
        {
            var results = new List<DeviceMessage>();
            try
            {
                if (string.IsNullOrWhiteSpace(rawPayload)) return results;

                Logger.Debug($"开始解析设备报文，长度: {rawPayload.Length}", null, "Communication");
                
                // 1. 按换行或显式分隔符拆分
                var lines = rawPayload.Split(new[] { "\r\n", "\r", "\n", "||" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    var trimmed = line.Trim();
                    if (string.IsNullOrEmpty(trimmed)) continue;

                    // 2. 若整行不是JSON，尝试提取第一个完整JSON对象
                    if (trimmed.StartsWith("{"))
                    {
                        var parsed = TryParseOne(trimmed);
                        if (parsed != null) results.Add(parsed);
                    }
                    else
                    {
                        var matches = JsonObjectRegex.Matches(trimmed);
                        foreach (Match m in matches)
                        {
                            var parsed = TryParseOne(m.Value);
                            if (parsed != null) results.Add(parsed);
                        }
                    }
                }

                Logger.Info($"解析完成，成功解析 {results.Count} 条报文", null, "Communication");
            }
            catch (Exception ex)
            {
                Logger.Error("解析设备报文时发生异常", ex, "Communication");
            }
            return results;
        }

        /// <summary>
        /// 解析单条JSON并做数据清洗与校验
        /// </summary>
        public static DeviceMessage? TryParseOne(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            DeviceMessage? msg = null;
            try
            {
                msg = JsonConvert.DeserializeObject<DeviceMessage>(json);
                if (msg == null)
                {
                    Logger.Warning($"JSON反序列化返回null: {json.Substring(0, Math.Min(100, json.Length))}", null, "Communication");
                    return null;
                }
                msg.RawPayload = json;
                CleanAndValidate(msg);
                if (!msg.IsValid)
                {
                    Logger.Warning($"报文校验失败: {msg.InvalidReason}", null, "Communication");
                }
                return msg;
            }
            catch (Exception ex)
            {
                Logger.Error($"解析JSON失败: {json.Substring(0, Math.Min(200, json.Length))}", ex, "Communication");
                return null;
            }
        }

        /// <summary>
        /// 数据清洗：空值、类型、范围、必填项
        /// </summary>
        public static void CleanAndValidate(DeviceMessage msg)
        {
            msg.InvalidReason = null;
            msg.IsValid = false;

            // 必填：设备编码
            if (string.IsNullOrWhiteSpace(msg.EquipmentCode))
            {
                msg.InvalidReason = "equipmentCode 不能为空";
                return;
            }
            msg.EquipmentCode = msg.EquipmentCode.Trim();

            // 生产上报必须有数量
            if (string.Equals(msg.MsgType, "report", StringComparison.OrdinalIgnoreCase))
            {
                if (msg.Quantity < 0) msg.Quantity = 0;
                if (msg.PassQty.HasValue && msg.PassQty.Value < 0) msg.PassQty = 0;
                if (msg.FailQty.HasValue && msg.FailQty.Value < 0) msg.FailQty = 0;
                if (string.IsNullOrWhiteSpace(msg.QualityStatus))
                    msg.QualityStatus = (msg.FailQty.GetValueOrDefault(0) == 0) ? "OK" : "NG";
                else
                    msg.QualityStatus = msg.QualityStatus.Trim().ToUpperInvariant() == "OK" ? "合格" : "不合格";
            }

            msg.MsgType = (msg.MsgType ?? "report").Trim().ToLowerInvariant();
            if (msg.Parameters == null) msg.Parameters = new Dictionary<string, object>();

            msg.IsValid = true;
        }

        /// <summary>
        /// 将清洗后的设备报文转为生产数据记录（用于入库）
        /// </summary>
        public static ProductionData ToProductionData(DeviceMessage msg, string? orderNo, string? productCode, string operatorName)
        {
            var data = new ProductionData
            {
                OrderNo = orderNo ?? msg.OrderNo ?? "",
                EquipmentCode = msg.EquipmentCode,
                ProductCode = productCode ?? msg.ProductCode ?? "",
                Quantity = msg.Quantity,
                QualityStatus = msg.QualityStatus ?? "合格",
                ProductionTime = ParseTimestamp(msg.Timestamp),
                Operator = operatorName,
                Parameters = msg.Parameters != null ? JsonConvert.SerializeObject(msg.Parameters) : "",
                Remarks = msg.RawPayload ?? ""
            };
            return data;
        }

        private static DateTime ParseTimestamp(string? ts)
        {
            if (string.IsNullOrWhiteSpace(ts)) return DateTime.Now;
            if (DateTime.TryParse(ts, out var dt)) return dt;
            if (long.TryParse(ts, out var ms))
            {
                try
                {
                    return DateTimeOffset.FromUnixTimeMilliseconds(ms).LocalDateTime;
                }
                catch { }
            }
            return DateTime.Now;
        }
    }
}
