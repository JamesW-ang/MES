using System;

namespace MESFrame.Models
{
    /// <summary>
    /// 设备模型
    /// </summary>
    public class Equipment
    {
        public int Id { get; set; }
        public string EquipmentCode { get; set; } = string.Empty;
        public string EquipmentName { get; set; } = string.Empty;
        public string EquipmentType { get; set; } = string.Empty;
        public string Status { get; set; } = "空闲";
        public string Location { get; set; } = string.Empty;
        public string SerialPort { get; set; } = string.Empty;
        public int BaudRate { get; set; } = 9600;
        public DateTime LastUpdateTime { get; set; }
        public string Remarks { get; set; } = string.Empty;
    }
}
