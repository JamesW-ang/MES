using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using MESFrame.Communication;

namespace MESFrame.Forms
{
    /// <summary>
    /// OPC UA通信配置界面
    /// </summary>
    public partial class OPCConfigForm : Form
    {
        private TextBox txtServerUrl;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnConnect;
        private Button btnDisconnect;
        private TextBox txtNodeId;
        private Button btnRead;
        private TextBox txtReadResult;
        private OPCHelper? opcHelper;

        public OPCConfigForm()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"初始化OPC配置界面失败: {ex.Message}\n\n详细信息: {ex.StackTrace}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw; // 重新抛出异常
            }
        }

        private void InitializeComponent()
        {
            this.Text = "OPC UA通信配置";
            this.ClientSize = new System.Drawing.Size(750, 550); // 增加窗口宽度
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(750, 550); // 设置最小窗口大小

            int y = 20;
            int leftMargin = 20;
            int labelWidth = 90;

            // 服务器地址
            var lblUrl = new Label { Text = "服务器地址：", Location = new Point(leftMargin, y), Width = labelWidth };
            txtServerUrl = new TextBox { Location = new Point(leftMargin + labelWidth, y - 2), Width = 450, Text = "opc.tcp://localhost:4840", Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            this.Controls.AddRange(new Control[] { lblUrl, txtServerUrl });

            y += 35;
            // 用户名和密码
            var lblUser = new Label { Text = "用户名：", Location = new Point(leftMargin, y), Width = labelWidth };
            txtUsername = new TextBox { Location = new Point(leftMargin + labelWidth, y - 2), Width = 200 };
            var lblPwd = new Label { Text = "密码：", Location = new Point(leftMargin + labelWidth + 220, y), Width = labelWidth };
            txtPassword = new TextBox { Location = new Point(leftMargin + labelWidth + 220 + labelWidth, y - 2), Width = 200, PasswordChar = '*' };
            this.Controls.AddRange(new Control[] { lblUser, txtUsername, lblPwd, txtPassword });

            y += 40;
            // 连接按钮
            btnConnect = new Button { Text = "连接", Location = new Point(leftMargin, y), Width = 100, Height = 35 };
            btnDisconnect = new Button { Text = "断开", Location = new Point(leftMargin + 110, y), Width = 100, Height = 35, Enabled = false };
            btnConnect.Click += async (s, e) => await BtnConnect_Click();
            btnDisconnect.Click += BtnDisconnect_Click;
            this.Controls.AddRange(new Control[] { btnConnect, btnDisconnect });

            y += 50;
            // 节点ID和读取按钮
            var lblNode = new Label { Text = "节点ID：", Location = new Point(leftMargin, y), Width = labelWidth };
            txtNodeId = new TextBox { Location = new Point(leftMargin + labelWidth, y - 2), Width = 450, Text = "ns=2;s=Device1.Temperature", Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            btnRead = new Button { Text = "读取", Location = new Point(leftMargin + labelWidth + 460, y - 2), Width = 80, Height = 26 };
            btnRead.Click += async (s, e) => await BtnRead_Click();
            this.Controls.AddRange(new Control[] { lblNode, txtNodeId, btnRead });

            y += 40;
            // 读取结果
            var lblResult = new Label { Text = "读取结果：", Location = new Point(leftMargin, y) };
            txtReadResult = new TextBox 
            { 
                Location = new Point(leftMargin, y + 25), 
                Multiline = true, 
                ReadOnly = true, 
                ScrollBars = ScrollBars.Both,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom // 自适应宽度和高度
            };
            this.Controls.AddRange(new Control[] { lblResult, txtReadResult });
            
            // 添加Resize事件，动态调整按钮位置
            this.Resize += OPCConfigForm_Resize;
        }
        
        private void OPCConfigForm_Resize(object sender, EventArgs e)
        {
            if (btnConnect != null && btnDisconnect != null)
            {
                // 按钮位置通过Anchor自动调整，这里可以添加其他需要动态调整的控件
            }
        }

        private async Task BtnConnect_Click()
        {
            try
            {
                btnConnect.Enabled = false;
                opcHelper = new OPCHelper();
                string? user = string.IsNullOrEmpty(txtUsername.Text) ? null : txtUsername.Text;
                string? pwd = string.IsNullOrEmpty(txtPassword.Text) ? null : txtPassword.Text;
                bool connected = await opcHelper.ConnectAsync(txtServerUrl.Text, user, pwd);
                if (connected)
                {
                    btnConnect.Enabled = false;
                    btnDisconnect.Enabled = true;
                    MessageBox.Show("连接成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"连接失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnConnect.Enabled = true;
            }
        }

        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            opcHelper?.Disconnect();
            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;
            MessageBox.Show("已断开连接", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task BtnRead_Click()
        {
            if (opcHelper == null || !opcHelper.IsConnected)
            {
                MessageBox.Show("请先连接OPC服务器！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var value = opcHelper.ReadNodeValue(txtNodeId.Text);
                txtReadResult.AppendText($"[{DateTime.Now:HH:mm:ss}] 节点 {txtNodeId.Text}: {value}\r\n");
            }
            catch (Exception ex)
            {
                txtReadResult.AppendText($"[{DateTime.Now:HH:mm:ss}] 读取失败: {ex.Message}\r\n");
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                // 关闭时断开连接
                opcHelper?.Disconnect();
                opcHelper?.Dispose();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"关闭OPC配置窗体时异常: {ex.Message}");
            }
            base.OnFormClosing(e);
        }
    }
}
