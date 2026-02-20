using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LiveCharts;
using LiveCharts.Wpf;
using MESFrame.BLL;
using MESFrame.Controls;
using MESFrame.DAL;
using CartesianChart = LiveCharts.WinForms.CartesianChart;

namespace MESFrame.Forms
{
    /// <summary>
    /// 实时监控大屏（果链风格，规范布局 + 嵌入统计图表）
    /// </summary>
    public partial class MonitoringScreenForm : Form
    {
        private Panel pnlMain;
        private InfoCard cardTodayOutput;
        private InfoCard cardTodayYield;
        private InfoCard cardRunningEq;
        private InfoCard cardTotalOrders;
        private DataGridView dgvRealTimeOrders;
        private DataGridView dgvRealTimeAlerts;
        private CartesianChart chartProduction;
        private Label lblTitle;
        private Label lblTime;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.Timer timeTimer;

        public MonitoringScreenForm()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.Sizable; // 允许调整大小
            this.WindowState = FormWindowState.Normal; // 允许用户选择全屏或窗口模式
            this.TopMost = false; // 不强制置顶，允许用户切换
            this.KeyPreview = true;
            this.KeyDown += (s, e) => 
            { 
                if (e.KeyCode != Keys.Escape) return;
                // 嵌入主界面时不响应 ESC，避免与主窗体冲突
                if (Parent != null) return;
                if (WindowState == FormWindowState.Maximized)
                {
                    WindowState = FormWindowState.Normal;
                    FormBorderStyle = FormBorderStyle.Sizable;
                }
                else
                {
                    WindowState = FormWindowState.Maximized;
                    FormBorderStyle = FormBorderStyle.None;
                }
            };
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(0, 122, 255);
            this.Text = "实时监控大屏";

            pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(0, 0, 0),
                AutoScroll = false,
                Padding = new Padding(24, 20, 24, 20)
            };
            this.Controls.Add(pnlMain);

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = Padding.Empty
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));   // 标题+时间
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 210F));   // 4 张卡片（略增高避免裁切）
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));   // 订单+图表+预警
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));    // 底部提示

            // 标题行：左右分列，避免时间被裁切
            var headerRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = Padding.Empty };
            headerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            lblTitle = new Label
            {
                Text = "MES生产实时监控大屏",
                Font = new Font("Microsoft YaHei UI", 28F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Dock = DockStyle.Left
            };
            lblTime = new Label
            {
                Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Font = new Font("Microsoft YaHei UI", 16F),
                ForeColor = Color.FromArgb(220, 220, 220),
                AutoSize = true,
                Dock = DockStyle.Right
            };
            var headerLeft = new Panel { Dock = DockStyle.Fill };
            headerLeft.Controls.Add(lblTitle);
            var headerRight = new Panel { Dock = DockStyle.Fill };
            headerRight.Controls.Add(lblTime);
            headerRow.Controls.Add(headerLeft, 0, 0);
            headerRow.Controls.Add(headerRight, 1, 0);
            mainLayout.Controls.Add(headerRow, 0, 0);

            timeTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            timeTimer.Tick += (s, e) => lblTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            timeTimer.Start();

            // 卡片行：每张卡片放在带最小尺寸的容器内，防止被裁切
            var cardsRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Padding = Padding.Empty
            };
            for (int i = 0; i < 4; i++)
                cardsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            const int cardMinW = 200;
            const int cardMinH = 190;
            cardTodayOutput = new InfoCard
            {
                Title = "今日产量",
                Value = "0",
                Unit = "件",
                AccentColor = Color.FromArgb(0, 122, 255),
                Dock = DockStyle.Fill,
                MinimumSize = new Size(cardMinW, cardMinH)
            };
            cardTodayYield = new InfoCard
            {
                Title = "今日良率",
                Value = "0",
                Unit = "%",
                AccentColor = Color.FromArgb(52, 199, 89),
                Dock = DockStyle.Fill,
                MinimumSize = new Size(cardMinW, cardMinH)
            };
            cardRunningEq = new InfoCard
            {
                Title = "运行中设备",
                Value = "0",
                Unit = "台",
                AccentColor = Color.FromArgb(255, 149, 0),
                Dock = DockStyle.Fill,
                MinimumSize = new Size(cardMinW, cardMinH)
            };
            cardTotalOrders = new InfoCard
            {
                Title = "进行中订单",
                Value = "0",
                Unit = "单",
                AccentColor = Color.FromArgb(175, 82, 222),
                Dock = DockStyle.Fill,
                MinimumSize = new Size(cardMinW, cardMinH)
            };
            var wrap = (Control c, int col) =>
            {
                var p = new Panel { Dock = DockStyle.Fill, MinimumSize = new Size(cardMinW, cardMinH), Padding = new Padding(0, 0, col < 3 ? 8 : 0, 0) };
                c.Dock = DockStyle.Fill;
                p.Controls.Add(c);
                return p;
            };
            cardsRow.Controls.Add(wrap(cardTodayOutput, 0), 0, 0);
            cardsRow.Controls.Add(wrap(cardTodayYield, 1), 1, 0);
            cardsRow.Controls.Add(wrap(cardRunningEq, 2), 2, 0);
            cardsRow.Controls.Add(wrap(cardTotalOrders, 3), 3, 0);
            mainLayout.Controls.Add(cardsRow, 0, 1);

            // 内容行：左 订单表，右 图表+预警表（规范排布，字体完整）
            var contentRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = Padding.Empty
            };
            contentRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            contentRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            var leftPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = Padding.Empty };
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var lblOrders = new Label
            {
                Text = "实时订单状态",
                Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Dock = DockStyle.Left
            };
            leftPanel.Controls.Add(lblOrders, 0, 0);
            dgvRealTimeOrders = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(28, 28, 30),
                GridColor = Color.FromArgb(60, 60, 67),
                BorderStyle = BorderStyle.None,
                ColumnHeadersHeight = 44,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(44, 44, 46),
                    ForeColor = Color.White,
                    Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold),
                    Padding = new Padding(10, 8, 10, 8)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(28, 28, 30),
                    ForeColor = Color.White,
                    Font = new Font("Microsoft YaHei UI", 10.5F),
                    Padding = new Padding(10, 6, 10, 6),
                    SelectionBackColor = Color.FromArgb(0, 122, 255),
                    SelectionForeColor = Color.White
                },
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvRealTimeOrders.RowTemplate.Height = 32;
            leftPanel.Controls.Add(dgvRealTimeOrders, 0, 1);
            contentRow.Controls.Add(leftPanel, 0, 0);

            var rightPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(20, 0, 0, 0) };
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            var lblChart = new Label
            {
                Text = "统计图表",
                Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Dock = DockStyle.Left
            };
            rightPanel.Controls.Add(lblChart, 0, 0);
            chartProduction = new CartesianChart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(28, 28, 30),
                Zoom = ZoomingOptions.Xy,
                Hoverable = true
            };
            rightPanel.Controls.Add(chartProduction, 0, 1);
            var lblAlerts = new Label
            {
                Text = "预警信息",
                Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Dock = DockStyle.Left
            };
            rightPanel.Controls.Add(lblAlerts, 0, 2);
            dgvRealTimeAlerts = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(28, 28, 30),
                GridColor = Color.FromArgb(60, 60, 67),
                BorderStyle = BorderStyle.None,
                ColumnHeadersHeight = 44,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(44, 44, 46),
                    ForeColor = Color.White,
                    Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold),
                    Padding = new Padding(10, 8, 10, 8)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(28, 28, 30),
                    ForeColor = Color.White,
                    Font = new Font("Microsoft YaHei UI", 10.5F),
                    Padding = new Padding(10, 6, 10, 6),
                    SelectionBackColor = Color.FromArgb(0, 122, 255),
                    SelectionForeColor = Color.White
                },
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvRealTimeAlerts.RowTemplate.Height = 32;
            rightPanel.Controls.Add(dgvRealTimeAlerts, 0, 3);
            contentRow.Controls.Add(rightPanel, 1, 0);

            mainLayout.Controls.Add(contentRow, 0, 2);

            var lblTip = new Label
            {
                Text = "按 ESC 键切换全屏/窗口模式",
                Font = new Font("Microsoft YaHei UI", 12F),
                ForeColor = Color.FromArgb(142, 142, 147),
                AutoSize = true,
                Dock = DockStyle.Left
            };
            var tipPanel = new Panel { Dock = DockStyle.Fill };
            tipPanel.Controls.Add(lblTip);
            mainLayout.Controls.Add(tipPanel, 0, 3);

            pnlMain.Controls.Add(mainLayout);

            refreshTimer = new System.Windows.Forms.Timer { Interval = 5000 };
            refreshTimer.Tick += (s, e) => RefreshData();
            refreshTimer.Start();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RefreshData();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            // 嵌入主界面时随主窗体缩放，立即刷新布局
            if (Width > 0 && Height > 0)
                PerformLayout();
        }

        private void RefreshData()
        {
            try
            {
                var (todayOutput, todayYield, runningEq, idleEq, orders) = DashboardBLL.GetKeyIndicators();
                cardTodayOutput.Value = todayOutput;
                cardTodayYield.Value = todayYield;
                cardRunningEq.Value = runningEq;
                cardTotalOrders.Value = orders.Count(o => o.Status == "生产中" || o.Status == "待生产").ToString();

                // 实时订单（最多15条）
                var recentOrders = orders.Take(15).ToList();
                dgvRealTimeOrders.DataSource = recentOrders;
                if (dgvRealTimeOrders.Columns.Count > 0)
                {
                    dgvRealTimeOrders.Columns["OrderNo"].HeaderText = "订单号";
                    dgvRealTimeOrders.Columns["ProductName"].HeaderText = "产品";
                    dgvRealTimeOrders.Columns["PlanQty"].HeaderText = "计划";
                    dgvRealTimeOrders.Columns["DoneQty"].HeaderText = "完成";
                    dgvRealTimeOrders.Columns["Status"].HeaderText = "状态";
                    foreach (DataGridViewRow row in dgvRealTimeOrders.Rows)
                    {
                        var status = row.Cells["Status"].Value?.ToString();
                        if (status == "生产中")
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(255, 149, 0);
                        else if (status == "已完成")
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(52, 199, 89);
                    }
                }

                // 实时预警（最多10条）
                var alerts = AlertBLL.GetUnreadAlerts(10);
                dgvRealTimeAlerts.DataSource = alerts;
                if (dgvRealTimeAlerts.Columns.Count > 0)
                {
                    dgvRealTimeAlerts.Columns["Id"].Visible = false;
                    if (dgvRealTimeAlerts.Columns.Contains("AlertLevel")) dgvRealTimeAlerts.Columns["AlertLevel"].HeaderText = "级别";
                    if (dgvRealTimeAlerts.Columns.Contains("Title")) dgvRealTimeAlerts.Columns["Title"].HeaderText = "标题";
                    if (dgvRealTimeAlerts.Columns.Contains("CreateTime")) dgvRealTimeAlerts.Columns["CreateTime"].HeaderText = "时间";
                    foreach (DataGridViewRow row in dgvRealTimeAlerts.Rows)
                    {
                        var level = row.Cells["AlertLevel"].Value?.ToString();
                        if (level == "警告")
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(255, 59, 48);
                        else if (level == "提醒")
                            row.DefaultCellStyle.ForeColor = Color.FromArgb(255, 149, 0);
                    }
                }

                RefreshChart();
            }
            catch (Exception ex)
            {
                Common.Logger.Error("刷新监控大屏失败", ex, "UI");
            }
        }

        private void RefreshChart()
        {
            if (chartProduction == null) return;
            try
            {
                var data = StatisticsDAL.GetProductionByDate(7);
                if (data == null || data.Count == 0)
                {
                    chartProduction.AxisX.Clear();
                    chartProduction.AxisY.Clear();
                    chartProduction.Series = new SeriesCollection();
                    return;
                }
                var dates = data.Select(d => d.date.ToString("MM/dd")).ToArray();
                var totals = data.Select(d => (double)d.total).ToArray();
                var passes = data.Select(d => (double)d.pass).ToArray();
                var fails = data.Select(d => (double)d.fail).ToArray();
                chartProduction.AxisX.Clear();
                chartProduction.AxisY.Clear();
                chartProduction.Series = new SeriesCollection
                {
                    new StackedColumnSeries
                    {
                        Title = "合格",
                        Values = new ChartValues<double>(passes),
                        StackMode = StackMode.Values,
                        Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(52, 199, 89))
                    },
                    new StackedColumnSeries
                    {
                        Title = "不良",
                        Values = new ChartValues<double>(fails),
                        StackMode = StackMode.Values,
                        Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 59, 48))
                    },
                    new LineSeries
                    {
                        Title = "总产量",
                        Values = new ChartValues<double>(totals),
                        PointGeometry = DefaultGeometries.Circle,
                        PointGeometrySize = 6,
                        Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 122, 255)),
                        StrokeThickness = 2,
                        Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0, 0, 0, 0))
                    }
                };
                chartProduction.AxisX.Add(new Axis { Labels = dates, FontSize = 11 });
                chartProduction.AxisY.Add(new Axis { FontSize = 11, LabelFormatter = value => value.ToString("N0") });
                chartProduction.LegendLocation = LegendLocation.Top;
            }
            catch (Exception ex)
            {
                Common.Logger.Error("刷新监控大屏图表失败", ex, "UI");
            }
        }
    }
}
