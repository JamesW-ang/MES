using System;
using System.Linq;
using System.Windows.Forms;
using MESFrame.Common;
using MESFrame.BLL;
using MESFrame.Models;

namespace MESFrame.Forms
{
    /// <summary>
    /// 测试与调试窗体：用于测试日志记录和错误追踪功能
    /// </summary>
    public partial class TestForm : Form
    {
        private System.Windows.Forms.Button btnTestLog;
        private System.Windows.Forms.Button btnTestException;
        private System.Windows.Forms.Button btnTestDeviceMessage;
        private System.Windows.Forms.Button btnTestDatabase;
        private System.Windows.Forms.TextBox txtResult;

        public TestForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.btnTestLog = new Button { Text = "测试日志记录", Location = new System.Drawing.Point(20, 20), Width = 150, Height = 35 };
            this.btnTestException = new Button { Text = "测试异常捕获", Location = new System.Drawing.Point(190, 20), Width = 150, Height = 35 };
            this.btnTestDeviceMessage = new Button { Text = "测试设备报文", Location = new System.Drawing.Point(360, 20), Width = 150, Height = 35 };
            this.btnTestDatabase = new Button { Text = "测试数据库操作", Location = new System.Drawing.Point(530, 20), Width = 150, Height = 35 };

            this.btnTestLog.Click += BtnTestLog_Click;
            this.btnTestException.Click += BtnTestException_Click;
            this.btnTestDeviceMessage.Click += BtnTestDeviceMessage_Click;
            this.btnTestDatabase.Click += BtnTestDatabase_Click;

            this.txtResult = new TextBox
            {
                Location = new System.Drawing.Point(20, 70),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                Font = new System.Drawing.Font("Consolas", 9F),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            this.Controls.AddRange(new Control[] { btnTestLog, btnTestException, btnTestDeviceMessage, btnTestDatabase, txtResult });
            this.ClientSize = new System.Drawing.Size(700, 390);
            this.MinimumSize = new System.Drawing.Size(700, 390);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "测试与调试";
        }

        private void AppendResult(string message)
        {
            txtResult.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\r\n");
        }

        private void BtnTestLog_Click(object sender, EventArgs e)
        {
            AppendResult("开始测试日志记录...");
            try
            {
                Logger.Debug("这是一条Debug日志", null, "Test");
                Logger.Info("这是一条Info日志", null, "Test");
                Logger.Warning("这是一条Warning日志", null, "Test");
                Logger.Error("这是一条Error日志", null, "Test");
                Logger.Fatal("这是一条Fatal日志", null, "Test");
                AppendResult("✓ 日志记录测试完成，请查看 Logs 文件夹和错误追踪界面");
            }
            catch (Exception ex)
            {
                AppendResult($"✗ 日志记录测试失败: {ex.Message}");
            }
        }

        private void BtnTestException_Click(object sender, EventArgs e)
        {
            AppendResult("开始测试异常捕获...");
            try
            {
                throw new InvalidOperationException("这是一个测试异常");
            }
            catch (Exception ex)
            {
                Logger.Error("测试异常捕获", ex, "Test");
                AppendResult($"✓ 异常已记录: {ex.Message}");
                AppendResult("请查看错误追踪界面查看详细堆栈信息");
            }
        }

        private void BtnTestDeviceMessage_Click(object sender, EventArgs e)
        {
            AppendResult("开始测试设备报文解析...");
            try
            {
                var testJson = @"{
                    ""msgType"": ""report"",
                    ""equipmentCode"": ""EQ_TEST"",
                    ""orderNo"": ""PO_TEST001"",
                    ""quantity"": 10,
                    ""passQty"": 9,
                    ""failQty"": 1,
                    ""qualityStatus"": ""OK""
                }";
                var messages = Communication.DeviceMessageParser.ParseAndClean(testJson);
                if (messages.Count > 0 && messages[0].IsValid)
                {
                    AppendResult($"✓ 设备报文解析成功: 设备{messages[0].EquipmentCode}，数量{messages[0].Quantity}");
                }
                else
                {
                    AppendResult("✗ 设备报文解析失败");
                }

                // 测试无效JSON
                var invalidJson = "{invalid json}";
                var invalidMessages = Communication.DeviceMessageParser.ParseAndClean(invalidJson);
                AppendResult($"无效JSON测试: 解析结果 {invalidMessages.Count} 条（应为0）");
            }
            catch (Exception ex)
            {
                Logger.Error("设备报文测试异常", ex, "Test");
                AppendResult($"✗ 设备报文测试失败: {ex.Message}");
            }
        }

        private void BtnTestDatabase_Click(object sender, EventArgs e)
        {
            AppendResult("开始测试数据库操作...");
            try
            {
                // 测试查询错误日志
                var logs = ErrorLogBLL.GetErrorLogs(DateTime.Now.AddDays(-1), DateTime.Now, null, null, false, 10);
                AppendResult($"✓ 查询到 {logs.Count} 条错误日志");

                // 测试统计
                var stats = ErrorLogBLL.GetErrorStatistics(DateTime.Now.AddDays(-7), DateTime.Now);
                AppendResult($"✓ 错误统计: {string.Join(", ", stats.Select(kv => $"{kv.Key}={kv.Value}"))}");

                // 测试未解决数量
                int unresolved = ErrorLogBLL.GetUnresolvedCount();
                AppendResult($"✓ 未解决错误数: {unresolved}");
            }
            catch (Exception ex)
            {
                Logger.Error("数据库测试异常", ex, "Test");
                AppendResult($"✗ 数据库测试失败: {ex.Message}");
            }
        }
    }
}
