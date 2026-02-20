using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace MESFrame.DAL
{
    /// <summary>
    /// 统计数据访问层（用于图表展示）
    /// </summary>
    public static class StatisticsDAL
    {
        /// <summary>按日期统计产量（最近7天）</summary>
        public static List<(DateTime date, int total, int pass, int fail)> GetProductionByDate(int days = 7)
        {
            var list = new List<(DateTime, int, int, int)>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = @"SELECT 
                    date(ProductionTime) as ProdDate,
                    COALESCE(SUM(Quantity),0) as Total,
                    COALESCE(SUM(CASE WHEN QualityStatus='合格' THEN Quantity ELSE 0 END),0) as Pass,
                    COALESCE(SUM(CASE WHEN QualityStatus!='合格' THEN Quantity ELSE 0 END),0) as Fail
                    FROM ProductionData 
                    WHERE ProductionTime >= date('now','localtime','-" + days + @" days')
                    GROUP BY date(ProductionTime)
                    ORDER BY ProdDate";
                using (var cmd = new SqliteCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        var date = DateTime.Parse(r["ProdDate"].ToString() ?? DateTime.Now.ToString("yyyy-MM-dd"));
                        int total = Convert.ToInt32(r["Total"]);
                        int pass = Convert.ToInt32(r["Pass"]);
                        int fail = Convert.ToInt32(r["Fail"]);
                        list.Add((date, total, pass, fail));
                    }
                }
            }
            return list;
        }

        /// <summary>按小时统计今日产量</summary>
        public static List<(int hour, int total, int pass)> GetTodayProductionByHour()
        {
            var list = new List<(int, int, int)>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = @"SELECT 
                    CAST(strftime('%H', ProductionTime) AS INTEGER) as Hour,
                    COALESCE(SUM(Quantity),0) as Total,
                    COALESCE(SUM(CASE WHEN QualityStatus='合格' THEN Quantity ELSE 0 END),0) as Pass
                    FROM ProductionData 
                    WHERE date(ProductionTime)=date('now','localtime')
                    GROUP BY Hour
                    ORDER BY Hour";
                using (var cmd = new SqliteCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int hour = Convert.ToInt32(r["Hour"]);
                        int total = Convert.ToInt32(r["Total"]);
                        int pass = Convert.ToInt32(r["Pass"]);
                        list.Add((hour, total, pass));
                    }
                }
            }
            return list;
        }

        /// <summary>按设备统计产量</summary>
        public static List<(string equipmentCode, string equipmentName, int total, double yield)> GetProductionByEquipment(DateTime start, DateTime end)
        {
            var list = new List<(string, string, int, double)>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = @"SELECT 
                    pd.EquipmentCode,
                    COALESCE(e.EquipmentName, pd.EquipmentCode) as EquipmentName,
                    SUM(pd.Quantity) as Total,
                    SUM(CASE WHEN pd.QualityStatus='合格' THEN pd.Quantity ELSE 0 END) as Pass
                    FROM ProductionData pd
                    LEFT JOIN Equipment e ON pd.EquipmentCode = e.EquipmentCode
                    WHERE pd.ProductionTime >= @Start AND pd.ProductionTime <= @End
                    GROUP BY pd.EquipmentCode
                    ORDER BY Total DESC";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Start", start);
                    cmd.Parameters.AddWithValue("@End", end);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string code = r["EquipmentCode"].ToString() ?? "";
                            string name = r["EquipmentName"].ToString() ?? code;
                            int total = Convert.ToInt32(r["Total"]);
                            int pass = Convert.ToInt32(r["Pass"]);
                            double yield = total > 0 ? Math.Round(100.0 * pass / total, 1) : 0;
                            list.Add((code, name, total, yield));
                        }
                    }
                }
            }
            return list;
        }

        /// <summary>按产品统计产量</summary>
        public static List<(string productCode, string productName, int total, double yield)> GetProductionByProduct(DateTime start, DateTime end)
        {
            var list = new List<(string, string, int, double)>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = @"SELECT 
                    ProductCode,
                    COUNT(DISTINCT OrderNo) as OrderCount,
                    SUM(Quantity) as Total,
                    SUM(CASE WHEN QualityStatus='合格' THEN Quantity ELSE 0 END) as Pass
                    FROM ProductionData 
                    WHERE ProductionTime >= @Start AND ProductionTime <= @End
                    GROUP BY ProductCode
                    ORDER BY Total DESC";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Start", start);
                    cmd.Parameters.AddWithValue("@End", end);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string code = r["ProductCode"].ToString() ?? "";
                            int total = Convert.ToInt32(r["Total"]);
                            int pass = Convert.ToInt32(r["Pass"]);
                            double yield = total > 0 ? Math.Round(100.0 * pass / total, 1) : 0;
                            // 从订单表获取产品名称
                            string name = GetProductName(code) ?? code;
                            list.Add((code, name, total, yield));
                        }
                    }
                }
            }
            return list;
        }

        private static string? GetProductName(string productCode)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                var sql = "SELECT DISTINCT ProductName FROM ProductionOrders WHERE ProductCode = @Code LIMIT 1";
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Code", productCode);
                    var result = cmd.ExecuteScalar();
                    return result?.ToString();
                }
            }
        }
    }
}
