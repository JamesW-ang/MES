using System;
using System.Linq;
using System.Windows.Forms;
using MESFrame.BLL;
using MESFrame.Communication;
using MESFrame.Models;
using MESFrame.Common;

namespace MESFrame.Forms
{
    public partial class DataCollectionForm : Form
    {
        private string _currentOperator;
        private SerialPortHelper _serialPortHelper;
        private readonly System.Text.StringBuilder _receiveBuffer = new System.Text.StringBuilder();
        private System.Windows.Forms.ComboBox cmbEquipment;
        private System.Windows.Forms.ComboBox cmbOrder;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Button btnRecord;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.TextBox txtParameters;
        private System.Windows.Forms.TextBox txtReceivedData;
        private System.Windows.Forms.Label lblEquipment;
        private System.Windows.Forms.Label lblOrder;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblParameters;
        private System.Windows.Forms.Label lblStatus;

        public DataCollectionForm(string currentOperator)
        {
            try
            {
                _currentOperator = currentOperator;
                _serialPortHelper = new SerialPortHelper();
                _serialPortHelper.DataReceived += SerialPortHelper_DataReceived;
                InitializeComponent();
                
                // 安全加载数据（带异常处理）
                try
                {
                    LoadEquipment();
                }
                catch (Exception ex)
                {
                    Logger.Error("加载设备列表失败", ex, "DataCollection");
                    MessageBox.Show($"加载设备列表失败: {ex.Message}", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                
                try
                {
                    LoadOrders();
                }
                catch (Exception ex)
                {
                    Logger.Error("加载订单列表失败", ex, "DataCollection");
                    MessageBox.Show($"加载订单列表失败: {ex.Message}", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Logger.Fatal("初始化数据采集界面失败", ex, "DataCollection");
                MessageBox.Show($"初始化数据采集界面失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw; // 重新抛出异常
            }
        }

        private void InitializeComponent()
        {
            this.cmbEquipment = new System.Windows.Forms.ComboBox();
            this.cmbOrder = new System.Windows.Forms.ComboBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.btnRecord = new System.Windows.Forms.Button();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.txtParameters = new System.Windows.Forms.TextBox();
            this.txtReceivedData = new System.Windows.Forms.TextBox();
            this.lblEquipment = new System.Windows.Forms.Label();
            this.lblOrder = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblParameters = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();

            int yPos = 20;
            int labelWidth = 100;
            int controlWidth = 280; // 增加控件宽度，确保NumericUpDown完整显示
            int leftMargin = 20;

            // Equipment
            this.lblEquipment = new Label { Text = "选择设备：", Location = new System.Drawing.Point(leftMargin, yPos), Width = labelWidth };
            this.cmbEquipment = new ComboBox
            {
                Location = new System.Drawing.Point(leftMargin + labelWidth, yPos),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(this.lblEquipment);
            this.Controls.Add(this.cmbEquipment);
            yPos += 35;

            // Order
            this.lblOrder = new Label { Text = "选择订单：", Location = new System.Drawing.Point(leftMargin, yPos), Width = labelWidth };
            this.cmbOrder = new ComboBox
            {
                Location = new System.Drawing.Point(leftMargin + labelWidth, yPos),
                Width = controlWidth,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(this.lblOrder);
            this.Controls.Add(this.cmbOrder);
            yPos += 35;

            // Quantity - NumericUpDown需要额外空间显示上下箭头
            this.lblQuantity = new Label { Text = "生产数量：", Location = new System.Drawing.Point(leftMargin, yPos), Width = labelWidth };
            this.numQuantity = new NumericUpDown 
            { 
                Location = new System.Drawing.Point(leftMargin + labelWidth, yPos), 
                Width = 150, // NumericUpDown不需要太宽，但要有足够空间显示箭头
                Minimum = 1, 
                Maximum = 9999, 
                Value = 1 
            };
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.numQuantity);
            yPos += 35;

            // Parameters
            this.lblParameters = new Label { Text = "参数：", Location = new System.Drawing.Point(leftMargin, yPos), Width = labelWidth };
            this.txtParameters = new TextBox 
            { 
                Location = new System.Drawing.Point(leftMargin + labelWidth, yPos), 
                Multiline = true, 
                Height = 60,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            this.Controls.Add(this.lblParameters);
            this.Controls.Add(this.txtParameters);
            yPos += 80;

            // Connect/Disconnect buttons
            this.btnConnect = new Button { Text = "连接设备", Location = new System.Drawing.Point(leftMargin + labelWidth, yPos), Width = 110, Height = 35 };
            this.btnDisconnect = new Button { Text = "断开连接", Location = new System.Drawing.Point(leftMargin + labelWidth + 120, yPos), Width = 110, Height = 35, Enabled = false };
            this.btnConnect.Click += new EventHandler(this.btnConnect_Click);
            this.btnDisconnect.Click += new EventHandler(this.btnDisconnect_Click);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.btnDisconnect);
            this.btnConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnDisconnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            yPos += 50;

            // Status
            this.lblStatus = new Label { Text = "状态：未连接", Location = new System.Drawing.Point(leftMargin, yPos), Width = controlWidth + labelWidth, ForeColor = System.Drawing.Color.Red };
            this.Controls.Add(this.lblStatus);
            yPos += 30;

            // Received Data - 自适应宽度和高度
            var lblReceived = new Label { Text = "接收数据：", Location = new System.Drawing.Point(leftMargin, yPos), Width = labelWidth };
            this.txtReceivedData = new TextBox 
            { 
                Location = new System.Drawing.Point(leftMargin, yPos + 25), 
                Multiline = true, 
                ReadOnly = true, 
                ScrollBars = ScrollBars.Vertical,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom // 自适应宽度和高度
            };
            this.Controls.Add(lblReceived);
            this.Controls.Add(this.txtReceivedData);
            yPos += 200;

            // Record button
            this.btnRecord = new Button { Text = "记录生产数据", Location = new System.Drawing.Point(leftMargin + labelWidth, yPos), Width = 150, Height = 40 };
            this.btnRecord.Click += new EventHandler(this.btnRecord_Click);
            this.Controls.Add(this.btnRecord);
            this.btnRecord.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, yPos + 80); // 增加窗口宽度
            this.MinimumSize = new Size(600, yPos + 80); // 设置最小窗口大小
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "设备数据采集";
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);
            
            // 添加Resize事件，动态调整按钮位置
            this.Resize += DataCollectionForm_Resize;
        }
        
        private void DataCollectionForm_Resize(object sender, EventArgs e)
        {
            if (btnRecord != null)
            {
                int bottomMargin = 20;
                btnRecord.Top = this.ClientSize.Height - btnRecord.Height - bottomMargin;
            }
        }

        private void LoadEquipment()
        {
            try
            {
                var equipmentList = EquipmentBLL.GetAllEquipment();
                if (equipmentList == null || equipmentList.Count == 0)
                {
                    cmbEquipment.Items.Add("（暂无设备）");
                    cmbEquipment.Enabled = false;
                    return;
                }
                cmbEquipment.DataSource = equipmentList;
                cmbEquipment.DisplayMember = "EquipmentName";
                cmbEquipment.ValueMember = "EquipmentCode";
                cmbEquipment.Enabled = true;
            }
            catch (Exception ex)
            {
                Logger.Error("加载设备列表异常", ex, "DataCollection");
                cmbEquipment.Items.Clear();
                cmbEquipment.Items.Add("（加载失败）");
                cmbEquipment.Enabled = false;
                throw;
            }
        }

        private void LoadOrders()
        {
            try
            {
                var orders = ProductionOrderBLL.GetAllOrders()?.Where(o => o.Status == "生产中").ToList();
                if (orders == null || orders.Count == 0)
                {
                    cmbOrder.Items.Add("（暂无进行中的订单）");
                    cmbOrder.Enabled = false;
                    return;
                }
                cmbOrder.DataSource = orders;
                cmbOrder.DisplayMember = "OrderNo";
                cmbOrder.ValueMember = "OrderNo";
                cmbOrder.Enabled = true;
            }
            catch (Exception ex)
            {
                Logger.Error("加载订单列表异常", ex, "DataCollection");
                cmbOrder.Items.Clear();
                cmbOrder.Items.Add("（加载失败）");
                cmbOrder.Enabled = false;
                throw;
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (cmbEquipment.SelectedValue == null)
            {
                MessageBox.Show("请选择设备！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var equipment = EquipmentBLL.GetEquipmentByCode(cmbEquipment.SelectedValue.ToString());
                if (equipment == null || string.IsNullOrEmpty(equipment.SerialPort))
                {
                    Logger.Warning($"设备 {cmbEquipment.SelectedValue} 未配置串口信息", null, "DataCollection");
                    MessageBox.Show("设备未配置串口信息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Logger.Info($"尝试连接设备 {equipment.EquipmentCode}，串口: {equipment.SerialPort}", null, "DataCollection");
                _serialPortHelper.Connect(equipment.SerialPort, equipment.BaudRate);
                lblStatus.Text = $"状态：已连接 ({equipment.SerialPort})";
                lblStatus.ForeColor = System.Drawing.Color.Green;
                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
                Logger.Info($"设备 {equipment.EquipmentCode} 连接成功", null, "DataCollection");
                MessageBox.Show("设备连接成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Logger.Error($"连接设备失败: {cmbEquipment.SelectedValue}", ex, "DataCollection");
                MessageBox.Show($"连接失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                _serialPortHelper.Disconnect();
                lblStatus.Text = "状态：未连接";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                btnConnect.Enabled = true;
                btnDisconnect.Enabled = false;
                MessageBox.Show("已断开连接！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"断开连接失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SerialPortHelper_DataReceived(object sender, string data)
        {
            if (string.IsNullOrEmpty(data)) return;
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnDeviceDataReceived(data)));
                return;
            }
            OnDeviceDataReceived(data);
        }

        /// <summary>接收设备数据：缓冲、按JSON解析与清洗，自动入库（兼容A项目设备端标准）</summary>
        private void OnDeviceDataReceived(string data)
        {
            _receiveBuffer.Append(data);
            string raw = _receiveBuffer.ToString();
            txtReceivedData.AppendText($"[{DateTime.Now:HH:mm:ss}] {data}\r\n");

            var messages = DeviceMessageParser.ParseAndClean(raw);
            _receiveBuffer.Clear();
            foreach (var msg in messages)
            {
                if (!msg.IsValid)
                {
                    txtReceivedData.AppendText($"[清洗失败] {msg.InvalidReason}\r\n");
                    continue;
                }
                if (string.Equals(msg.MsgType, "report", StringComparison.OrdinalIgnoreCase))
                    SaveDeviceReport(msg);
                else if (string.Equals(msg.MsgType, "alarm", StringComparison.OrdinalIgnoreCase))
                    AlertBLL.RaiseEquipmentAlert(msg.EquipmentCode, msg.RawPayload ?? "设备报警");
            }
        }

        private void SaveDeviceReport(Models.DeviceMessage msg)
        {
            string? orderNo = cmbOrder.SelectedValue?.ToString();
            string? productCode = null;
            if (!string.IsNullOrEmpty(orderNo))
            {
                var order = ProductionOrderBLL.GetOrderByNo(orderNo);
                productCode = order?.ProductCode;
            }
            if (string.IsNullOrEmpty(orderNo)) orderNo = msg.OrderNo;
            if (string.IsNullOrEmpty(orderNo))
            {
                Logger.Warning($"跳过设备报文：未选择订单且报文无orderNo，设备: {msg.EquipmentCode}", null, "DataCollection");
                txtReceivedData.AppendText("[跳过] 未选择订单且报文无orderNo\r\n");
                return;
            }

            try
            {
                int totalQty = msg.Quantity;
                int passQty = msg.PassQty ?? (msg.QualityStatus == "合格" ? totalQty : 0);
                int failQty = msg.FailQty ?? (totalQty - passQty);
                if (passQty + failQty != totalQty) { passQty = totalQty; failQty = 0; }

                Logger.Info($"处理设备上报：订单{orderNo}，设备{msg.EquipmentCode}，数量{totalQty}，合格{passQty}，不良{failQty}", null, "DataCollection");

                if (passQty > 0)
                {
                    var d1 = DeviceMessageParser.ToProductionData(msg, orderNo, productCode, _currentOperator);
                    d1.Quantity = passQty;
                    d1.QualityStatus = "合格";
                    ProductionDataBLL.RecordProductionData(d1);
                }
                if (failQty > 0)
                {
                    var d2 = DeviceMessageParser.ToProductionData(msg, orderNo, productCode, _currentOperator);
                    d2.Quantity = failQty;
                    d2.QualityStatus = "不合格";
                    ProductionDataBLL.RecordProductionData(d2);
                }
                if (passQty == 0 && failQty == 0 && totalQty > 0)
                {
                    var d = DeviceMessageParser.ToProductionData(msg, orderNo, productCode, _currentOperator);
                    ProductionDataBLL.RecordProductionData(d);
                }

                double yield = totalQty > 0 ? 100.0 * passQty / totalQty : 100;
                AlertBLL.CheckYieldAlert(orderNo, yield);
                Logger.Info($"设备上报已入库：订单{orderNo}，良率{yield:F1}%", null, "DataCollection");
                txtReceivedData.AppendText($"[已入库] 订单{orderNo} 数量{totalQty} 良率{yield:F1}%\r\n");
                LoadOrders();
            }
            catch (Exception ex)
            {
                Logger.Error($"保存设备上报数据失败：订单{orderNo}，设备{msg.EquipmentCode}", ex, "DataCollection");
                txtReceivedData.AppendText($"[入库失败] {ex.Message}\r\n");
            }
        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            if (cmbOrder.SelectedValue == null)
            {
                MessageBox.Show("请选择订单！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbEquipment.SelectedValue == null)
            {
                MessageBox.Show("请选择设备！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var order = ProductionOrderBLL.GetOrderByNo(cmbOrder.SelectedValue.ToString());
                if (order == null)
                {
                    MessageBox.Show("订单不存在！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var productionData = new ProductionData
                {
                    OrderNo = order.OrderNo,
                    EquipmentCode = cmbEquipment.SelectedValue.ToString(),
                    ProductCode = order.ProductCode,
                    Quantity = (int)numQuantity.Value,
                    QualityStatus = "合格",
                    Operator = _currentOperator,
                    Parameters = txtParameters.Text.Trim()
                };

                ProductionDataBLL.RecordProductionData(productionData);
                MessageBox.Show("生产数据记录成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // 清空输入
                numQuantity.Value = 1;
                txtParameters.Clear();
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"记录失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_serialPortHelper.IsConnected)
            {
                _serialPortHelper.Disconnect();
            }
            base.OnFormClosing(e);
        }
    }
}
