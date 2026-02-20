using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LiveCharts;
using LiveCharts.Wpf;
using MESFrame.DAL;
// WinForms 图表控件使用完整命名空间，避免与 Wpf 歧义
using CartesianChart = LiveCharts.WinForms.CartesianChart;
using PieChart = LiveCharts.WinForms.PieChart;

namespace MESFrame.Forms
{
    /// <summary>
    /// 统计图表窗体（果链风格）
    /// </summary>
    public partial class StatisticsChartForm : Form
    {
        private TabControl tabControl;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private Button btnRefresh;
        private CartesianChart chartProductionTrend;
        private CartesianChart chartHourlyProduction;
        private CartesianChart chartEquipmentProduction;
        private PieChart chartProductDistribution;

        public StatisticsChartForm()
        {
            InitializeComponent();
            LoadCharts();
        }

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(0, 122, 255);
            this.Text = "生产统计图表";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.WindowState = FormWindowState.Normal; // 允许用户调整窗口大小和全屏
            this.MinimumSize = new Size(800, 600); // 设置合理的最小尺寸，但不限制最大化

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(12)
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var toolPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Height = 40 };
            var lblStart = new Label { Text = "开始日期：", ForeColor = Color.White, AutoSize = true };
            dtpStart = new DateTimePicker { Width = 150, Value = DateTime.Now.AddDays(-7) };
            var lblEnd = new Label { Text = "结束日期：", ForeColor = Color.White, AutoSize = true };
            dtpEnd = new DateTimePicker { Width = 150, Value = DateTime.Now };
            btnRefresh = new Button { Text = "刷新", Width = 80, Height = 26 };
            btnRefresh.Click += (s, e) => LoadCharts();
            toolPanel.Controls.AddRange(new Control[] { lblStart, dtpStart, lblEnd, dtpEnd, btnRefresh });
            mainLayout.Controls.Add(toolPanel, 0, 0);

            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Microsoft YaHei UI", 10F)
            };

            // 产量趋势图
            var tab1 = new TabPage("产量趋势");
            chartProductionTrend = new CartesianChart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Zoom = ZoomingOptions.Xy,
                Hoverable = true,
                DataTooltip = new DefaultTooltip()
            };
            tab1.Controls.Add(chartProductionTrend);
            tabControl.TabPages.Add(tab1);

            // 小时产量图
            var tab2 = new TabPage("今日小时产量");
            chartHourlyProduction = new CartesianChart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            tab2.Controls.Add(chartHourlyProduction);
            tabControl.TabPages.Add(tab2);

            // 设备产量图
            var tab3 = new TabPage("设备产量");
            chartEquipmentProduction = new CartesianChart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            tab3.Controls.Add(chartEquipmentProduction);
            tabControl.TabPages.Add(tab3);

            // 产品分布图
            var tab4 = new TabPage("产品分布");
            chartProductDistribution = new PieChart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            tab4.Controls.Add(chartProductDistribution);
            tabControl.TabPages.Add(tab4);
            mainLayout.Controls.Add(tabControl, 0, 1);
            this.Controls.Add(mainLayout);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            // 嵌入主界面时随主窗体缩放，立即刷新布局
            if (Width > 0 && Height > 0)
                PerformLayout();
        }

        private void LoadCharts()
        {
            try
            {
                LoadProductionTrend();
                LoadHourlyProduction();
                LoadEquipmentProduction();
                LoadProductDistribution();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载图表失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadProductionTrend()
        {
            // 清空之前的轴和系列
            chartProductionTrend.AxisX.Clear();
            chartProductionTrend.AxisY.Clear();
            
            var data = StatisticsDAL.GetProductionByDate(7);
            if (data == null || data.Count == 0)
            {
                chartProductionTrend.Series = new SeriesCollection();
                return;
            }
            
            var dates = data.Select(d => d.date.ToString("MM/dd")).ToArray();
            var totals = data.Select(d => (double)d.total).ToArray();
            var passes = data.Select(d => (double)d.pass).ToArray();
            var fails = data.Select(d => (double)d.fail).ToArray();

            // 使用堆叠柱状图（StackedColumnSeries）实现堆叠效果，配合折线图显示趋势
            chartProductionTrend.Series = new SeriesCollection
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
                    PointGeometrySize = 8,
                    Stroke = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 122, 255)),
                    StrokeThickness = 3,
                    Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(0, 0, 0, 0))
                }
            };
            
            chartProductionTrend.AxisX.Add(new Axis 
            { 
                Labels = dates, 
                FontSize = 12,
                Separator = new Separator { Step = 1 }
            });
            chartProductionTrend.AxisY.Add(new Axis 
            { 
                FontSize = 12,
                LabelFormatter = value => value.ToString("N0")
            });
            chartProductionTrend.LegendLocation = LegendLocation.Top;
            chartProductionTrend.Zoom = ZoomingOptions.Xy;
        }

        private void LoadHourlyProduction()
        {
            var data = StatisticsDAL.GetTodayProductionByHour();
            var hours = data.Select(d => $"{d.hour:00}:00").ToArray();
            var totals = data.Select(d => (double)d.total).ToArray();
            var passes = data.Select(d => (double)d.pass).ToArray();

            chartHourlyProduction.Series = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "总产量",
                    Values = new ChartValues<double>(totals),
                    Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 122, 255))
                },
                new ColumnSeries
                {
                    Title = "合格",
                    Values = new ChartValues<double>(passes),
                    Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(52, 199, 89))
                }
            };
            chartHourlyProduction.AxisX.Add(new Axis { Labels = hours, FontSize = 10 });
            chartHourlyProduction.AxisY.Add(new Axis { FontSize = 10 });
            chartHourlyProduction.LegendLocation = LegendLocation.Top;
        }

        private void LoadEquipmentProduction()
        {
            var data = StatisticsDAL.GetProductionByEquipment(dtpStart.Value.Date, dtpEnd.Value.Date.AddDays(1));
            var equipmentNames = data.Select(d => d.equipmentName).ToArray();
            var totals = data.Select(d => (double)d.total).ToArray();

            chartEquipmentProduction.Series = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "产量",
                    Values = new ChartValues<double>(totals),
                    Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 149, 0))
                }
            };
            chartEquipmentProduction.AxisX.Add(new Axis { Labels = equipmentNames, FontSize = 9, LabelsRotation = -45 });
            chartEquipmentProduction.AxisY.Add(new Axis { FontSize = 10 });
        }

        private void LoadProductDistribution()
        {
            var data = StatisticsDAL.GetProductionByProduct(dtpStart.Value.Date, dtpEnd.Value.Date.AddDays(1));
            var series = new SeriesCollection();
            foreach (var item in data)
            {
                series.Add(new PieSeries
                {
                    Title = item.productName,
                    Values = new ChartValues<double> { item.total },
                    DataLabels = true,
                    LabelPoint = point => $"{point.Y} ({item.yield:F1}%)"
                });
            }
            chartProductDistribution.Series = series;
            chartProductDistribution.LegendLocation = LegendLocation.Right;
        }
    }
}
