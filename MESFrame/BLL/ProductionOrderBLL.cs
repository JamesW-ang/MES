using System;
using System.Collections.Generic;
using MESFrame.DAL;
using MESFrame.Models;

namespace MESFrame.BLL
{
    /// <summary>
    /// 生产订单业务逻辑层
    /// </summary>
    public class ProductionOrderBLL
    {
        public static List<ProductionOrder> GetAllOrders()
        {
            return ProductionOrderDAL.GetAllOrders();
        }

        public static ProductionOrder GetOrderByNo(string orderNo)
        {
            return ProductionOrderDAL.GetOrderByNo(orderNo);
        }

        public static bool CreateOrder(ProductionOrder order)
        {
            if (string.IsNullOrEmpty(order.OrderNo))
            {
                order.OrderNo = GenerateOrderNo();
            }

            if (ProductionOrderDAL.GetOrderByNo(order.OrderNo) != null)
            {
                throw new Exception("订单号已存在！");
            }

            order.Status = "待生产";
            order.CompletedQuantity = 0;
            order.CreateTime = DateTime.Now;

            return ProductionOrderDAL.InsertOrder(order);
        }

        public static bool UpdateOrder(ProductionOrder order)
        {
            return ProductionOrderDAL.UpdateOrder(order);
        }

        public static bool StartProduction(string orderNo, string equipmentCode, string operatorName)
        {
            var order = ProductionOrderDAL.GetOrderByNo(orderNo);
            if (order == null)
            {
                throw new Exception("订单不存在！");
            }

            if (order.Status != "待生产")
            {
                throw new Exception("订单状态不正确，无法开始生产！");
            }

            order.Status = "生产中";
            order.StartTime = DateTime.Now;
            order.EquipmentCode = equipmentCode;
            order.Operator = operatorName;

            // 更新设备状态
            EquipmentDAL.UpdateEquipmentStatus(equipmentCode, "运行中");

            return ProductionOrderDAL.UpdateOrder(order);
        }

        public static bool CompleteProduction(string orderNo, int completedQuantity)
        {
            var order = ProductionOrderDAL.GetOrderByNo(orderNo);
            if (order == null)
            {
                throw new Exception("订单不存在！");
            }

            order.CompletedQuantity += completedQuantity;

            if (order.CompletedQuantity >= order.Quantity)
            {
                order.Status = "已完成";
                order.EndTime = DateTime.Now;
                if (!string.IsNullOrEmpty(order.EquipmentCode))
                {
                    EquipmentDAL.UpdateEquipmentStatus(order.EquipmentCode, "空闲");
                }
            }

            return ProductionOrderDAL.UpdateOrder(order);
        }

        public static bool CancelOrder(string orderNo)
        {
            var order = ProductionOrderDAL.GetOrderByNo(orderNo);
            if (order == null)
            {
                throw new Exception("订单不存在！");
            }

            if (order.Status == "已完成")
            {
                throw new Exception("已完成订单无法取消！");
            }

            order.Status = "已取消";
            order.EndTime = DateTime.Now;

            if (!string.IsNullOrEmpty(order.EquipmentCode))
            {
                EquipmentDAL.UpdateEquipmentStatus(order.EquipmentCode, "空闲");
            }

            return ProductionOrderDAL.UpdateOrder(order);
        }

        public static bool DeleteOrder(string orderNo)
        {
            var order = ProductionOrderDAL.GetOrderByNo(orderNo);
            if (order != null && order.Status != "待生产")
            {
                throw new Exception("只能删除待生产状态的订单！");
            }

            return ProductionOrderDAL.DeleteOrder(orderNo);
        }

        private static string GenerateOrderNo()
        {
            return "PO" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }
    }
}
