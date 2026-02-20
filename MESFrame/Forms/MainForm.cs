using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MESFrame.DAL;
using MESFrame.Common;
using MESFrame.BLL;
using MESFrame.Controls;

namespace MESFrame.Forms
{
    public partial class MainForm : Form
    {
        private string _currentUsername;
        private string _currentUserRole;
        private Panel pnlDashboard;
        private Form _embeddedForm; // 当前嵌入的视图（生产订单/生产数据/设备/预警/统计图表）
        private InfoCard cardTodayOutput;
        private InfoCard cardTodayYield;
        private InfoCard cardRunningEq;
        private InfoCard cardIdleEq;
        private DataGridView dgvRecentOrders;
        private DataGridView dgvRecentAlerts;
        private System.Windows.Forms.Timer refreshTimer;
        private Label lblRecentOrders;
        private Label lblRecentAlerts;

        public MainForm()
        {
            InitializeComponent();
            InitializeDashboard();
        }

        public MainForm(string username, string userRole) : this()
        {
            _currentUsername = username;
            _currentUserRole = userRole;
            UpdateUI();
        }

        private void UpdateUI()
        {
            lblUserInfo.Text = $"当前用户: {_currentUsername} ({_currentUserRole})";
            
            // 根据用户角色显示/隐藏菜单项
            if (_currentUserRole != "管理员")
            {
                menuEquipmentManagement.Enabled = false;
                menuUserManagement.Enabled = false;
            }
        }

        private void menuProductionOrder_Click(object sender, EventArgs e)
        {
            ShowEmbeddedView(GetOrCreateProductionOrderForm());
        }

        private void menuEquipmentManagement_Click(object sender, EventArgs e)
        {
            ShowEmbeddedView(GetOrCreateEquipmentForm());
        }

        private void menuProductionData_Click(object sender, EventArgs e)
        {
            ShowEmbeddedView(GetOrCreateProductionDataForm());
        }

