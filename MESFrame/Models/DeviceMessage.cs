using System;
using Newtonsoft.Json;

namespace MESFrame.Models
{
    /// <summary>
    /// 设备端上报数据标准（A项目_设备端MES通讯标准V2.0 兼容）
    /// 设备商按此JSON格式发送，MES接收后解析与清洗
    /// </summary>
    public class DeviceMessage
    {
        /// <summary>消息类型：report=生产上报, heartbeat=心跳, alarm=报警</summary>
        [JsonProperty("msgType")]
        public string MsgType { get; set; } = "report";

        /// <summary>设备编码</summary>
        [JsonProperty("equipmentCode")]
        public string EquipmentCode { get; set; } = string.Empty;

        /// <summary>订单号（可选，未绑定时为空）</summary>
        [JsonProperty("orderNo")]
        public string? OrderNo { get; set; }

        /// <summary>产品编码</summary>
        [JsonProperty("productCode")]
        public string? ProductCode { get; set; }

        /// <summary>本批数量</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        /// <summary>合格数量</summary>
        [JsonProperty("passQty")]
        public int? PassQty { get; set; }

        /// <summary>不良数量</summary>
        [JsonProperty("failQty")]
        public int? FailQty { get; set; }

        /// <summary>单件质量状态：OK/NG</summary>
        [JsonProperty("qualityStatus")]
        public string? QualityStatus { get; set; }

        /// <summary>设备时间戳（ISO8601或毫秒）</summary>
        [JsonProperty("timestamp")]
        public string? Timestamp { get; set; }

        /// <summary>扩展参数（键值对）</summary>
        [JsonProperty("parameters")]
        public System.Collections.Generic.Dictionary<string, object>? Parameters { get; set; }

        /// <summary>原始报文（清洗前保留，便于追溯）</summary>
        [JsonIgnore]
        public string? RawPayload { get; set; }

        /// <summary>清洗后是否有效</summary>
        [JsonIgnore]
        public bool IsValid { get; set; }

        /// <summary>清洗/校验失败原因</summary>
        [JsonIgnore]
        public string? InvalidReason { get; set; }
    }
}
