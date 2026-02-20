using System;
using System.Windows.Forms;
using MESFrame.BLL;
using MESFrame.Models;

namespace MESFrame.Forms
{
    public partial class EquipmentEditForm : Form
    {
        private Equipment _equipment;
        private System.Windows.Forms.TextBox txtEquipmentCode;
        private System.Windows.Forms.TextBox txtEquipmentName;
        private System.Windows.Forms.TextBox txtEquipmentType;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.TextBox txtSerialPort;
        private System.Windows.Forms.NumericUpDown numBaudRate;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        public EquipmentEditForm()
        {
            _equipment = new Equipment();
            InitializeComponent();
        }

        public EquipmentEditForm(Equipment equipment)
        {
            _equipment = equipment;
            InitializeComponent();
            LoadEquipmentData();
            txtEquipmentCode.ReadOnly = true;
        }

        private void InitializeComponent()
        {
            this.txtEquipmentCode = new System.Windows.Forms.TextBox();
            this.txtEquipmentName = new System.Windows.Forms.TextBox();
            this.txtEquipmentType = new System.Windows.Forms.TextBox();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.txtSerialPort = new System.Windows.Forms.TextBox();
            this.numBaudRate = new System.Windows.Forms.NumericUpDown();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numBaudRate)).BeginInit();
            this.SuspendLayout();

            int yPos = 20;
            int labelWidth = 100;
            int textWidth = 250;
            int spacing = 35;

            // Equipment Code
            var lblCode = new Label { Text = "设备编码：", Location = new System.Drawing.Point(20, yPos), Width = labelWidth };
            this.txtEquipmentCode = new TextBox { Location = new System.Drawing.Point(130, yPos), Width = textWidth };
            this.txtEquipmentCode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(lblCode);
            this.Controls.Add(this.txtEquipmentCode);
            yPos += spacing;

            // Equipment Name
            var lblName = new Label { Text = "设备名称：", Location = new System.Drawing.Point(20, yPos), Width = labelWidth };
            this.txtEquipmentName = new TextBox { Location = new System.Drawing.Point(130, yPos), Width = textWidth };
            this.txtEquipmentName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(lblName);
            this.Controls.Add(this.txtEquipmentName);
            yPos += spacing;

            // Equipment Type
            var lblType = new Label { Text = "设备类型：", Location = new System.Drawing.Point(20, yPos), Width = labelWidth };
            this.txtEquipmentType = new TextBox { Location = new System.Drawing.Point(130, yPos), Width = textWidth };
            this.txtEquipmentType.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(lblType);
            this.Controls.Add(this.txtEquipmentType);
            yPos += spacing;

            // Location
            var lblLocation = new Label { Text = "位置：", Location = new System.Drawing.Point(20, yPos), Width = labelWidth };
            this.txtLocation = new TextBox { Location = new System.Drawing.Point(130, yPos), Width = textWidth };
            this.txtLocation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(lblLocation);
            this.Controls.Add(this.txtLocation);
            yPos += spacing;

            // Serial Port
            var lblSerialPort = new Label { Text = "串口：", Location = new System.Drawing.Point(20, yPos), Width = labelWidth };
            this.txtSerialPort = new TextBox { Location = new System.Drawing.Point(130, yPos), Width = textWidth };
            this.txtSerialPort.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(lblSerialPort);
            this.Controls.Add(this.txtSerialPort);
            yPos += spacing;

            // Baud Rate - NumericUpDown需要额外空间显示上下箭头
            var lblBaudRate = new Label { Text = "波特率：", Location = new System.Drawing.Point(20, yPos), Width = labelWidth };
            this.numBaudRate = new NumericUpDown 
            { 
                Location = new System.Drawing.Point(130, yPos), 
                Width = 150, // 减少宽度但确保箭头完整显示（NumericUpDown不需要太宽）
                Minimum = 9600, 
                Maximum = 115200, 
                Value = 9600 
            };
            this.Controls.Add(lblBaudRate);
            this.Controls.Add(this.numBaudRate);
            yPos += spacing;

            // Remarks
            var lblRemarks = new Label { Text = "备注：", Location = new System.Drawing.Point(20, yPos), Width = labelWidth };
            this.txtRemarks = new TextBox { Location = new System.Drawing.Point(130, yPos), Width = textWidth, Height = 60, Multiline = true };
            this.txtRemarks.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Controls.Add(lblRemarks);
            this.Controls.Add(this.txtRemarks);
            yPos += 80;

            // Buttons
            this.btnSave = new Button { Text = "保存", Location = new System.Drawing.Point(130, yPos), Width = 100, Height = 35 };
            this.btnCancel = new Button { Text = "取消", Location = new System.Drawing.Point(250, yPos), Width = 100, Height = 35 };
            this.btnSave.Click += new EventHandler(this.btnSave_Click);
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, yPos + 60); // 增加窗口宽度，确保控件完整显示
            this.MinimumSize = new Size(420, yPos + 60); // 设置最小窗口大小
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "设备编辑";
            ((System.ComponentModel.ISupportInitialize)(this.numBaudRate)).EndInit();
            this.ResumeLayout(false);
        }

        private void LoadEquipmentData()
        {
            txtEquipmentCode.Text = _equipment.EquipmentCode;
            txtEquipmentName.Text = _equipment.EquipmentName;
            txtEquipmentType.Text = _equipment.EquipmentType;
            txtLocation.Text = _equipment.Location;
            txtSerialPort.Text = _equipment.SerialPort;
            numBaudRate.Value = _equipment.BaudRate;
            txtRemarks.Text = _equipment.Remarks;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtEquipmentCode.Text.Trim()))
            {
                MessageBox.Show("请输入设备编码！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEquipmentCode.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtEquipmentName.Text.Trim()))
            {
                MessageBox.Show("请输入设备名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEquipmentName.Focus();
                return;
            }

            try
            {
                _equipment.EquipmentCode = txtEquipmentCode.Text.Trim();
                _equipment.EquipmentName = txtEquipmentName.Text.Trim();
                _equipment.EquipmentType = txtEquipmentType.Text.Trim();
                _equipment.Location = txtLocation.Text.Trim();
                _equipment.SerialPort = txtSerialPort.Text.Trim();
                _equipment.BaudRate = (int)numBaudRate.Value;
                _equipment.Remarks = txtRemarks.Text.Trim();

                if (string.IsNullOrEmpty(_equipment.EquipmentCode) || EquipmentBLL.GetEquipmentByCode(_equipment.EquipmentCode) == null)
                {
                    EquipmentBLL.AddEquipment(_equipment);
                    MessageBox.Show("添加设备成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    EquipmentBLL.UpdateEquipment(_equipment);
                    MessageBox.Show("更新设备成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
