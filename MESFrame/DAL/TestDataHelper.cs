using System;
using System.Text.Json;
using Microsoft.Data.Sqlite;

namespace MESFrame.DAL
{
    /// <summary>
    /// 测试数据生成辅助类（用于开发和演示）
    /// </summary>
    public static class TestDataHelper
    {
        /// <summary>
        /// 生成测试数据（仅在数据库为空时生成，避免重复）
        /// </summary>
        public static void GenerateTestData()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                // 检查是否已有数据，避免重复生成
                using (var checkCmd = conn.CreateCommand())
                {
                    checkCmd.CommandText = "SELECT COUNT(*) FROM ProductionOrders";
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                    {
                        return; // 已有数据，不重复生成
                    }
                }

                // ============================================
                // 测试数据说明：
                // 1. 设备数据：3台设备，模拟果链生产线
                // 2. 生产订单：5个订单，包含不同状态和产品
                // 3. 生产数据：最近7天的生产记录，包含合格和不合格数据
                // 4. 预警数据：模拟良率预警和交期预警
                // ============================================

                // ========== 1. 设备测试数据 ==========
                // 模拟3台生产设备，用于果链产品生产
                string[] equipmentInserts = {
                    // 设备1：iPhone组装线
                    @"INSERT INTO Equipment (EquipmentCode, EquipmentName, EquipmentType, Status, Location, SerialPort, BaudRate, LastUpdateTime, Remarks) 
                      VALUES ('EQ001', 'iPhone组装线A', '组装线', '运行中', 'A区-1号', 'COM3', 9600, datetime('now'), '测试数据：iPhone 15 Pro Max 组装线')",
                    
                    // 设备2：iPad测试线
                    @"INSERT INTO Equipment (EquipmentCode, EquipmentName, EquipmentType, Status, Location, SerialPort, BaudRate, LastUpdateTime, Remarks) 
                      VALUES ('EQ002', 'iPad测试线B', '测试线', '运行中', 'B区-2号', 'COM4', 9600, datetime('now'), '测试数据：iPad Pro 测试线')",
                    
                    // 设备3：MacBook包装线
                    @"INSERT INTO Equipment (EquipmentCode, EquipmentName, EquipmentType, Status, Location, SerialPort, BaudRate, LastUpdateTime, Remarks) 
                      VALUES ('EQ003', 'MacBook包装线C', '包装线', '空闲', 'C区-3号', 'COM5', 9600, datetime('now', '-1 hour'), '测试数据：MacBook Pro 包装线')"
                };

