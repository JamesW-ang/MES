using System;

namespace MESFrame.Models
{
    /// <summary>
    /// 生产订单模型
    /// </summary>
    public class ProductionOrder
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int CompletedQuantity { get; set; }
        public string Status { get; set; } = "待生产";
        public DateTime CreateTime { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string Operator { get; set; } = string.Empty;
        public string EquipmentCode { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
    }
}
