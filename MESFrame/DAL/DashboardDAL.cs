using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace MESFrame.DAL
{
    /// <summary>
    /// 看板统计用数据
    /// </summary>
    public static class DashboardDAL
    {
        /// <summary>当日生产总量、合格量、不良量</summary>
        public static (int total, int pass, int fail) GetTodayProductionCount()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = @"SELECT 
                    COALESCE(SUM(Quantity),0) as Total,
                    COALESCE(SUM(CASE WHEN QualityStatus='合格' THEN Quantity ELSE 0 END),0) as Pass,
                    COALESCE(SUM(CASE WHEN QualityStatus!='合格' THEN Quantity ELSE 0 END),0) as Fail
                    FROM ProductionData WHERE date(ProductionTime)=date('now','localtime')";
                using (var cmd = new SqliteCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        int total = Convert.ToInt32(r["Total"]);
                        int pass = Convert.ToInt32(r["Pass"]);
                        int fail = Convert.ToInt32(r["Fail"]);
                        return (total, pass, fail);
                    }
                }
            }
            return (0, 0, 0);
        }

        /// <summary>当日各订单完成情况</summary>
        public static List<(string orderNo, string productName, int planQty, int doneQty, string status)> GetTodayOrderProgress()
        {
            var list = new List<(string, string, int, int, string)>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = @"SELECT o.OrderNo, o.ProductName, o.Quantity as PlanQty, o.CompletedQuantity as DoneQty, o.Status
                    FROM ProductionOrders o
                    WHERE o.Status IN ('生产中','待生产') OR (o.Status='已完成' AND date(o.EndTime)=date('now','localtime'))
                    ORDER BY o.CreateTime DESC LIMIT 20";
                using (var cmd = new SqliteCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        list.Add((
                            r["OrderNo"].ToString() ?? "",
                            r["ProductName"].ToString() ?? "",
                            Convert.ToInt32(r["PlanQty"]),
                            Convert.ToInt32(r["DoneQty"]),
                            r["Status"].ToString() ?? ""
                        ));
                }
            }
            return list;
        }

        /// <summary>运行中设备数、空闲数</summary>
        public static (int running, int idle) GetEquipmentStatusCount()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqliteCommand("SELECT Status, COUNT(*) as C FROM Equipment GROUP BY Status", conn))
                using (var r = cmd.ExecuteReader())
                {
                    int run = 0, idle = 0;
                    while (r.Read())
                    {
                        var status = r["Status"].ToString() ?? "";
                        var c = Convert.ToInt32(r["C"]);
                        if (status == "运行中") run = c;
                        else if (status == "空闲") idle = c;
                    }
                    return (run, idle);
                }
            }
        }

        /// <summary>指定日期范围良率（按订单汇总：订单号, 总数量, 合格数, 良率）</summary>
        public static List<(string orderNo, int total, int pass, double yield)> GetYieldByOrder(DateTime start, DateTime end)
        {
            var list = new List<(string, int, int, double)>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = @"SELECT OrderNo,
                    SUM(Quantity) as Total,
                    SUM(CASE WHEN QualityStatus='合格' THEN Quantity ELSE 0 END) as Pass
                    FROM ProductionData WHERE ProductionTime>=@S AND ProductionTime<=@E
                    GROUP BY OrderNo";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@S", start);
                    cmd.Parameters.AddWithValue("@E", end);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                        {
                            int total = Convert.ToInt32(r["Total"]);
                            int pass = Convert.ToInt32(r["Pass"]);
                            double yield = total > 0 ? (100.0 * pass / total) : 0;
                            list.Add((r["OrderNo"].ToString() ?? "", total, pass, yield));
                        }
                }
            }
            return list;
        }
    }
}