                // ========== 2. 生产订单测试数据 ==========
                // 模拟5个订单，包含不同状态：待生产、生产中、已完成
                string[] orderInserts = {
                    // 订单1：iPhone订单（生产中，接近交期）
                    @"INSERT INTO ProductionOrders (OrderNo, ProductCode, ProductName, Quantity, CompletedQuantity, Status, CreateTime, StartTime, EndTime, Operator, EquipmentCode, Remarks) 
                      VALUES ('ORD20260219001', 'IPH15PM256', 'iPhone 15 Pro Max 256GB', 1000, 750, '生产中', datetime('now', '-5 days'), datetime('now', '-4 days'), datetime('now', '+1 day'), 'admin', 'EQ001', '测试数据：iPhone订单，良率95%')",
                    
                    // 订单2：iPad订单（已完成）
                    @"INSERT INTO ProductionOrders (OrderNo, ProductCode, ProductName, Quantity, CompletedQuantity, Status, CreateTime, StartTime, EndTime, Operator, EquipmentCode, Remarks) 
                      VALUES ('ORD20260218001', 'IPADPRO128', 'iPad Pro 12.9寸 128GB', 500, 500, '已完成', datetime('now', '-10 days'), datetime('now', '-9 days'), datetime('now', '-2 days'), 'admin', 'EQ002', '测试数据：iPad订单，已完成，良率98%')",
                    
                    // 订单3：MacBook订单（待生产）
                    @"INSERT INTO ProductionOrders (OrderNo, ProductCode, ProductName, Quantity, CompletedQuantity, Status, CreateTime, StartTime, EndTime, Operator, EquipmentCode, Remarks) 
                      VALUES ('ORD20260220001', 'MBP14M2', 'MacBook Pro 14寸 M2', 300, 0, '待生产', datetime('now', '-2 days'), NULL, datetime('now', '+3 days'), NULL, 'EQ003', '测试数据：MacBook订单，待开始生产')",
                    
                    // 订单4：iPhone订单（生产中，交期紧急）
                    @"INSERT INTO ProductionOrders (OrderNo, ProductCode, ProductName, Quantity, CompletedQuantity, Status, CreateTime, StartTime, EndTime, Operator, EquipmentCode, Remarks) 
                      VALUES ('ORD20260217001', 'IPH15PM512', 'iPhone 15 Pro Max 512GB', 800, 600, '生产中', datetime('now', '-7 days'), datetime('now', '-6 days'), datetime('now', '-1 day'), 'admin', 'EQ001', '测试数据：iPhone订单，交期紧急，良率92%')",
                    
                    // 订单5：AirPods订单（生产中）
                    @"INSERT INTO ProductionOrders (OrderNo, ProductCode, ProductName, Quantity, CompletedQuantity, Status, CreateTime, StartTime, EndTime, Operator, EquipmentCode, Remarks) 
                      VALUES ('ORD20260216001', 'AIRPODSPRO', 'AirPods Pro 2代', 2000, 1500, '生产中', datetime('now', '-8 days'), datetime('now', '-7 days'), datetime('now', '+2 days'), 'admin', 'EQ002', '测试数据：AirPods订单，良率96%')"
                };

                // ========== 3. 生产数据测试数据 ==========
                // 生成最近7天的生产记录，模拟实际生产情况
                // 包含合格和不合格数据，用于测试良率统计
                var productionDataInserts = GenerateProductionDataInserts();

                // ========== 4. 预警测试数据 ==========
                // 模拟良率预警和交期预警
                string[] alertInserts = {
                    // 良率预警：订单ORD20260217001良率低于95%
                    @"INSERT INTO Alerts (RuleCode, AlertLevel, Title, Content, SourceId, IsRead, CreateTime) 
                      VALUES ('YIELD_LOW', '警告', '良率过低预警', '订单 ORD20260217001 (iPhone 15 Pro Max 512GB) 当前良率 92%，低于阈值 95%', 'ORD20260217001', 0, datetime('now', '-2 hours'))",
                    
                    // 交期预警：订单ORD20260217001即将到期
                    @"INSERT INTO Alerts (RuleCode, AlertLevel, Title, Content, SourceId, IsRead, CreateTime) 
                      VALUES ('ORDER_DUE', '提醒', '订单交期预警', '订单 ORD20260217001 (iPhone 15 Pro Max 512GB) 计划完成时间：明天，请关注生产进度', 'ORD20260217001', 0, datetime('now', '-1 day'))",
                    
                    // 已读预警（用于测试）
                    @"INSERT INTO Alerts (RuleCode, AlertLevel, Title, Content, SourceId, IsRead, CreateTime, ReadTime) 
                      VALUES ('YIELD_LOW', '提醒', '良率提醒', '订单 ORD20260219001 良率 95%，接近阈值', 'ORD20260219001', 1, datetime('now', '-3 days'), datetime('now', '-2 days'))"
                };

