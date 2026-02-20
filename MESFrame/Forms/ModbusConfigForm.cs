using System;
using System.Windows.Forms;
using MESFrame.Communication;

namespace MESFrame.Forms
{
    /// <summary>
    /// Modbus通信配置界面
    /// </summary>
    public partial class ModbusConfigForm : Form
    {
        private RadioButton rbRTU;
        private RadioButton rbTCP;
        private ComboBox cmbPort;
        private NumericUpDown numBaudRate;
        private TextBox txtIP;
        private NumericUpDown numPort;
        private Button btnConnect;
        private Button btnDisconnect;
        private TextBox txtReadResult;
        private ModbusHelper? modbusHelper;

        public ModbusConfigForm()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"初始化Modbus配置界面失败: {ex.Message}\n\n详细信息: {ex.StackTrace}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw; // 重新抛出异常，让调用者知道初始化失败
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Modbus通信配置";
            this.ClientSize = new System.Drawing.Size(700, 550); // 增加窗口宽度，确保控件完整显示
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(700, 550); // 设置最小窗口大小

            int y = 20;
            int leftMargin = 20;
            int labelWidth = 70;
            int controlSpacing = 20;
            
            // 协议选择
            rbRTU = new RadioButton { Text = "Modbus RTU（串口）", Location = new Point(leftMargin, y), Checked = true };
            rbTCP = new RadioButton { Text = "Modbus TCP（网络）", Location = new Point(200, y) };
            rbRTU.CheckedChanged += (s, e) => UpdateUI();
            rbTCP.CheckedChanged += (s, e) => UpdateUI();
            this.Controls.AddRange(new Control[] { rbRTU, rbTCP });

            y += 40;
            // RTU配置行
            var lblPort = new Label { Text = "串口：", Location = new Point(leftMargin, y), Width = labelWidth };
            cmbPort = new ComboBox { Location = new Point(leftMargin + labelWidth, y - 2), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            
            // 安全获取串口列表（带异常处理）
            try
            {
                var ports = SerialPortHelper.GetAvailablePorts();
                if (ports != null && ports.Length > 0)
                {
                    cmbPort.Items.AddRange(ports);
                    cmbPort.SelectedIndex = 0;
                }
                else
                {
                    cmbPort.Items.Add("（无可用串口）");
                    cmbPort.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                cmbPort.Items.Add("（获取串口失败）");
                cmbPort.Enabled = false;
                System.Diagnostics.Debug.WriteLine($"获取串口列表异常: {ex.Message}");
            }
            
            // 波特率：调整位置，确保有足够空间显示NumericUpDown的上下箭头
            var lblBaud = new Label { Text = "波特率：", Location = new Point(leftMargin + labelWidth + 150 + controlSpacing, y), Width = labelWidth };
            numBaudRate = new NumericUpDown 
            { 
                Location = new Point(leftMargin + labelWidth + 150 + controlSpacing + labelWidth, y - 2), 
                Width = 120, // 增加宽度，确保上下箭头完整显示
                Minimum = 9600, 
                Maximum = 115200, 
                Value = 9600 
            };
            this.Controls.AddRange(new Control[] { lblPort, cmbPort, lblBaud, numBaudRate });

            // TCP配置行
            y += 35;
            var lblIP = new Label { Text = "IP地址：", Location = new Point(leftMargin, y), Width = labelWidth };
            txtIP = new TextBox { Location = new Point(leftMargin + labelWidth, y - 2), Width = 150, Text = "192.168.1.100" };
            var lblTCPPort = new Label { Text = "端口：", Location = new Point(leftMargin + labelWidth + 150 + controlSpacing, y), Width = labelWidth };
            numPort = new NumericUpDown 
            { 
                Location = new Point(leftMargin + labelWidth + 150 + controlSpacing + labelWidth, y - 2), 
                Width = 120, // 增加宽度，确保上下箭头完整显示
                Minimum = 1, 
                Maximum = 65535, 
                Value = 502 
            };
            this.Controls.AddRange(new Control[] { lblIP, txtIP, lblTCPPort, numPort });

            y += 50;
            btnConnect = new Button { Text = "连接", Location = new Point(leftMargin, y), Width = 100, Height = 35 };
            btnDisconnect = new Button { Text = "断开", Location = new Point(leftMargin + 110, y), Width = 100, Height = 35, Enabled = false };
            btnConnect.Click += BtnConnect_Click;
            btnDisconnect.Click += BtnDisconnect_Click;
            this.Controls.AddRange(new Control[] { btnConnect, btnDisconnect });

            y += 50;
            var lblRead = new Label { Text = "读取结果：", Location = new Point(leftMargin, y) };
            var btnRead = new Button { Text = "读取保持寄存器", Location = new Point(leftMargin + 100, y - 2), Width = 140, Height = 26 };
            btnRead.Click += BtnRead_Click;
            this.Controls.AddRange(new Control[] { lblRead, btnRead });
            
            // 读取结果文本框：自适应窗口宽度和高度
            txtReadResult = new TextBox 
            { 
                Location = new Point(leftMargin, y + 25), 
                Multiline = true, 
                ReadOnly = true, 
                ScrollBars = ScrollBars.Both,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom // 自适应宽度和高度
            };
            this.Controls.Add(txtReadResult);

            UpdateUI();
            
            // 添加Resize事件，动态调整按钮位置
            this.Resize += ModbusConfigForm_Resize;
        }
        
        private void ModbusConfigForm_Resize(object sender, EventArgs e)
        {
            if (btnConnect != null && btnDisconnect != null)
            {
                // 按钮位置通过Anchor自动调整，这里可以添加其他需要动态调整的控件
            }
        }

        private void UpdateUI()
        {
            try
            {
                bool isRTU = rbRTU.Checked;
                if (cmbPort != null) cmbPort.Enabled = isRTU;
                if (numBaudRate != null) numBaudRate.Enabled = isRTU;
                if (txtIP != null) txtIP.Enabled = !isRTU;
                if (numPort != null) numPort.Enabled = !isRTU;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UpdateUI异常: {ex.Message}");
            }
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                modbusHelper = new ModbusHelper();
                if (rbRTU.Checked)
                {
                    if (cmbPort.SelectedItem == null || cmbPort.SelectedItem.ToString().Contains("（"))
                    {
                        MessageBox.Show("请选择有效的串口！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    modbusHelper.ConnectRTU(cmbPort.SelectedItem.ToString(), (int)numBaudRate.Value);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(txtIP.Text))
                    {
                        MessageBox.Show("请输入IP地址！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    modbusHelper.ConnectTCP(txtIP.Text, (int)numPort.Value);
                }
                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
                txtReadResult.AppendText($"[{DateTime.Now:HH:mm:ss}] 连接成功\r\n");
                MessageBox.Show("连接成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                txtReadResult.AppendText($"[{DateTime.Now:HH:mm:ss}] 连接失败: {ex.Message}\r\n");
                MessageBox.Show($"连接失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            modbusHelper?.Disconnect();
            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;
            MessageBox.Show("已断开连接", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnRead_Click(object sender, EventArgs e)
        {
            if (modbusHelper == null || !modbusHelper.IsConnected)
            {
                MessageBox.Show("请先连接设备！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var values = modbusHelper.ReadHoldingRegisters(1, 0, 10);
                txtReadResult.AppendText($"[{DateTime.Now:HH:mm:ss}] 读取成功: {string.Join(", ", values)}\r\n");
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
                modbusHelper?.Disconnect();
                modbusHelper?.Dispose();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"关闭Modbus配置窗体时异常: {ex.Message}");
            }
            base.OnFormClosing(e);
        }
    }
}
