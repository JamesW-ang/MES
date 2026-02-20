using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using MESFrame.Models;

namespace MESFrame.DAL
{
    /// <summary>
    /// 生产数据访问层
    /// </summary>
    public class ProductionDataDAL
    {
        public static bool InsertProductionData(ProductionData data)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = @"
                    INSERT INTO ProductionData 
                    (OrderNo, EquipmentCode, ProductCode, Quantity, QualityStatus, ProductionTime, Operator, Parameters, Remarks)
                    VALUES (@OrderNo, @EquipmentCode, @ProductCode, @Quantity, @QualityStatus, @ProductionTime, @Operator, @Parameters, @Remarks)";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@OrderNo", data.OrderNo);
                    command.Parameters.AddWithValue("@EquipmentCode", data.EquipmentCode);
                    command.Parameters.AddWithValue("@ProductCode", data.ProductCode);
                    command.Parameters.AddWithValue("@Quantity", data.Quantity);
                    command.Parameters.AddWithValue("@QualityStatus", data.QualityStatus);
                    command.Parameters.AddWithValue("@ProductionTime", data.ProductionTime);
                    command.Parameters.AddWithValue("@Operator", data.Operator ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Parameters", data.Parameters ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Remarks", data.Remarks ?? (object)DBNull.Value);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public static List<ProductionData> GetProductionDataByOrderNo(string orderNo)
        {
            var dataList = new List<ProductionData>();
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "SELECT * FROM ProductionData WHERE OrderNo = @OrderNo ORDER BY ProductionTime DESC";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@OrderNo", orderNo);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dataList.Add(MapToProductionData(reader));
                        }
                    }
                }
            }
            return dataList;
        }

        public static List<ProductionData> GetProductionDataByDateRange(DateTime startDate, DateTime endDate)
        {
            var dataList = new List<ProductionData>();
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "SELECT * FROM ProductionData WHERE ProductionTime >= @StartDate AND ProductionTime <= @EndDate ORDER BY ProductionTime DESC";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@StartDate", startDate);
                    command.Parameters.AddWithValue("@EndDate", endDate);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dataList.Add(MapToProductionData(reader));
                        }
                    }
                }
            }
            return dataList;
        }

        private static ProductionData MapToProductionData(SqliteDataReader reader)
        {
            return new ProductionData
            {
                Id = Convert.ToInt32(reader["Id"]),
                OrderNo = reader["OrderNo"].ToString(),
                EquipmentCode = reader["EquipmentCode"].ToString(),
                ProductCode = reader["ProductCode"].ToString(),
                Quantity = Convert.ToInt32(reader["Quantity"]),
                QualityStatus = reader["QualityStatus"].ToString(),
                ProductionTime = Convert.ToDateTime(reader["ProductionTime"]),
                Operator = reader["Operator"] != DBNull.Value ? reader["Operator"].ToString() : string.Empty,
                Parameters = reader["Parameters"] != DBNull.Value ? reader["Parameters"].ToString() : string.Empty,
                Remarks = reader["Remarks"] != DBNull.Value ? reader["Remarks"].ToString() : string.Empty
            };
        }
    }
}