                // ========== 执行插入 ==========
                using (var cmd = conn.CreateCommand())
                {
                    // 插入设备数据
                    foreach (var sql in equipmentInserts)
                    {
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }

                    // 插入订单数据
                    foreach (var sql in orderInserts)
                    {
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }

                    // 插入生产数据
                    foreach (var sql in productionDataInserts)
                    {
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }

                    // 插入预警数据
                    foreach (var sql in alertInserts)
                    {
                        cmd.CommandText = sql;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        /// <summary>
        /// 生成生产数据测试记录（最近7天）
        /// </summary>
        private static string[] GenerateProductionDataInserts()
        {
            var inserts = new System.Collections.Generic.List<string>();
            var random = new Random(42); // 固定种子，确保测试数据可重复

            // 订单配置：订单号 -> (设备代码, 产品代码, 总数量, 已完成数量, 良率%)
            var orderConfigs = new System.Collections.Generic.Dictionary<string, (string eq, string prod, int total, int done, double yield)>
            {
                { "ORD20260219001", ("EQ001", "IPH15PM256", 1000, 750, 95.0) },  // iPhone订单，良率95%
                { "ORD20260218001", ("EQ002", "IPADPRO128", 500, 500, 98.0) },   // iPad订单，良率98%（已完成）
                { "ORD20260217001", ("EQ001", "IPH15PM512", 800, 600, 92.0) },   // iPhone订单，良率92%（低于阈值）
                { "ORD20260216001", ("EQ002", "AIRPODSPRO", 2000, 1500, 96.0) }  // AirPods订单，良率96%
            };

            // 为每个订单生成最近7天的生产数据
            for (int day = 0; day < 7; day++)
            {
                var date = DateTime.Now.AddDays(-day);
                
                foreach (var orderConfig in orderConfigs)
                {
                    var orderNo = orderConfig.Key;
                    var (eqCode, prodCode, total, done, yield) = orderConfig.Value;

                    // 每天的生产量：根据订单进度分配
                    int dailyTarget = day < 3 ? total / 7 : (done - total / 7 * 3) / 4; // 前3天平均，后4天根据剩余量分配
                    if (dailyTarget <= 0) continue;

                    // 每天生成多条记录（模拟多次生产批次）
                    int batches = random.Next(3, 8); // 每天3-8个批次
                    int totalDailyQty = 0;

                    for (int batch = 0; batch < batches && totalDailyQty < dailyTarget; batch++)
                    {
                        // 批次数量：随机，但不超过每日目标
                        int batchQty = Math.Min(random.Next(50, 200), dailyTarget - totalDailyQty);
                        if (batchQty <= 0) break;

                        // 根据良率计算合格和不合格数量
                        int passQty = (int)(batchQty * yield / 100.0);
                        int failQty = batchQty - passQty;

                        // 生成时间：当天随机时间
                        int hour = random.Next(8, 18); // 8点到18点
                        int minute = random.Next(0, 60);
                        var productionTime = date.Date.AddHours(hour).AddMinutes(minute);

                        // 插入合格数据（测试数据，使用参数化查询避免SQL注入）
                        if (passQty > 0)
                        {
                            // 注意：这里使用字符串拼接是因为测试数据是固定的、可控的
                            // 生产环境应使用参数化查询
                            var batchJson = JsonSerializer.Serialize(new { batch = batch });
                            inserts.Add($@"
                                INSERT INTO ProductionData (OrderNo, EquipmentCode, ProductCode, Quantity, QualityStatus, ProductionTime, Operator, Parameters, Remarks) 
                                VALUES ('{orderNo}', '{eqCode}', '{prodCode}', {passQty}, '合格', '{productionTime:yyyy-MM-dd HH:mm:ss}', 'admin', '{batchJson}', '测试数据：合格产品')");
                        }

                        // 插入不合格数据（测试数据）
                        if (failQty > 0)
                        {
                            var batchJson = JsonSerializer.Serialize(new { batch = batch });
                            inserts.Add($@"
                                INSERT INTO ProductionData (OrderNo, EquipmentCode, ProductCode, Quantity, QualityStatus, ProductionTime, Operator, Parameters, Remarks) 
                                VALUES ('{orderNo}', '{eqCode}', '{prodCode}', {failQty}, '不合格', '{productionTime:yyyy-MM-dd HH:mm:ss}', 'admin', '{batchJson}', '测试数据：不合格产品')");
                        }

                        totalDailyQty += batchQty;
                    }
                }
            }

            return inserts.ToArray();
        }
    }
}
