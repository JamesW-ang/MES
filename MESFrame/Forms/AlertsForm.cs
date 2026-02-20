using System;
using System.Windows.Forms;
using MESFrame.BLL;
using MESFrame.Models;

namespace MESFrame.Forms
{
    /// <summary>
    /// 预警提醒：未读/全部预警列表，支持标记已读
    /// </summary>
    public partial class AlertsForm : Form
    {
        private System.Windows.Forms.DataGridView dgvAlerts;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnMarkRead;
        private System.Windows.Forms.RadioButton rbUnread;
        private System.Windows.Forms.RadioButton rbAll;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;

        public AlertsForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.rbUnread = new RadioButton { Text = "未读", Checked = true, AutoSize = true };
            this.rbAll = new RadioButton { Text = "全部", AutoSize = true };
            this.rbUnread.CheckedChanged += (s, e) => LoadAlerts();
            this.rbAll.CheckedChanged += (s, e) => LoadAlerts();
            var lblFrom = new Label { Text = "开始", AutoSize = true };
            this.dtpFrom = new DateTimePicker { Width = 140 };
            var lblTo = new Label { Text = "结束", AutoSize = true };
            this.dtpTo = new DateTimePicker { Width = 140 };
            this.btnRefresh = new Button { Text = "查询", Width = 80, Height = 28 };
            this.btnRefresh.Click += (s, e) => LoadAlerts();
            this.dgvAlerts = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            this.btnMarkRead = new Button { Text = "标记已读", Width = 100, Height = 34 };
            this.btnMarkRead.Click += BtnMarkRead_Click;

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(12)
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            var toolPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Height = 36 };
            toolPanel.Controls.AddRange(new Control[] { rbUnread, rbAll, lblFrom, dtpFrom, lblTo, dtpTo, btnRefresh });
            mainLayout.Controls.Add(toolPanel, 0, 0);
            mainLayout.Controls.Add(dgvAlerts, 0, 1);
            var bottomPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            bottomPanel.Controls.Add(btnMarkRead);
            mainLayout.Controls.Add(bottomPanel, 0, 2);

            this.ClientSize = new System.Drawing.Size(790, 450);
            this.MinimumSize = new System.Drawing.Size(790, 450);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "预警提醒";
            this.Controls.Add(mainLayout);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            dtpFrom.Value = DateTime.Now.AddDays(-7);
            dtpTo.Value = DateTime.Now;
            LoadAlerts();
        }

        private void LoadAlerts()
        {
            if (rbUnread.Checked)
            {
                var list = AlertBLL.GetUnreadAlerts(100);
                dgvAlerts.DataSource = list;
            }
            else
            {
                var list = AlertBLL.GetAllAlerts(dtpFrom.Value.Date, dtpTo.Value.Date.AddDays(1), 200);
                dgvAlerts.DataSource = list;
            }
            if (dgvAlerts.Columns.Count > 0)
            {
                dgvAlerts.Columns["Id"].Visible = false;
                if (dgvAlerts.Columns.Contains("RuleCode")) dgvAlerts.Columns["RuleCode"].HeaderText = "规则";
                if (dgvAlerts.Columns.Contains("AlertLevel")) dgvAlerts.Columns["AlertLevel"].HeaderText = "级别";
                if (dgvAlerts.Columns.Contains("Title")) dgvAlerts.Columns["Title"].HeaderText = "标题";
                if (dgvAlerts.Columns.Contains("Content")) dgvAlerts.Columns["Content"].HeaderText = "内容";
                if (dgvAlerts.Columns.Contains("CreateTime")) dgvAlerts.Columns["CreateTime"].HeaderText = "时间";
                if (dgvAlerts.Columns.Contains("IsRead")) dgvAlerts.Columns["IsRead"].HeaderText = "已读";
            }
        }

        private void BtnMarkRead_Click(object sender, EventArgs e)
        {
            if (dgvAlerts.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选择要标记的预警。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var row = dgvAlerts.SelectedRows[0];
            if (row.DataBoundItem is Alert a)
            {
                AlertBLL.MarkRead(a.Id);
                LoadAlerts();
                MessageBox.Show("已标记为已读。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
