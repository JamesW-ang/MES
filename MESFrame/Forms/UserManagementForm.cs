using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MESFrame.BLL;
using MESFrame.Models;

namespace MESFrame.Forms
{
    /// <summary>
    /// 用户管理：新增用户、删除用户、更改密码、用户等级
    /// </summary>
    public partial class UserManagementForm : Form
    {
        private DataGridView dgvUsers;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnChangePassword;
        private ComboBox cboRole;
        private Button btnSetRole;
        private Button btnRefresh;

        public UserManagementForm()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void InitializeComponent()
        {
            this.dgvUsers = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 36,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };
            dgvUsers.RowTemplate.Height = 28;

            this.btnAdd = new Button { Text = "新增用户", Size = new Size(100, 34) };
            this.btnDelete = new Button { Text = "删除用户", Size = new Size(100, 34) };
            this.btnChangePassword = new Button { Text = "更改密码", Size = new Size(100, 34) };
            this.cboRole = new ComboBox { Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            this.cboRole.Items.AddRange(new object[] { "管理员", "操作员" });
            this.cboRole.SelectedIndex = 0;
            this.btnSetRole = new Button { Text = "设置等级", Size = new Size(90, 34) };
            this.btnRefresh = new Button { Text = "刷新", Size = new Size(80, 34) };

            btnAdd.Click += BtnAdd_Click;
            btnDelete.Click += BtnDelete_Click;
            btnChangePassword.Click += BtnChangePassword_Click;
            btnSetRole.Click += BtnSetRole_Click;
            btnRefresh.Click += (s, e) => LoadUsers();

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(12)
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            mainLayout.Controls.Add(dgvUsers, 0, 0);
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            flow.Controls.Add(btnAdd);
            flow.Controls.Add(btnDelete);
            flow.Controls.Add(btnChangePassword);
            flow.Controls.Add(new Label { Text = " 用户等级：", AutoSize = true });
            flow.Controls.Add(cboRole);
            flow.Controls.Add(btnSetRole);
            flow.Controls.Add(btnRefresh);
            mainLayout.Controls.Add(flow, 0, 1);

            this.Text = "用户管理";
            this.Controls.Add(mainLayout);
        }

        private void LoadUsers()
        {
            var list = UserBLL.GetAllUsers();
            dgvUsers.DataSource = list.Select(u => new
            {
                u.Id,
                用户名 = u.Username,
                用户等级 = u.Role,
                创建时间 = u.CreateTime.ToString("yyyy-MM-dd HH:mm"),
                最后登录 = u.LastLoginTime?.ToString("yyyy-MM-dd HH:mm") ?? "-",
                状态 = u.IsActive ? "正常" : "停用"
            }).ToList();
            if (dgvUsers.Columns.Count > 0)
                dgvUsers.Columns["Id"].Visible = false;
        }

        private User? GetSelectedUser()
        {
            if (dgvUsers.SelectedRows.Count == 0) return null;
            var id = (int)dgvUsers.SelectedRows[0].Cells["Id"].Value;
            return UserBLL.GetAllUsers().FirstOrDefault(u => u.Id == id);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var f = new Form
            {
                Text = "新增用户",
                Size = new Size(360, 200),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog
            };
            var lblName = new Label { Text = "用户名：", Location = new Point(20, 24) };
            var txtName = new TextBox { Location = new Point(100, 20), Width = 220 };
            var lblPwd = new Label { Text = "密码：", Location = new Point(20, 58) };
            var txtPwd = new TextBox { Location = new Point(100, 54), Width = 220, UseSystemPasswordChar = true };
            var lblRole = new Label { Text = "用户等级：", Location = new Point(20, 92) };
            var cbo = new ComboBox { Location = new Point(100, 88), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cbo.Items.AddRange(new object[] { "管理员", "操作员" });
            cbo.SelectedIndex = 0;
            var btnOk = new Button { Text = "确定", Location = new Point(140, 130), Size = new Size(80, 28) };
            var btnCancel = new Button { Text = "取消", Location = new Point(230, 130), Size = new Size(80, 28) };
            btnOk.Click += (_, _) =>
            {
                if (UserBLL.AddUser(txtName.Text, txtPwd.Text, cbo.Text, out string err))
                {
                    MessageBox.Show("新增成功。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                    f.DialogResult = DialogResult.OK;
                    f.Close();
                }
                else
                    MessageBox.Show(err, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
            btnCancel.Click += (_, _) => f.Close();
            f.Controls.AddRange(new Control[] { lblName, txtName, lblPwd, txtPwd, lblRole, cbo, btnOk, btnCancel });
            f.ShowDialog();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            var u = GetSelectedUser();
            if (u == null) { MessageBox.Show("请先选择要删除的用户。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show($"确定要删除用户“{u.Username}”吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (UserBLL.DeleteUser(u.Id, out string err))
            {
                MessageBox.Show("删除成功。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            else
                MessageBox.Show(err, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnChangePassword_Click(object? sender, EventArgs e)
        {
            var u = GetSelectedUser();
            if (u == null) { MessageBox.Show("请先选择要修改密码的用户。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            using var f = new Form
            {
                Text = "更改密码 - " + u.Username,
                Size = new Size(360, 160),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog
            };
            var lblNew = new Label { Text = "新密码：", Location = new Point(20, 28) };
            var txtNew = new TextBox { Location = new Point(100, 24), Width = 220, UseSystemPasswordChar = true };
            var btnOk = new Button { Text = "确定", Location = new Point(140, 70), Size = new Size(80, 28) };
            var btnCancel = new Button { Text = "取消", Location = new Point(230, 70), Size = new Size(80, 28) };
            btnOk.Click += (_, _) =>
            {
                if (UserBLL.UpdatePassword(u.Id, txtNew.Text, out string err))
                {
                    MessageBox.Show("密码已修改。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    f.DialogResult = DialogResult.OK;
                    f.Close();
                }
                else
                    MessageBox.Show(err, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
            btnCancel.Click += (_, _) => f.Close();
            f.Controls.AddRange(new Control[] { lblNew, txtNew, btnOk, btnCancel });
            f.ShowDialog();
        }

        private void BtnSetRole_Click(object? sender, EventArgs e)
        {
            var u = GetSelectedUser();
            if (u == null) { MessageBox.Show("请先选择要设置等级的用户。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            string role = cboRole.SelectedItem?.ToString() ?? "操作员";
            if (UserBLL.UpdateRole(u.Id, role, out string err))
            {
                MessageBox.Show("用户等级已更新。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUsers();
            }
            else
                MessageBox.Show(err, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
