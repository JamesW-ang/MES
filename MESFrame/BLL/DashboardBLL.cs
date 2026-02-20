using System;
using System.Collections.Generic;
using MESFrame.DAL;

namespace MESFrame.BLL
{
    /// <summary>
    /// 生产看板业务：产量、良率、关键指标
    /// </summary>
    public static class DashboardBLL
    {
        public static (int total, int pass, int fail) GetTodayProduction() => DashboardDAL.GetTodayProductionCount();
        public static (int running, int idle) GetEquipmentStatus() => DashboardDAL.GetEquipmentStatusCount();
        public static List<(string orderNo, string productName, int planQty, int doneQty, string status)> GetTodayOrderProgress() 
            => DashboardDAL.GetTodayOrderProgress();
        public static List<(string orderNo, int total, int pass, double yield)> GetYieldByOrder(DateTime start, DateTime end) 
            => DashboardDAL.GetYieldByOrder(start, end);

        /// <summary>当日良率百分比</summary>
        public static double GetTodayYieldPercent()
        {
            var (total, pass, _) = GetTodayProduction();
            return total > 0 ? Math.Round(100.0 * pass / total, 2) : 0;
        }

        /// <summary>关键指标汇总（供看板显示）</summary>
        public static (string todayOutput, string todayYield, string runningEq, string idleEq, List<OrderProgressRow> orders) GetKeyIndicators()
        {
            var (total, pass, fail) = GetTodayProduction();
            var (running, idle) = GetEquipmentStatus();
            var orders = new List<OrderProgressRow>();
            foreach (var t in GetTodayOrderProgress())
                orders.Add(new OrderProgressRow { OrderNo = t.orderNo, ProductName = t.productName, PlanQty = t.planQty, DoneQty = t.doneQty, Status = t.status });
            double yield = total > 0 ? Math.Round(100.0 * pass / total, 1) : 0;
            return (total.ToString(), yield + "%", running.ToString(), idle.ToString(), orders);
        }

        public class OrderProgressRow
        {
            public string OrderNo { get; set; } = "";
            public string ProductName { get; set; } = "";
            public int PlanQty { get; set; }
            public int DoneQty { get; set; }
            public string Status { get; set; } = "";
        }
    }
}
