using System;
using System.Collections.Generic;
using MESFrame.DAL;
using MESFrame.Models;

namespace MESFrame.BLL
{
    /// <summary>
    /// 设备业务逻辑层
    /// </summary>
    public class EquipmentBLL
    {
        public static List<Equipment> GetAllEquipment()
        {
            return EquipmentDAL.GetAllEquipment();
        }

        public static Equipment GetEquipmentByCode(string equipmentCode)
        {
            return EquipmentDAL.GetEquipmentByCode(equipmentCode);
        }

        public static bool AddEquipment(Equipment equipment)
        {
            if (string.IsNullOrEmpty(equipment.EquipmentCode))
            {
                throw new Exception("设备编码不能为空！");
            }

            if (EquipmentDAL.GetEquipmentByCode(equipment.EquipmentCode) != null)
            {
                throw new Exception("设备编码已存在！");
            }

            equipment.Status = "空闲";
            equipment.LastUpdateTime = DateTime.Now;

            return EquipmentDAL.InsertEquipment(equipment);
        }

        public static bool UpdateEquipment(Equipment equipment)
        {
            equipment.LastUpdateTime = DateTime.Now;
            return EquipmentDAL.UpdateEquipment(equipment);
        }

        public static bool UpdateEquipmentStatus(string equipmentCode, string status)
        {
            return EquipmentDAL.UpdateEquipmentStatus(equipmentCode, status);
        }

        public static bool DeleteEquipment(string equipmentCode)
        {
            // 检查设备是否正在使用
            var equipment = EquipmentDAL.GetEquipmentByCode(equipmentCode);
            if (equipment != null && equipment.Status == "运行中")
            {
                throw new Exception("设备正在运行中，无法删除！");
            }

            return EquipmentDAL.DeleteEquipment(equipmentCode);
        }

        public static List<Equipment> GetAvailableEquipment()
        {
            var allEquipment = EquipmentDAL.GetAllEquipment();
            return allEquipment.FindAll(e => e.Status == "空闲");
        }
    }
}