        private void menuDataCollection_Click(object sender, EventArgs e)
        {
            try
            {
                var savedState = this.WindowState;
                var form = new DataCollectionForm(_currentUsername);
                form.ShowDialog();
                this.WindowState = savedState;
            }
            catch (Exception ex)
            {
                Logger.Error("打开数据采集界面失败", ex, "UI");
                MessageBox.Show($"打开数据采集界面失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuErrorTracking_Click(object sender, EventArgs e)
        {
            var savedState = this.WindowState;
            var form = new ErrorTrackingForm();
            form.ShowDialog();
            this.WindowState = savedState;
        }

        private void menuTest_Click(object sender, EventArgs e)
        {
            var savedState = this.WindowState;
            var form = new TestForm();
            form.ShowDialog();
            this.WindowState = savedState;
        }

        private void menuDashboard_Click(object sender, EventArgs e)
        {
            ShowDashboardView();
        }

        // 统计图表、监控大屏：仅嵌入主界面内容区，不单开窗口
        private void menuStatisticsChart_Click(object sender, EventArgs e)
        {
            ShowEmbeddedView(GetOrCreateStatisticsChartForm());
        }

        private void menuMonitoringScreen_Click(object sender, EventArgs e)
        {
            ShowEmbeddedView(GetOrCreateMonitoringScreenForm());
        }

        private void menuAlerts_Click(object sender, EventArgs e)
        {
            ShowEmbeddedView(GetOrCreateAlertsForm());
        }

        private void menuModbus_Click(object sender, EventArgs e)
        {
            try
            {
                var form = new ModbusConfigForm();
                form.Show();
            }
            catch (Exception ex)
            {
                Logger.Error("打开Modbus配置界面失败", ex, "UI");
                MessageBox.Show($"打开Modbus配置界面失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuOPC_Click(object sender, EventArgs e)
        {
            try
            {
                var form = new OPCConfigForm();
                form.Show();
            }
            catch (Exception ex)
            {
                Logger.Error("打开OPC配置界面失败", ex, "UI");
                MessageBox.Show($"打开OPC配置界面失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuUserManagement_Click(object sender, EventArgs e)
        {
            ShowEmbeddedView(GetOrCreateUserManagementForm());
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要退出系统吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // 嵌入视图的缓存（主界面内切换，不弹窗）
        private ProductionOrderForm _formProductionOrder;
        private ProductionDataForm _formProductionData;
        private EquipmentManagementForm _formEquipment;
        private AlertsForm _formAlerts;
        private StatisticsChartForm _formStatisticsChart;
        private UserManagementForm _formUserManagement;

        private ProductionOrderForm GetOrCreateProductionOrderForm()
        {
            if (_formProductionOrder == null || _formProductionOrder.IsDisposed)
            {
                _formProductionOrder = new ProductionOrderForm(_currentUsername);
                PrepareFormForEmbed(_formProductionOrder);
            }
            return _formProductionOrder;
        }

        private ProductionDataForm GetOrCreateProductionDataForm()
        {
            if (_formProductionData == null || _formProductionData.IsDisposed)
            {
                _formProductionData = new ProductionDataForm();
                PrepareFormForEmbed(_formProductionData);
            }
            return _formProductionData;
        }

        private EquipmentManagementForm GetOrCreateEquipmentForm()
        {
            if (_formEquipment == null || _formEquipment.IsDisposed)
            {
                _formEquipment = new EquipmentManagementForm();
                PrepareFormForEmbed(_formEquipment);
            }
            return _formEquipment;
        }

        private AlertsForm GetOrCreateAlertsForm()
        {
            if (_formAlerts == null || _formAlerts.IsDisposed)
            {
                _formAlerts = new AlertsForm();
                PrepareFormForEmbed(_formAlerts);
            }
            return _formAlerts;
        }

        private StatisticsChartForm GetOrCreateStatisticsChartForm()
        {
            if (_formStatisticsChart == null || _formStatisticsChart.IsDisposed)
            {
                _formStatisticsChart = new StatisticsChartForm();
                PrepareFormForEmbed(_formStatisticsChart);
            }
            return _formStatisticsChart;
        }

        private MonitoringScreenForm _formMonitoringScreen;

        private MonitoringScreenForm GetOrCreateMonitoringScreenForm()
        {
            if (_formMonitoringScreen == null || _formMonitoringScreen.IsDisposed)
            {
                _formMonitoringScreen = new MonitoringScreenForm();
                PrepareFormForEmbed(_formMonitoringScreen);
            }
            return _formMonitoringScreen;
        }

        private UserManagementForm GetOrCreateUserManagementForm()
        {
            if (_formUserManagement == null || _formUserManagement.IsDisposed)
            {
                _formUserManagement = new UserManagementForm();
                PrepareFormForEmbed(_formUserManagement);
            }
            return _formUserManagement;
        }

        private static void PrepareFormForEmbed(Form f)
        {
            f.FormBorderStyle = FormBorderStyle.None;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            f.WindowState = FormWindowState.Normal;
        }

        private void ShowDashboardView()
        {
            if (_embeddedForm != null)
            {
                _embeddedForm.Hide();
                _embeddedForm.Parent = null;
                _embeddedForm = null;
            }
            if (pnlDashboard != null)
            {
                pnlDashboard.Parent = contentPanel;
                pnlDashboard.Dock = DockStyle.Fill;
                pnlDashboard.BringToFront();
                pnlDashboard.Visible = true;
            }
        }

        private void ShowEmbeddedView(Form f)
        {
            if (f == null) return;
            // 挂起主窗体布局，避免切换面板时菜单栏（生产/设备/系统）被重新缩放变小
            this.SuspendLayout();
            try
            {
                if (pnlDashboard != null)
                    pnlDashboard.Visible = false;
                if (_embeddedForm != null && _embeddedForm != f)
                {
                    _embeddedForm.Hide();
                    _embeddedForm.Parent = null;
                }
                _embeddedForm = f;
                f.Parent = contentPanel;
                f.Dock = DockStyle.Fill;
                f.Show();
                f.BringToFront();
                // 只对内容区及嵌入窗体布局，不触发表单整体重算，避免菜单栏变化
                contentPanel.PerformLayout();
                if (f.IsHandleCreated)
                    f.PerformLayout();
            }
            finally
            {
                this.ResumeLayout(false);
            }
        }

        private void InitializeDashboard()
        {
            // 果链风格：蓝色背景
            this.BackColor = Color.FromArgb(0, 122, 255); // 苹果蓝 #007AFF

            // 创建仪表盘面板（放入内容区，与嵌入视图切换）
            pnlDashboard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(242, 242, 247),
                AutoScroll = true,
                Padding = new Padding(30, 30, 30, 30)
            };
            contentPanel.Controls.Add(pnlDashboard);
            pnlDashboard.BringToFront();

            int padding = 30;
            int y = 0;
            int cardWidth = 220;
            int cardHeight = 150; // 足够高度避免单位/数值被裁切
            int gap = 20;
            int startX = 0;

            // 关键指标卡片（Resize 时会按窗口宽度重算位置与大小）
            cardTodayOutput = new InfoCard
            {
                Title = "今日产量",
                Value = "0",
                Unit = "件",
                AccentColor = Color.FromArgb(0, 122, 255),
                Location = new Point(startX, y),
                Size = new Size(cardWidth, cardHeight),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            pnlDashboard.Controls.Add(cardTodayOutput);

            cardTodayYield = new InfoCard
            {
                Title = "今日良率",
                Value = "0",
                Unit = "%",
                AccentColor = Color.FromArgb(52, 199, 89),
                Location = new Point(startX + cardWidth + gap, y),
                Size = new Size(cardWidth, cardHeight),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            pnlDashboard.Controls.Add(cardTodayYield);

            cardRunningEq = new InfoCard
            {
                Title = "运行中设备",
                Value = "0",
                Unit = "台",
                AccentColor = Color.FromArgb(255, 149, 0),
                Location = new Point(startX + (cardWidth + gap) * 2, y),
                Size = new Size(cardWidth, cardHeight),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            pnlDashboard.Controls.Add(cardRunningEq);

            cardIdleEq = new InfoCard
            {
                Title = "空闲设备",
                Value = "0",
                Unit = "台",
                AccentColor = Color.FromArgb(142, 142, 147),
                Location = new Point(startX + (cardWidth + gap) * 3, y),
                Size = new Size(cardWidth, cardHeight),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            pnlDashboard.Controls.Add(cardIdleEq);

            y += cardHeight + 30;

            // 最近订单
            lblRecentOrders = new Label
            {
                Text = "最近订单",
                Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 67),
                Location = new Point(startX, y),
                AutoSize = true
            };
            pnlDashboard.Controls.Add(lblRecentOrders);

            y += 35;
            dgvRecentOrders = new DataGridView
            {
                Location = new Point(startX, y),
                Height = 200,
                Width = Math.Max(400, 800),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 40,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.FromArgb(230, 230, 230),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(247, 247, 250),
                    ForeColor = Color.FromArgb(60, 60, 67),
                    Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Padding = new Padding(8, 8, 8, 8)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(60, 60, 67),
                    Font = new Font("Microsoft YaHei UI", 9F),
                    Padding = new Padding(8, 6, 8, 6),
                    SelectionBackColor = Color.FromArgb(0, 122, 255),
                    SelectionForeColor = Color.White
                },
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvRecentOrders.RowTemplate.Height = 28;
            pnlDashboard.Controls.Add(dgvRecentOrders);

            y += 200 + 35;

            // 最近预警
            lblRecentAlerts = new Label
            {
                Text = "最近预警",
                Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 67),
                Location = new Point(startX, y),
                AutoSize = true
            };
            pnlDashboard.Controls.Add(lblRecentAlerts);

            y += 35;
            dgvRecentAlerts = new DataGridView
            {
                Location = new Point(startX, y),
                Height = 180,
                Width = Math.Max(400, 800),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 40,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.FromArgb(230, 230, 230),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(247, 247, 250),
                    ForeColor = Color.FromArgb(60, 60, 67),
                    Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Padding = new Padding(8, 8, 8, 8)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(60, 60, 67),
                    Font = new Font("Microsoft YaHei UI", 9F),
                    Padding = new Padding(8, 6, 8, 6),
                    SelectionBackColor = Color.FromArgb(0, 122, 255),
                    SelectionForeColor = Color.White
                },
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvRecentAlerts.RowTemplate.Height = 28;
            pnlDashboard.Controls.Add(dgvRecentAlerts);

            // 自动刷新定时器
            refreshTimer = new System.Windows.Forms.Timer { Interval = 30000 }; // 30秒
            refreshTimer.Tick += (s, e) => RefreshDashboard();
            refreshTimer.Start();

            // 窗口大小变化时调整控件
            this.Resize += MainForm_Resize;
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (pnlDashboard == null || cardTodayOutput == null || dgvRecentOrders == null || dgvRecentAlerts == null) return;

            int padding = 30;
            int gap = 20;
            int cardHeight = 150;
            int availWidth = pnlDashboard.ClientSize.Width - padding * 2;
            if (availWidth <= 0) return;

            // 四张卡片：随窗口宽度等分，最小宽度 160
            int cardWidth = Math.Max(160, (availWidth - gap * 3) / 4);
            var cards = new[] { cardTodayOutput, cardTodayYield, cardRunningEq, cardIdleEq };
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].Location = new Point(padding + i * (cardWidth + gap), padding);
                cards[i].Size = new Size(cardWidth, cardHeight);
            }

            int yOrders = padding + cardHeight + 30 + 35; // 卡片区 + 标题“最近订单”上
            int totalForTables = pnlDashboard.ClientSize.Height - padding * 2 - (padding + cardHeight + 30 + 35 + 35 + 35);
            int h1 = Math.Max(160, totalForTables / 2);
            int h2 = Math.Max(160, totalForTables - h1);

            lblRecentOrders.Location = new Point(padding, padding + cardHeight + 30);
            dgvRecentOrders.Location = new Point(padding, yOrders);
            dgvRecentOrders.Size = new Size(availWidth, h1);

            int yAlertsTitle = padding + cardHeight + 30 + 35 + h1 + 35;
            lblRecentAlerts.Location = new Point(padding, yAlertsTitle);
            dgvRecentAlerts.Location = new Point(padding, yAlertsTitle + 35);
            dgvRecentAlerts.Size = new Size(availWidth, h2);
        }

        private void RefreshDashboard()
        {
            try
            {
                // 更新关键指标
                var (todayOutput, todayYield, runningEq, idleEq, orders) = DashboardBLL.GetKeyIndicators();
                cardTodayOutput.Value = todayOutput;
                cardTodayYield.Value = todayYield;
                cardRunningEq.Value = runningEq;
                cardIdleEq.Value = idleEq;

                // 更新最近订单（最多10条）
                var recentOrders = orders.Take(10).ToList();
                dgvRecentOrders.DataSource = recentOrders;
                if (dgvRecentOrders.Columns.Count > 0)
                {
                    dgvRecentOrders.Columns["OrderNo"].HeaderText = "订单号";
                    dgvRecentOrders.Columns["OrderNo"].MinimumWidth = 120;
                    dgvRecentOrders.Columns["ProductName"].HeaderText = "产品名称";
                    dgvRecentOrders.Columns["ProductName"].MinimumWidth = 150;
                    dgvRecentOrders.Columns["PlanQty"].HeaderText = "计划数量";
                    dgvRecentOrders.Columns["PlanQty"].MinimumWidth = 80;
                    dgvRecentOrders.Columns["DoneQty"].HeaderText = "完成数量";
                    dgvRecentOrders.Columns["DoneQty"].MinimumWidth = 80;
                    dgvRecentOrders.Columns["Status"].HeaderText = "状态";
                    dgvRecentOrders.Columns["Status"].MinimumWidth = 80;
                    // 状态列颜色
                    foreach (DataGridViewRow row in dgvRecentOrders.Rows)
                    {
                        if (row.Cells["Status"].Value?.ToString() == "生产中")
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(255, 149, 0);
                        else if (row.Cells["Status"].Value?.ToString() == "已完成")
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(52, 199, 89);
                    }
                }

                // 更新最近预警（最多5条未读）
                var alerts = AlertBLL.GetUnreadAlerts(5);
                dgvRecentAlerts.DataSource = alerts;
                if (dgvRecentAlerts.Columns.Count > 0)
                {
                    dgvRecentAlerts.Columns["Id"].Visible = false;
                    if (dgvRecentAlerts.Columns.Contains("RuleCode"))
                    {
                        dgvRecentAlerts.Columns["RuleCode"].HeaderText = "规则";
                        dgvRecentAlerts.Columns["RuleCode"].MinimumWidth = 100;
                    }
                    if (dgvRecentAlerts.Columns.Contains("AlertLevel"))
                    {
                        dgvRecentAlerts.Columns["AlertLevel"].HeaderText = "级别";
                        dgvRecentAlerts.Columns["AlertLevel"].MinimumWidth = 60;
                    }
                    if (dgvRecentAlerts.Columns.Contains("Title"))
                    {
                        dgvRecentAlerts.Columns["Title"].HeaderText = "标题";
                        dgvRecentAlerts.Columns["Title"].MinimumWidth = 150;
                    }
                    if (dgvRecentAlerts.Columns.Contains("Content"))
                    {
                        dgvRecentAlerts.Columns["Content"].HeaderText = "内容";
                        dgvRecentAlerts.Columns["Content"].MinimumWidth = 200;
                    }
                    if (dgvRecentAlerts.Columns.Contains("CreateTime"))
                    {
                        dgvRecentAlerts.Columns["CreateTime"].HeaderText = "时间";
                        dgvRecentAlerts.Columns["CreateTime"].MinimumWidth = 120;
                    }
                    // 预警级别颜色
                    foreach (DataGridViewRow row in dgvRecentAlerts.Rows)
                    {
                        var level = row.Cells["AlertLevel"].Value?.ToString();
                        if (level == "警告")
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(255, 59, 48);
                        else if (level == "提醒")
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(255, 149, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("刷新仪表盘失败", ex, "UI");
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                Logger.Info("MES系统启动", null, "System");
                DatabaseHelper.InitializeDatabase();
                Logger.Info("数据库初始化完成", null, "System");
                
                // 交期预警：对进行中且有计划完成时间的订单检查
                try
                {
                    foreach (var order in ProductionOrderBLL.GetAllOrders())
                    {
                        if ((order.Status == "生产中" || order.Status == "待生产") && order.EndTime.HasValue)
                            AlertBLL.CheckOrderDueAlert(order);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Warning("交期预警检查异常", ex, "System");
                }

                // 初始化仪表盘数据
                RefreshDashboard();
            }
            catch (Exception ex)
            {
                Logger.Fatal("系统启动失败", ex, "System");
                MessageBox.Show($"系统启动失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
