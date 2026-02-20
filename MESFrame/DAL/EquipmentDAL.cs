using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using MESFrame.Models;

namespace MESFrame.DAL
{
    /// <summary>
    /// 设备数据访问层
    /// </summary>
    public class EquipmentDAL
    {
        public static List<Equipment> GetAllEquipment()
        {
            var equipmentList = new List<Equipment>();
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "SELECT * FROM Equipment ORDER BY EquipmentCode";
                using (var command = new SqliteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        equipmentList.Add(MapToEquipment(reader));
                    }
                }
            }
            return equipmentList;
        }

        public static Equipment GetEquipmentByCode(string equipmentCode)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "SELECT * FROM Equipment WHERE EquipmentCode = @EquipmentCode";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@EquipmentCode", equipmentCode);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapToEquipment(reader);
                        }
                    }
                }
            }
            return null;
        }

        public static bool InsertEquipment(Equipment equipment)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = @"
                    INSERT INTO Equipment 
                    (EquipmentCode, EquipmentName, EquipmentType, Status, Location, SerialPort, BaudRate, LastUpdateTime, Remarks)
                    VALUES (@EquipmentCode, @EquipmentName, @EquipmentType, @Status, @Location, @SerialPort, @BaudRate, @LastUpdateTime, @Remarks)";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@EquipmentCode", equipment.EquipmentCode);
                    command.Parameters.AddWithValue("@EquipmentName", equipment.EquipmentName);
                    command.Parameters.AddWithValue("@EquipmentType", equipment.EquipmentType ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Status", equipment.Status);
                    command.Parameters.AddWithValue("@Location", equipment.Location ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@SerialPort", equipment.SerialPort ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@BaudRate", equipment.BaudRate);
                    command.Parameters.AddWithValue("@LastUpdateTime", equipment.LastUpdateTime);
                    command.Parameters.AddWithValue("@Remarks", equipment.Remarks ?? (object)DBNull.Value);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool UpdateEquipment(Equipment equipment)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = @"
                    UPDATE Equipment SET
                        EquipmentName = @EquipmentName,
                        EquipmentType = @EquipmentType,
                        Status = @Status,
                        Location = @Location,
                        SerialPort = @SerialPort,
                        BaudRate = @BaudRate,
                        LastUpdateTime = @LastUpdateTime,
                        Remarks = @Remarks
                    WHERE EquipmentCode = @EquipmentCode";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@EquipmentCode", equipment.EquipmentCode);
                    command.Parameters.AddWithValue("@EquipmentName", equipment.EquipmentName);
                    command.Parameters.AddWithValue("@EquipmentType", equipment.EquipmentType ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Status", equipment.Status);
                    command.Parameters.AddWithValue("@Location", equipment.Location ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@SerialPort", equipment.SerialPort ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@BaudRate", equipment.BaudRate);
                    command.Parameters.AddWithValue("@LastUpdateTime", equipment.LastUpdateTime);
                    command.Parameters.AddWithValue("@Remarks", equipment.Remarks ?? (object)DBNull.Value);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool UpdateEquipmentStatus(string equipmentCode, string status)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "UPDATE Equipment SET Status = @Status, LastUpdateTime = datetime('now') WHERE EquipmentCode = @EquipmentCode";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Status", status);
                    command.Parameters.AddWithValue("@EquipmentCode", equipmentCode);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool DeleteEquipment(string equipmentCode)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string sql = "DELETE FROM Equipment WHERE EquipmentCode = @EquipmentCode";
                using (var command = new SqliteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@EquipmentCode", equipmentCode);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        private static Equipment MapToEquipment(SqliteDataReader reader)
        {
            return new Equipment
            {
                Id = Convert.ToInt32(reader["Id"]),
                EquipmentCode = reader["EquipmentCode"].ToString(),
                EquipmentName = reader["EquipmentName"].ToString(),
                EquipmentType = reader["EquipmentType"] != DBNull.Value ? reader["EquipmentType"].ToString() : string.Empty,
                Status = reader["Status"].ToString(),
                Location = reader["Location"] != DBNull.Value ? reader["Location"].ToString() : string.Empty,
                SerialPort = reader["SerialPort"] != DBNull.Value ? reader["SerialPort"].ToString() : string.Empty,
                BaudRate = Convert.ToInt32(reader["BaudRate"]),
                LastUpdateTime = reader["LastUpdateTime"] != DBNull.Value ? Convert.ToDateTime(reader["LastUpdateTime"]) : DateTime.Now,
                Remarks = reader["Remarks"] != DBNull.Value ? reader["Remarks"].ToString() : string.Empty
            };
        }
    }
}
