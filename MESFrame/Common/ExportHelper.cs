using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using iTextSharp.text;
using iTextSharp.text.pdf;
using MESFrame.Models;

namespace MESFrame.Common
{
    /// <summary>
    /// 数据导出辅助类（Excel、PDF）
    /// </summary>
    public static class ExportHelper
    {
        static ExportHelper()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        /// <summary>导出到Excel</summary>
        public static bool ExportToExcel<T>(List<T> data, string filePath, string sheetName = "Sheet1", Dictionary<string, string>? columnHeaders = null)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add(sheetName);

                    // 获取属性
                    var properties = typeof(T).GetProperties();
                    int col = 1;

                    // 写入表头
                    foreach (var prop in properties)
                    {
                        string header = columnHeaders != null && columnHeaders.ContainsKey(prop.Name) 
                            ? columnHeaders[prop.Name] 
                            : prop.Name;
                        worksheet.Cells[1, col].Value = header;
                        worksheet.Cells[1, col].Style.Font.Bold = true;
                        worksheet.Cells[1, col].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[1, col].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 122, 255));
                        worksheet.Cells[1, col].Style.Font.Color.SetColor(System.Drawing.Color.White);
                        worksheet.Cells[1, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        col++;
                    }

                    // 写入数据
                    int row = 2;
                    foreach (var item in data)
                    {
                        col = 1;
                        foreach (var prop in properties)
                        {
                            var value = prop.GetValue(item);
                            worksheet.Cells[row, col].Value = value?.ToString() ?? "";
                            col++;
                        }
                        row++;
                    }

                    // 自动调整列宽
                    worksheet.Cells.AutoFitColumns();

                    // 保存文件
                    var file = new FileInfo(filePath);
                    package.SaveAs(file);
                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"导出Excel失败: {filePath}", ex, "Export");
                throw;
            }
        }

        /// <summary>导出生产数据到Excel</summary>
        public static bool ExportProductionDataToExcel(List<Models.ProductionData> data, string filePath)
        {
            var headers = new Dictionary<string, string>
            {
                { "OrderNo", "订单号" },
                { "EquipmentCode", "设备编码" },
                { "ProductCode", "产品编码" },
                { "Quantity", "数量" },
                { "QualityStatus", "质量状态" },
                { "ProductionTime", "生产时间" },
                { "Operator", "操作员" }
            };
            return ExportToExcel(data, filePath, "生产数据", headers);
        }

        /// <summary>导出生产订单到Excel</summary>
        public static bool ExportOrdersToExcel(List<Models.ProductionOrder> data, string filePath)
        {
            var headers = new Dictionary<string, string>
            {
                { "OrderNo", "订单号" },
                { "ProductCode", "产品编码" },
                { "ProductName", "产品名称" },
                { "Quantity", "计划数量" },
                { "CompletedQuantity", "完成数量" },
                { "Status", "状态" },
                { "CreateTime", "创建时间" },
                { "StartTime", "开始时间" },
                { "EndTime", "结束时间" }
            };
            return ExportToExcel(data, filePath, "生产订单", headers);
        }

        /// <summary>导出到PDF</summary>
        public static bool ExportToPDF<T>(List<T> data, string filePath, string title, Dictionary<string, string>? columnHeaders = null)
        {
            try
            {
                using (var fs = new FileStream(filePath, FileMode.Create))
                {
                    var document = new Document(PageSize.A4, 50, 50, 50, 50);
                    var writer = PdfWriter.GetInstance(document, fs);

                    document.Open();

                    // 标题
                    var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.BLACK);
                    var titlePara = new Paragraph(title, titleFont) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 20 };
                    document.Add(titlePara);

                    // 表格
                    var properties = typeof(T).GetProperties();
                    var table = new PdfPTable(properties.Length)
                    {
                        WidthPercentage = 100,
                        SpacingBefore = 10f,
                        SpacingAfter = 10f
                    };

                    // 表头
                    foreach (var prop in properties)
                    {
                        string header = columnHeaders != null && columnHeaders.ContainsKey(prop.Name)
                            ? columnHeaders[prop.Name]
                            : prop.Name;
                        var cell = new PdfPCell(new Phrase(header, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)))
                        {
                            BackgroundColor = new BaseColor(0, 122, 255),
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            Padding = 5
                        };
                        table.AddCell(cell);
                    }

                    // 数据行
                    foreach (var item in data)
                    {
                        foreach (var prop in properties)
                        {
                            var value = prop.GetValue(item)?.ToString() ?? "";
                            var cell = new PdfPCell(new Phrase(value, FontFactory.GetFont(FontFactory.HELVETICA, 9)))
                            {
                                Padding = 5
                            };
                            table.AddCell(cell);
                        }
                    }

                    document.Add(table);
                    document.Close();
                }
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error($"导出PDF失败: {filePath}", ex, "Export");
                throw;
            }
        }

        /// <summary>导出生产数据到PDF</summary>
        public static bool ExportProductionDataToPDF(List<Models.ProductionData> data, string filePath)
        {
            var headers = new Dictionary<string, string>
            {
                { "OrderNo", "订单号" },
                { "EquipmentCode", "设备编码" },
                { "ProductCode", "产品编码" },
                { "Quantity", "数量" },
                { "QualityStatus", "质量状态" },
                { "ProductionTime", "生产时间" }
            };
            return ExportToPDF(data, filePath, "生产数据报表", headers);
        }
    }
}
