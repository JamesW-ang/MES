namespace MESFrame.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuProduction;
        private System.Windows.Forms.ToolStripMenuItem menuProductionOrder;
        private System.Windows.Forms.ToolStripMenuItem menuProductionData;
        private System.Windows.Forms.ToolStripMenuItem menuDashboard;
        private System.Windows.Forms.ToolStripMenuItem menuStatisticsChart;
        private System.Windows.Forms.ToolStripMenuItem menuMonitoringScreen;
        private System.Windows.Forms.ToolStripMenuItem menuEquipment;
        private System.Windows.Forms.ToolStripMenuItem menuAlerts;
        private System.Windows.Forms.ToolStripMenuItem menuErrorTracking;
        private System.Windows.Forms.ToolStripMenuItem menuTest;
        private System.Windows.Forms.ToolStripMenuItem menuEquipmentManagement;
        private System.Windows.Forms.ToolStripMenuItem menuDataCollection;
        private System.Windows.Forms.ToolStripMenuItem menuModbus;
        private System.Windows.Forms.ToolStripMenuItem menuOPC;
        private System.Windows.Forms.ToolStripMenuItem menuSystem;
        private System.Windows.Forms.ToolStripMenuItem menuUserManagement;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblUserInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.contentPanel = new System.Windows.Forms.Panel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuProduction = new System.Windows.Forms.ToolStripMenuItem();
            this.menuProductionOrder = new System.Windows.Forms.ToolStripMenuItem();
            this.menuProductionData = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDashboard = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStatisticsChart = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMonitoringScreen = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEquipment = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAlerts = new System.Windows.Forms.ToolStripMenuItem();
            this.menuErrorTracking = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTest = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEquipmentManagement = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDataCollection = new System.Windows.Forms.ToolStripMenuItem();
            this.menuModbus = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOPC = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuUserManagement = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblUserInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuProduction,
            this.menuEquipment,
            this.menuSystem});
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(255)))));
            this.menuStrip1.ForeColor = System.Drawing.Color.White;
            this.menuStrip1.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.25F);
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1200, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuProduction
            // 
            this.menuProduction.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuProductionOrder,
            this.menuProductionData,
            this.menuDashboard,
            this.menuStatisticsChart,
            this.menuMonitoringScreen});
            this.menuProduction.ForeColor = System.Drawing.Color.White;
            this.menuProduction.Name = "menuProduction";
            this.menuProduction.Size = new System.Drawing.Size(44, 20);
            this.menuProduction.Text = "生产";
            // 
            // menuProductionOrder
            // 
            this.menuProductionOrder.Name = "menuProductionOrder";
            this.menuProductionOrder.Size = new System.Drawing.Size(124, 22);
            this.menuProductionOrder.Text = "生产订单";
            this.menuProductionOrder.Click += new System.EventHandler(this.menuProductionOrder_Click);
            // 
            // menuProductionData
            // 
            this.menuProductionData.Name = "menuProductionData";
            this.menuProductionData.Size = new System.Drawing.Size(124, 22);
            this.menuProductionData.Text = "生产数据";
            this.menuProductionData.Click += new System.EventHandler(this.menuProductionData_Click);
            // 
            // menuDashboard
            // 
            this.menuDashboard.Name = "menuDashboard";
            this.menuDashboard.Size = new System.Drawing.Size(124, 22);
            this.menuDashboard.Text = "生产看板";
            this.menuDashboard.Click += new System.EventHandler(this.menuDashboard_Click);
            // 
            // menuStatisticsChart
            // 
            this.menuStatisticsChart.Name = "menuStatisticsChart";
            this.menuStatisticsChart.Size = new System.Drawing.Size(124, 22);
            this.menuStatisticsChart.Text = "统计图表";
            this.menuStatisticsChart.Click += new System.EventHandler(this.menuStatisticsChart_Click);
            // 
            // menuMonitoringScreen
            // 
            this.menuMonitoringScreen.Name = "menuMonitoringScreen";
            this.menuMonitoringScreen.Size = new System.Drawing.Size(124, 22);
            this.menuMonitoringScreen.Text = "监控大屏";
            this.menuMonitoringScreen.Click += new System.EventHandler(this.menuMonitoringScreen_Click);
            // 
            // menuEquipment
            // 
            this.menuEquipment.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuEquipmentManagement,
            this.menuDataCollection,
            this.menuAlerts,
            this.menuModbus,
            this.menuOPC});
            this.menuEquipment.ForeColor = System.Drawing.Color.White;
            this.menuEquipment.Name = "menuEquipment";
            this.menuEquipment.Size = new System.Drawing.Size(44, 20);
            this.menuEquipment.Text = "设备";
            // 
            // menuEquipmentManagement
            // 
            this.menuEquipmentManagement.Name = "menuEquipmentManagement";
            this.menuEquipmentManagement.Size = new System.Drawing.Size(124, 22);
            this.menuEquipmentManagement.Text = "设备管理";
            this.menuEquipmentManagement.Click += new System.EventHandler(this.menuEquipmentManagement_Click);
            // 
            // menuDataCollection
            // 
            this.menuDataCollection.Name = "menuDataCollection";
            this.menuDataCollection.Size = new System.Drawing.Size(124, 22);
            this.menuDataCollection.Text = "数据采集";
            this.menuDataCollection.Click += new System.EventHandler(this.menuDataCollection_Click);
            // 
            // menuAlerts
            // 
            this.menuAlerts.Name = "menuAlerts";
            this.menuAlerts.Size = new System.Drawing.Size(124, 22);
            this.menuAlerts.Text = "预警提醒";
            this.menuAlerts.Click += new System.EventHandler(this.menuAlerts_Click);
            // 
            // menuModbus
            // 
            this.menuModbus.Name = "menuModbus";
            this.menuModbus.Size = new System.Drawing.Size(124, 22);
            this.menuModbus.Text = "Modbus通信";
            this.menuModbus.Click += new System.EventHandler(this.menuModbus_Click);
            // 
            // menuOPC
            // 
            this.menuOPC.Name = "menuOPC";
            this.menuOPC.Size = new System.Drawing.Size(124, 22);
            this.menuOPC.Text = "OPC通信";
            this.menuOPC.Click += new System.EventHandler(this.menuOPC_Click);
            // 
            // menuSystem
            // 
            this.menuSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuUserManagement,
            this.menuErrorTracking,
            this.menuTest,
            this.menuExit});
            this.menuSystem.ForeColor = System.Drawing.Color.White;
            this.menuSystem.Name = "menuSystem";
            this.menuSystem.Size = new System.Drawing.Size(44, 20);
            this.menuSystem.Text = "系统";
            // 
            // menuUserManagement
            // 
            this.menuUserManagement.Name = "menuUserManagement";
            this.menuUserManagement.Size = new System.Drawing.Size(124, 22);
            this.menuUserManagement.Text = "用户管理";
            this.menuUserManagement.Click += new System.EventHandler(this.menuUserManagement_Click);
            // 
            // menuErrorTracking
            // 
            this.menuErrorTracking.Name = "menuErrorTracking";
            this.menuErrorTracking.Size = new System.Drawing.Size(124, 22);
            this.menuErrorTracking.Text = "错误追踪";
            this.menuErrorTracking.Click += new System.EventHandler(this.menuErrorTracking_Click);
            // 
            // menuTest
            // 
            this.menuTest.Name = "menuTest";
            this.menuTest.Size = new System.Drawing.Size(124, 22);
            this.menuTest.Text = "测试调试";
            this.menuTest.Click += new System.EventHandler(this.menuTest_Click);
            // 
            // menuExit
            // 
            this.menuExit.Name = "menuExit";
            this.menuExit.Size = new System.Drawing.Size(124, 22);
            this.menuExit.Text = "退出";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            // 
            // contentPanel
            // 
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 24);
            this.contentPanel.MinimumSize = new System.Drawing.Size(900, 520);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1200, 754);
            this.contentPanel.TabIndex = 2;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblUserInfo});
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(255)))));
            this.statusStrip1.ForeColor = System.Drawing.Color.White;
            this.statusStrip1.Location = new System.Drawing.Point(0, 778);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.ForeColor = System.Drawing.Color.White;
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(56, 17);
            this.lblUserInfo.Text = "当前用户:";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(1000, 600); // 设置最小窗口大小，但不限制最大化
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MES制造执行系统 - 果链生产管理";
            this.WindowState = System.Windows.Forms.FormWindowState.Normal; // 允许用户选择窗口大小和全屏
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
