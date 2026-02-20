using System;
using System.Drawing;
using System.Windows.Forms;
using MESFrame.BLL;

namespace MESFrame.Forms
{
    /// <summary>
    /// 生产看板：生产信息、良率、关键指标
    /// </summary>
    public partial class DashboardForm : Form
    {
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTodayOutput;
        private System.Windows.Forms.Label lblTodayYield;
        private System.Windows.Forms.Label lblRunningEq;
        private System.Windows.Forms.Label lblIdleEq;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Timer refreshTimer;

        public DashboardForm()
        {
            InitializeComponent();
            refreshTimer = new System.Windows.Forms.Timer { Interval = 30000 };
            refreshTimer.Tick += (s, e) => RefreshData();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label { Text = "生产看板", Font = new Font("微软雅黑", 18F), Location = new Point(20, 15), AutoSize = true };
            this.Controls.Add(this.lblTitle);

            int y = 60;
            int cardW = 180;
            int cardH = 70;
            int gap = 20;

            var lbl1 = new Label { Text = "当日产量", Location = new Point(20, y), Font = new Font("微软雅黑", 10F) };
            this.lblTodayOutput = new Label { Text = "0", Location = new Point(20, y + 22), Font = new Font("微软雅黑", 20F), ForeColor = Color.DarkBlue };
            this.Controls.Add(lbl1);
            this.Controls.Add(this.lblTodayOutput);

            var lbl2 = new Label { Text = "当日良率", Location = new Point(20 + cardW + gap, y), Font = new Font("微软雅黑", 10F) };
            this.lblTodayYield = new Label { Text = "0%", Location = new Point(20 + cardW + gap, y + 22), Font = new Font("微软雅黑", 20F), ForeColor = Color.Green };
            this.Controls.Add(lbl2);
            this.Controls.Add(this.lblTodayYield);

            var lbl3 = new Label { Text = "运行中设备", Location = new Point(20 + (cardW + gap) * 2, y), Font = new Font("微软雅黑", 10F) };
            this.lblRunningEq = new Label { Text = "0", Location = new Point(20 + (cardW + gap) * 2, y + 22), Font = new Font("微软雅黑", 20F), ForeColor = Color.Orange };
            this.Controls.Add(lbl3);
            this.Controls.Add(this.lblRunningEq);

            var lbl4 = new Label { Text = "空闲设备", Location = new Point(20 + (cardW + gap) * 3, y), Font = new Font("微软雅黑", 10F) };
            this.lblIdleEq = new Label { Text = "0", Location = new Point(20 + (cardW + gap) * 3, y + 22), Font = new Font("微软雅黑", 20F), ForeColor = Color.Gray };
            this.Controls.Add(lbl4);
            this.Controls.Add(this.lblIdleEq);

            y += cardH + 25;

            var lblGrid = new Label { Text = "订单进度", Location = new Point(20, y), Font = new Font("微软雅黑", 11F) };
            this.Controls.Add(lblGrid);
            y += 28;

            this.dgvOrders = new DataGridView
            {
                Location = new Point(20, y),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                BackgroundColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            this.Controls.Add(this.dgvOrders);

            this.btnRefresh = new Button { Text = "刷新", Location = new Point(20, y + 330), Width = 90, Height = 32, Anchor = AnchorStyles.Left | AnchorStyles.Bottom };
            this.btnRefresh.Click += (s, e) => RefreshData();
            this.Controls.Add(this.btnRefresh);

            var chkAuto = new CheckBox { Text = "30秒自动刷新", Location = new Point(120, y + 334), AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Bottom };
            chkAuto.CheckedChanged += (s, e) => { refreshTimer.Enabled = chkAuto.Checked; };
            this.Controls.Add(chkAuto);

            // 允许最大化/还原，并给出最小尺寸避免卡片重叠
            this.ClientSize = new Size(980, 520);
            this.MinimumSize = new Size(980, 520);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "生产看板";
            
            // 添加Resize事件，动态调整控件位置
            this.Resize += DashboardForm_Resize;
        }
        
        private void DashboardForm_Resize(object sender, EventArgs e)
        {
            if (btnRefresh != null)
            {
                int bottomMargin = 20;
                btnRefresh.Top = this.ClientSize.Height - btnRefresh.Height - bottomMargin;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RefreshData();
        }

        private void RefreshData()
        {
            var (todayOutput, todayYield, runningEq, idleEq, orders) = DashboardBLL.GetKeyIndicators();
            lblTodayOutput.Text = todayOutput;
            lblTodayYield.Text = todayYield;
            lblRunningEq.Text = runningEq;
            lblIdleEq.Text = idleEq;

            dgvOrders.DataSource = null;
            dgvOrders.Columns.Clear();
            dgvOrders.DataSource = orders;
            if (dgvOrders.Columns.Count > 0)
            {
                dgvOrders.Columns["OrderNo"].HeaderText = "订单号";
                dgvOrders.Columns["ProductName"].HeaderText = "产品名称";
                dgvOrders.Columns["PlanQty"].HeaderText = "计划数量";
                dgvOrders.Columns["DoneQty"].HeaderText = "完成数量";
                dgvOrders.Columns["Status"].HeaderText = "状态";
            }
        }
    }
}
