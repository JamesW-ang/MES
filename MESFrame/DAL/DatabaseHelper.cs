using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace MESFrame.DAL
{
    /// <summary>
    /// 数据库操作辅助类（使用 Microsoft.Data.Sqlite，官方维护）
    /// </summary>
    public class DatabaseHelper
    {
        private static string _connectionString = "Data Source=MESDatabase.db";

        /// <summary>
        /// 初始化数据库
        /// </summary>
        public static void InitializeDatabase()
        {
            // Microsoft.Data.Sqlite 在 Open 时若文件不存在会自动创建
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();

                // 创建生产订单表
                string createOrderTable = @"
                    CREATE TABLE IF NOT EXISTS ProductionOrders (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        OrderNo TEXT NOT NULL UNIQUE,
                        ProductCode TEXT NOT NULL,
                        ProductName TEXT NOT NULL,
                        Quantity INTEGER NOT NULL,
                        CompletedQuantity INTEGER DEFAULT 0,
                        Status TEXT DEFAULT '待生产',
                        CreateTime DATETIME NOT NULL,
                        StartTime DATETIME,
                        EndTime DATETIME,
                        Operator TEXT,
                        EquipmentCode TEXT,
                        Remarks TEXT
                    )";

                // 创建设备表
                string createEquipmentTable = @"
                    CREATE TABLE IF NOT EXISTS Equipment (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        EquipmentCode TEXT NOT NULL UNIQUE,
                        EquipmentName TEXT NOT NULL,
                        EquipmentType TEXT,
                        Status TEXT DEFAULT '空闲',
                        Location TEXT,
                        SerialPort TEXT,
                        BaudRate INTEGER DEFAULT 9600,
                        LastUpdateTime DATETIME,
                        Remarks TEXT
                    )";

                // 创建生产数据表
                string createProductionDataTable = @"
                    CREATE TABLE IF NOT EXISTS ProductionData (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        OrderNo TEXT NOT NULL,
                        EquipmentCode TEXT NOT NULL,
                        ProductCode TEXT NOT NULL,
                        Quantity INTEGER NOT NULL,
                        QualityStatus TEXT DEFAULT '合格',
                        ProductionTime DATETIME NOT NULL,
                        Operator TEXT,
                        Parameters TEXT,
                        Remarks TEXT
                    )";

                // 创建用户表
                string createUserTable = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL,
                        Role TEXT DEFAULT '操作员',
                        CreateTime DATETIME NOT NULL,
                        LastLoginTime DATETIME,
                        IsActive INTEGER DEFAULT 1
                    )";

                // 预警规则表
                string createAlertRuleTable = @"
                    CREATE TABLE IF NOT EXISTS AlertRules (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        RuleCode TEXT NOT NULL UNIQUE,
                        RuleName TEXT NOT NULL,
                        RuleType TEXT NOT NULL,
                        ThresholdValue REAL,
                        ThresholdPercent REAL,
                        CompareType TEXT,
                        IsEnabled INTEGER DEFAULT 1,
                        CreateTime DATETIME NOT NULL,
                        Remarks TEXT
                    )";

                // 预警记录表
                string createAlertTable = @"
                    CREATE TABLE IF NOT EXISTS Alerts (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        RuleCode TEXT NOT NULL,
                        AlertLevel TEXT NOT NULL,
                        Title TEXT NOT NULL,
                        Content TEXT,
                        SourceId TEXT,
                        IsRead INTEGER DEFAULT 0,
                        CreateTime DATETIME NOT NULL,
                        ReadTime DATETIME
                    )";

                // 错误日志表
                string createErrorLogTable = @"
                    CREATE TABLE IF NOT EXISTS ErrorLogs (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Level TEXT NOT NULL,
                        Module TEXT NOT NULL,
                        Message TEXT NOT NULL,
                        ExceptionType TEXT,
                        ExceptionMessage TEXT,
                        StackTrace TEXT,
                        UserName TEXT,
                        EquipmentCode TEXT,
                        OrderNo TEXT,
                        CreateTime DATETIME NOT NULL,
                        IsResolved INTEGER DEFAULT 0,
                        ResolveNote TEXT,
                        ResolveTime DATETIME
                    )";

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = createOrderTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createEquipmentTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createProductionDataTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createUserTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createAlertRuleTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createAlertTable;
                    command.ExecuteNonQuery();

                    command.CommandText = createErrorLogTable;
                    command.ExecuteNonQuery();
                }

                InsertDefaultAlertRules(connection);
                InsertDefaultUser(connection);
                
                // 生成测试数据（仅在开发/演示环境）
                // 注意：生产环境应注释掉此调用
                #if DEBUG
                TestDataHelper.GenerateTestData();
                #endif
            }
        }

        private static void InsertDefaultAlertRules(SqliteConnection connection)
        {
            string check = "SELECT COUNT(*) FROM AlertRules";
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = check;
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) return;
            }
            string[] inserts = {
                "INSERT INTO AlertRules (RuleCode, RuleName, RuleType, ThresholdPercent, CompareType, IsEnabled, CreateTime) VALUES ('YIELD_LOW', '良率过低预警', 'YIELD', 95.0, 'LT', 1, datetime('now'))",
                "INSERT INTO AlertRules (RuleCode, RuleName, RuleType, ThresholdValue, CompareType, IsEnabled, CreateTime) VALUES ('ORDER_DUE', '订单交期预警(天)', 'ORDER_DUE', 1, 'LE', 1, datetime('now'))",
                "INSERT INTO AlertRules (RuleCode, RuleName, RuleType, IsEnabled, CreateTime) VALUES ('EQUIPMENT_FAULT', '设备异常预警', 'EQUIPMENT', 1, datetime('now'))"
            };
            foreach (var sql in inserts)
            {
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void InsertDefaultUser(SqliteConnection connection)
        {
            string checkUser = "SELECT COUNT(*) FROM Users WHERE Username = 'admin'";
            using (var checkCmd = connection.CreateCommand())
            {
                checkCmd.CommandText = checkUser;
                if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0) return;
            }
            string insertUser = @"
                INSERT INTO Users (Username, Password, Role, CreateTime, IsActive)
                VALUES ('admin', 'admin123', '管理员', datetime('now'), 1)";
            using (var insertCmd = connection.CreateCommand())
            {
                insertCmd.CommandText = insertUser;
                insertCmd.ExecuteNonQuery();
            }
        }

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(_connectionString);
        }
    }
}
