using System;
using System.Linq;
using System.Windows.Forms;
using MESFrame.BLL;
using MESFrame.Models;

namespace MESFrame.Forms
{
    public partial class StartProductionForm : Form
    {
        private ProductionOrder _order;
        private string _currentOperator;
        private System.Windows.Forms.Label lblOrderNo;
        private System.Windows.Forms.Label lblEquipment;
        private System.Windows.Forms.ComboBox cmbEquipment;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnCancel;

        public StartProductionForm(ProductionOrder order, string currentOperator)
        {
            _order = order;
            _currentOperator = currentOperator;
            InitializeComponent();
            LoadAvailableEquipment();
        }

        private void InitializeComponent()
        {
            this.lblOrderNo = new System.Windows.Forms.Label();
            this.lblEquipment = new System.Windows.Forms.Label();
            this.cmbEquipment = new System.Windows.Forms.ComboBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblOrderNo
            // 
            this.lblOrderNo.AutoSize = true;
            this.lblOrderNo.Location = new System.Drawing.Point(30, 30);
            this.lblOrderNo.Name = "lblOrderNo";
            this.lblOrderNo.Size = new System.Drawing.Size(68, 17);
            this.lblOrderNo.TabIndex = 0;
            this.lblOrderNo.Text = "订单编号：";
            // 
            // lblEquipment
            // 
            this.lblEquipment.AutoSize = true;
            this.lblEquipment.Location = new System.Drawing.Point(30, 70);
            this.lblEquipment.Name = "lblEquipment";
            this.lblEquipment.Size = new System.Drawing.Size(68, 17);
            this.lblEquipment.TabIndex = 1;
            this.lblEquipment.Text = "选择设备：";
            // 
            // cmbEquipment
            // 
            this.cmbEquipment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEquipment.FormattingEnabled = true;
            this.cmbEquipment.Location = new System.Drawing.Point(110, 67);
            this.cmbEquipment.Name = "cmbEquipment";
            this.cmbEquipment.Size = new System.Drawing.Size(250, 25);
            this.cmbEquipment.TabIndex = 2;
            this.cmbEquipment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(110, 120);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(100, 35);
            this.btnStart.TabIndex = 3;
            this.btnStart.Text = "开始生产";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            this.btnStart.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(260, 120);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 35);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            // 
            // StartProductionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 200);
            this.MinimumSize = new System.Drawing.Size(520, 200);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.cmbEquipment);
            this.Controls.Add(this.lblEquipment);
            this.Controls.Add(this.lblOrderNo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            // 允许最大化/还原，控件随窗口变化
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.Name = "StartProductionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "开始生产";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadAvailableEquipment()
        {
            lblOrderNo.Text = $"订单编号：{_order.OrderNo}";
            var equipmentList = EquipmentBLL.GetAvailableEquipment();
            cmbEquipment.DataSource = equipmentList;
            cmbEquipment.DisplayMember = "EquipmentName";
            cmbEquipment.ValueMember = "EquipmentCode";
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (cmbEquipment.SelectedValue == null)
            {
                MessageBox.Show("请选择设备！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string equipmentCode = cmbEquipment.SelectedValue.ToString();
                ProductionOrderBLL.StartProduction(_order.OrderNo, equipmentCode, _currentOperator);
                MessageBox.Show("生产已开始！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"开始生产失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
