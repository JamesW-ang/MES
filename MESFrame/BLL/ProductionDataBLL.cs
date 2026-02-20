using System;
using System.Collections.Generic;
using MESFrame.DAL;
using MESFrame.Models;
using MESFrame.Common;

namespace MESFrame.BLL
{
    /// <summary>
    /// 生产数据业务逻辑层
    /// </summary>
    public class ProductionDataBLL
    {
        public static bool RecordProductionData(ProductionData data)
        {
            try
            {
                if (string.IsNullOrEmpty(data.OrderNo))
                {
                    Logger.Error("记录生产数据失败：订单号为空", null, "Business");
                    throw new Exception("订单号不能为空！");
                }

                data.ProductionTime = DateTime.Now;
                Logger.Debug($"记录生产数据：订单{data.OrderNo}，设备{data.EquipmentCode}，数量{data.Quantity}，质量{data.QualityStatus}", null, "Business");

                // 记录生产数据
                bool result = ProductionDataDAL.InsertProductionData(data);

                // 更新订单完成数量
                if (result)
                {
                    ProductionOrderBLL.CompleteProduction(data.OrderNo, data.Quantity);
                    Logger.Info($"生产数据已记录：订单{data.OrderNo}", null, "Business");
                }
                else
                {
                    Logger.Warning($"生产数据入库返回false：订单{data.OrderNo}", null, "Business");
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.Error($"记录生产数据异常：订单{data.OrderNo}", ex, "Business");
                throw;
            }
        }

        public static List<ProductionData> GetProductionDataByOrderNo(string orderNo)
        {
            return ProductionDataDAL.GetProductionDataByOrderNo(orderNo);
        }

        public static List<ProductionData> GetProductionDataByDateRange(DateTime startDate, DateTime endDate)
        {
            return ProductionDataDAL.GetProductionDataByDateRange(startDate, endDate);
        }
    }
}
