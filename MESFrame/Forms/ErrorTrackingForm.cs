using System;
using System.Linq;
using System.Windows.Forms;
using MESFrame.BLL;
using MESFrame.Models;

namespace MESFrame.Forms
{
    /// <summary>
    /// 错误追踪分析界面
    /// </summary>
    public partial class ErrorTrackingForm : Form
    {
        private System.Windows.Forms.DataGridView dgvErrors;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.ComboBox cmbLevel;
        private System.Windows.Forms.ComboBox cmbModule;
        private System.Windows.Forms.CheckBox chkUnresolvedOnly;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnMarkResolved;
        private System.Windows.Forms.Button btnViewDetail;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabList;
        private System.Windows.Forms.TabPage tabDetail;
        private System.Windows.Forms.TextBox txtDetail;

        public ErrorTrackingForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.tabControl = new TabControl { Dock = DockStyle.Fill };
            this.tabList = new TabPage { Text = "错误列表" };
            this.tabDetail = new TabPage { Text = "详细信息" };
            this.tabControl.TabPages.Add(this.tabList);
            this.tabControl.TabPages.Add(this.tabDetail);

            int y = 15;
            var lblFrom = new Label { Text = "开始时间：", Location = new System.Drawing.Point(20, y) };
            this.dtpFrom = new DateTimePicker { Location = new System.Drawing.Point(100, y - 2), Width = 150 };
            var lblTo = new Label { Text = "结束时间：", Location = new System.Drawing.Point(270, y) };
            this.dtpTo = new DateTimePicker { Location = new System.Drawing.Point(350, y - 2), Width = 150 };
            var lblLevel = new Label { Text = "级别：", Location = new System.Drawing.Point(520, y) };
            this.cmbLevel = new ComboBox { Location = new System.Drawing.Point(570, y - 2), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cmbLevel.Items.AddRange(new[] { "全部", "Debug", "Info", "Warning", "Error", "Fatal" });
            this.cmbLevel.SelectedIndex = 0;
            var lblModule = new Label { Text = "模块：", Location = new System.Drawing.Point(690, y) };
            this.cmbModule = new ComboBox { Location = new System.Drawing.Point(740, y - 2), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cmbModule.Items.AddRange(new[] { "全部", "Communication", "DataCollection", "Database", "Business", "UI", "System" });
            this.cmbModule.SelectedIndex = 0;
            this.chkUnresolvedOnly = new CheckBox { Text = "仅未解决", Location = new System.Drawing.Point(880, y), AutoSize = true };
            this.btnQuery = new Button { Text = "查询", Location = new System.Drawing.Point(1000, y - 2), Width = 70, Height = 26 };
            this.btnQuery.Click += (s, e) => LoadErrors();
            this.btnRefresh = new Button { Text = "刷新", Location = new System.Drawing.Point(1080, y - 2), Width = 70, Height = 26 };
            this.btnRefresh.Click += (s, e) => LoadErrors();
            this.tabList.Controls.AddRange(new Control[] { lblFrom, dtpFrom, lblTo, dtpTo, lblLevel, cmbLevel, lblModule, cmbModule, chkUnresolvedOnly, btnQuery, btnRefresh });

            y += 35;
            this.lblStats = new Label { Text = "统计：", Location = new System.Drawing.Point(20, y), AutoSize = true };
            this.tabList.Controls.Add(lblStats);

            y += 25;
            this.dgvErrors = new DataGridView
            {
                Location = new System.Drawing.Point(20, y),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            this.dgvErrors.SelectionChanged += (s, e) => ShowDetail();
            this.tabList.Controls.Add(dgvErrors);

            y += 420;
            this.btnMarkResolved = new Button { Text = "标记已解决", Location = new System.Drawing.Point(20, y), Width = 100, Height = 32, Anchor = AnchorStyles.Left | AnchorStyles.Bottom };
            this.btnMarkResolved.Click += BtnMarkResolved_Click;
            this.btnViewDetail = new Button { Text = "查看详情", Location = new System.Drawing.Point(130, y), Width = 100, Height = 32, Anchor = AnchorStyles.Left | AnchorStyles.Bottom };
            this.btnViewDetail.Click += (s, e) => tabControl.SelectedTab = tabDetail;
            this.tabList.Controls.AddRange(new Control[] { btnMarkResolved, btnViewDetail });

            this.txtDetail = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                Font = new System.Drawing.Font("Consolas", 9F)
            };
            this.tabDetail.Controls.Add(txtDetail);

            this.ClientSize = new System.Drawing.Size(1200, 550);
            this.MinimumSize = new System.Drawing.Size(1000, 500);
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "错误追踪分析";
            this.Controls.Add(tabControl);
            
            // 添加Resize事件，动态调整按钮位置
            this.Resize += ErrorTrackingForm_Resize;
        }
        
        private void ErrorTrackingForm_Resize(object sender, EventArgs e)
        {
            if (btnMarkResolved != null && btnViewDetail != null && tabList != null)
            {
                int bottomMargin = 20;
                int buttonY = tabList.ClientSize.Height - btnMarkResolved.Height - bottomMargin;
                btnMarkResolved.Top = buttonY;
                btnViewDetail.Top = buttonY;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            dtpFrom.Value = DateTime.Now.AddDays(-7);
            dtpTo.Value = DateTime.Now;
            LoadErrors();
        }

        private void LoadErrors()
        {
            try
            {
                string? level = cmbLevel.SelectedIndex > 0 ? cmbLevel.SelectedItem.ToString() : null;
                string? module = cmbModule.SelectedIndex > 0 ? cmbModule.SelectedItem.ToString() : null;
                var errors = ErrorLogBLL.GetErrorLogs(dtpFrom.Value.Date, dtpTo.Value.Date.AddDays(1), level, module, chkUnresolvedOnly.Checked, 500);
                dgvErrors.DataSource = errors;
                if (dgvErrors.Columns.Count > 0)
                {
                    dgvErrors.Columns["Id"].Visible = false;
                    dgvErrors.Columns["StackTrace"].Visible = false;
                    if (dgvErrors.Columns.Contains("Level")) dgvErrors.Columns["Level"].HeaderText = "级别";
                    if (dgvErrors.Columns.Contains("Module")) dgvErrors.Columns["Module"].HeaderText = "模块";
                    if (dgvErrors.Columns.Contains("Message")) dgvErrors.Columns["Message"].HeaderText = "消息";
                    if (dgvErrors.Columns.Contains("ExceptionType")) dgvErrors.Columns["ExceptionType"].HeaderText = "异常类型";
                    if (dgvErrors.Columns.Contains("ExceptionMessage")) dgvErrors.Columns["ExceptionMessage"].HeaderText = "异常消息";
                    if (dgvErrors.Columns.Contains("UserName")) dgvErrors.Columns["UserName"].HeaderText = "用户";
                    if (dgvErrors.Columns.Contains("EquipmentCode")) dgvErrors.Columns["EquipmentCode"].HeaderText = "设备";
                    if (dgvErrors.Columns.Contains("OrderNo")) dgvErrors.Columns["OrderNo"].HeaderText = "订单";
                    if (dgvErrors.Columns.Contains("CreateTime")) dgvErrors.Columns["CreateTime"].HeaderText = "时间";
                    if (dgvErrors.Columns.Contains("IsResolved")) dgvErrors.Columns["IsResolved"].HeaderText = "已解决";
                }

                var stats = ErrorLogBLL.GetErrorStatistics(dtpFrom.Value.Date, dtpTo.Value.Date.AddDays(1));
                int total = errors.Count;
                int unresolved = errors.Count(e => !e.IsResolved);
                lblStats.Text = $"统计：总计 {total} 条，未解决 {unresolved} 条 | " +
                    string.Join(", ", stats.Select(kv => $"{kv.Key}: {kv.Value}"));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载错误日志失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowDetail()
        {
            if (dgvErrors.SelectedRows.Count == 0) return;
            if (dgvErrors.SelectedRows[0].DataBoundItem is ErrorLog log)
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine($"ID: {log.Id}");
                sb.AppendLine($"级别: {log.Level}");
                sb.AppendLine($"模块: {log.Module}");
                sb.AppendLine($"时间: {log.CreateTime:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine($"用户: {log.UserName ?? "N/A"}");
                sb.AppendLine($"设备: {log.EquipmentCode ?? "N/A"}");
                sb.AppendLine($"订单: {log.OrderNo ?? "N/A"}");
                sb.AppendLine($"已解决: {(log.IsResolved ? "是" : "否")}");
                if (!string.IsNullOrEmpty(log.ResolveNote))
                    sb.AppendLine($"解决备注: {log.ResolveNote}");
                sb.AppendLine();
                sb.AppendLine("消息:");
                sb.AppendLine(log.Message);
                sb.AppendLine();
                if (!string.IsNullOrEmpty(log.ExceptionType))
                {
                    sb.AppendLine($"异常类型: {log.ExceptionType}");
                    sb.AppendLine($"异常消息: {log.ExceptionMessage ?? ""}");
                    sb.AppendLine();
                }
                if (!string.IsNullOrEmpty(log.StackTrace))
                {
                    sb.AppendLine("堆栈跟踪:");
                    sb.AppendLine(log.StackTrace);
                }
                txtDetail.Text = sb.ToString();
            }
        }

        private void BtnMarkResolved_Click(object sender, EventArgs e)
        {
            if (dgvErrors.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选择要标记的错误记录。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dgvErrors.SelectedRows[0].DataBoundItem is ErrorLog log)
            {
                using (var form = new InputDialogForm("标记已解决", "请输入解决备注（可选）：", ""))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        ErrorLogBLL.MarkResolved(log.Id, string.IsNullOrEmpty(form.InputText) ? null : form.InputText);
                        LoadErrors();
                        MessageBox.Show("已标记为已解决。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
    }
}
