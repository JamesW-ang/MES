using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using MESFrame.Models;

namespace MESFrame.DAL
{
    /// <summary>
    /// 生产订单数据访问层
    /// </summary>
    public class ProductionOrderDAL
    {
        public static List<ProductionOrder> GetAllOrders()
        {
            var orders = new List<ProductionOrder>();
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "SELECT * FROM ProductionOrders ORDER BY CreateTime DESC";
                using (var command = new SqliteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(MapToOrder(reader));
                    }
                }
            }
            return orders;
        }

        public static ProductionOrder GetOrderByNo(string orderNo)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "SELECT * FROM ProductionOrders WHERE OrderNo = @OrderNo";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@OrderNo", orderNo);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapToOrder(reader);
                        }
                    }
                }
            }
            return null;
        }

        public static bool InsertOrder(ProductionOrder order)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = @"
                    INSERT INTO ProductionOrders 
                    (OrderNo, ProductCode, ProductName, Quantity, Status, CreateTime, Operator, EquipmentCode, Remarks)
                    VALUES (@OrderNo, @ProductCode, @ProductName, @Quantity, @Status, @CreateTime, @Operator, @EquipmentCode, @Remarks)";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@OrderNo", order.OrderNo);
                    command.Parameters.AddWithValue("@ProductCode", order.ProductCode);
                    command.Parameters.AddWithValue("@ProductName", order.ProductName);
                    command.Parameters.AddWithValue("@Quantity", order.Quantity);
                    command.Parameters.AddWithValue("@Status", order.Status);
                    command.Parameters.AddWithValue("@CreateTime", order.CreateTime);
                    command.Parameters.AddWithValue("@Operator", order.Operator);
                    command.Parameters.AddWithValue("@EquipmentCode", order.EquipmentCode ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Remarks", order.Remarks ?? (object)DBNull.Value);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool UpdateOrder(ProductionOrder order)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = @"
                    UPDATE ProductionOrders SET
                        ProductCode = @ProductCode,
                        ProductName = @ProductName,
                        Quantity = @Quantity,
                        CompletedQuantity = @CompletedQuantity,
                        Status = @Status,
                        StartTime = @StartTime,
                        EndTime = @EndTime,
                        Operator = @Operator,
                        EquipmentCode = @EquipmentCode,
                        Remarks = @Remarks
                    WHERE OrderNo = @OrderNo";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@OrderNo", order.OrderNo);
                    command.Parameters.AddWithValue("@ProductCode", order.ProductCode);
                    command.Parameters.AddWithValue("@ProductName", order.ProductName);
                    command.Parameters.AddWithValue("@Quantity", order.Quantity);
                    command.Parameters.AddWithValue("@CompletedQuantity", order.CompletedQuantity);
                    command.Parameters.AddWithValue("@Status", order.Status);
                    command.Parameters.AddWithValue("@StartTime", order.StartTime.HasValue ? order.StartTime.Value : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@EndTime", order.EndTime.HasValue ? order.EndTime.Value : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Operator", order.Operator);
                    command.Parameters.AddWithValue("@EquipmentCode", order.EquipmentCode ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Remarks", order.Remarks ?? (object)DBNull.Value);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool DeleteOrder(string orderNo)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "DELETE FROM ProductionOrders WHERE OrderNo = @OrderNo";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@OrderNo", orderNo);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        private static ProductionOrder MapToOrder(SqliteDataReader reader)
        {
            return new ProductionOrder
            {
                Id = Convert.ToInt32(reader["Id"]),
                OrderNo = reader["OrderNo"].ToString(),
                ProductCode = reader["ProductCode"].ToString(),
                ProductName = reader["ProductName"].ToString(),
                Quantity = Convert.ToInt32(reader["Quantity"]),
                CompletedQuantity = Convert.ToInt32(reader["CompletedQuantity"]),
                Status = reader["Status"].ToString(),
                CreateTime = Convert.ToDateTime(reader["CreateTime"]),
                StartTime = reader["StartTime"] != DBNull.Value ? Convert.ToDateTime(reader["StartTime"]) : null,
                EndTime = reader["EndTime"] != DBNull.Value ? Convert.ToDateTime(reader["EndTime"]) : null,
                Operator = reader["Operator"] != DBNull.Value ? reader["Operator"].ToString() : string.Empty,
                EquipmentCode = reader["EquipmentCode"] != DBNull.Value ? reader["EquipmentCode"].ToString() : string.Empty,
                Remarks = reader["Remarks"] != DBNull.Value ? reader["Remarks"].ToString() : string.Empty
            };
        }
    }
}
