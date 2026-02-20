using System;

namespace MESFrame.Models
{
    /// <summary>
    /// 生产数据模型
    /// </summary>
    public class ProductionData
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = string.Empty;
        public string EquipmentCode { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string QualityStatus { get; set; } = "合格";
        public DateTime ProductionTime { get; set; }
        public string Operator { get; set; } = string.Empty;
        public string Parameters { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
    }
}
