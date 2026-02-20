using System;
using System.Linq;
using System.Windows.Forms;
using MESFrame.BLL;
using MESFrame.Models;
using MESFrame.Common;

namespace MESFrame.Forms
{
    public partial class ProductionDataForm : Form
    {
        private System.Windows.Forms.DataGridView dgvProductionData;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnExportPDF;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.Label lblEndDate;

        public ProductionDataForm()
        {
            InitializeComponent();
            dtpStartDate.Value = DateTime.Now.AddDays(-7);
            dtpEndDate.Value = DateTime.Now;
            LoadProductionData();
        }

        private void InitializeComponent()
        {
            this.dgvProductionData = new System.Windows.Forms.DataGridView();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.btnQuery = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblEndDate = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductionData)).BeginInit();
            this.SuspendLayout();
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(12, 15);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(68, 17);
            this.lblStartDate.TabIndex = 0;
            this.lblStartDate.Text = "开始日期：";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Location = new System.Drawing.Point(90, 12);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(200, 23);
            this.dtpStartDate.TabIndex = 1;
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Location = new System.Drawing.Point(310, 15);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(68, 17);
            this.lblEndDate.TabIndex = 2;
            this.lblEndDate.Text = "结束日期：";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Location = new System.Drawing.Point(388, 12);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(200, 23);
            this.dtpEndDate.TabIndex = 3;
            // 
            // btnQuery
            // 
            this.btnQuery.Location = new System.Drawing.Point(610, 10);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(100, 30);
            this.btnQuery.TabIndex = 4;
            this.btnQuery.Text = "查询";
            this.btnQuery.UseVisualStyleBackColor = true;
            this.btnQuery.Click += new System.EventHandler(this.btnQuery_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(720, 480);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 35);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnExportExcel.Location = new System.Drawing.Point(830, 480);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(100, 35);
            this.btnExportExcel.TabIndex = 6;
            this.btnExportExcel.Text = "导出Excel";
            this.btnExportExcel.UseVisualStyleBackColor = true;
            this.btnExportExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnExportPDF
            // 
            this.btnExportPDF = new System.Windows.Forms.Button();
            this.btnExportPDF.Location = new System.Drawing.Point(940, 480);
            this.btnExportPDF.Name = "btnExportPDF";
            this.btnExportPDF.Size = new System.Drawing.Size(100, 35);
            this.btnExportPDF.TabIndex = 7;
            this.btnExportPDF.Text = "导出PDF";
            this.btnExportPDF.UseVisualStyleBackColor = true;
            this.btnExportPDF.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnExportPDF.Click += new System.EventHandler(this.btnExportPDF_Click);
            // 
            // dgvProductionData
            // 
            this.dgvProductionData.AllowUserToAddRows = false;
            this.dgvProductionData.AllowUserToDeleteRows = false;
            this.dgvProductionData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductionData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductionData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProductionData.Name = "dgvProductionData";
            this.dgvProductionData.ReadOnly = true;
            this.dgvProductionData.RowTemplate.Height = 23;
            this.dgvProductionData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductionData.TabIndex = 6;

            var mainLayout = new System.Windows.Forms.TableLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new System.Windows.Forms.Padding(12)
            };
            mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            var toolPanel = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Fill, FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight, WrapContents = false, Height = 36 };
            toolPanel.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblStartDate, this.dtpStartDate, this.lblEndDate, this.dtpEndDate, this.btnQuery });
            mainLayout.Controls.Add(toolPanel, 0, 0);
            mainLayout.Controls.Add(this.dgvProductionData, 0, 1);
            var flowButtons = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Fill, FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight, WrapContents = false };
            flowButtons.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnRefresh, this.btnExportExcel, this.btnExportPDF });
            mainLayout.Controls.Add(flowButtons, 0, 2);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 530);
            this.Controls.Add(mainLayout);
            this.Name = "ProductionDataForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "生产数据查询";
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductionData)).EndInit();
            this.ResumeLayout(false);
        }

        private void LoadProductionData()
        {
            var dataList = ProductionDataBLL.GetProductionDataByDateRange(dtpStartDate.Value.Date, dtpEndDate.Value.Date.AddDays(1));
            dgvProductionData.DataSource = dataList;
            if (dgvProductionData.Columns.Count > 0)
            {
                dgvProductionData.Columns["Id"].Visible = false;
            }
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            LoadProductionData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProductionData();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                var data = ProductionDataBLL.GetProductionDataByDateRange(dtpStartDate.Value.Date, dtpEndDate.Value.Date.AddDays(1));
                if (data.Count == 0)
                {
                    MessageBox.Show("没有数据可导出！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var dialog = new SaveFileDialog())
                {
                    dialog.Filter = "Excel文件|*.xlsx";
                    dialog.FileName = $"生产数据_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        ExportHelper.ExportProductionDataToExcel(data, dialog.FileName);
                        MessageBox.Show("导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            try
            {
                var data = ProductionDataBLL.GetProductionDataByDateRange(dtpStartDate.Value.Date, dtpEndDate.Value.Date.AddDays(1));
                if (data.Count == 0)
                {
                    MessageBox.Show("没有数据可导出！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var dialog = new SaveFileDialog())
                {
                    dialog.Filter = "PDF文件|*.pdf";
                    dialog.FileName = $"生产数据_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        ExportHelper.ExportProductionDataToPDF(data, dialog.FileName);
                        MessageBox.Show("导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
