using System.Diagnostics;
using System.Reflection;
using OfficeOpenXml;

namespace EpplusDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // 關閉新許可模式通知
                                                                        // 沒設置的話會跳出 Please set the excelpackage.licensecontext property
            
            Stopwatch sw = Stopwatch.StartNew();
          
                using (var excel = new ExcelPackage(@"D:\OneDrive\Desktop\test.xlsx"))
                {
                for (int i = 0; i < 100; i++)
                {
                    var sheet = excel.Workbook.Worksheets[0];

                    if(sheet.Dimension == null)
                    {
                        // 如果所有单元格都没有值，要处理这种情况
                    }
               
                    var lastRow = sheet.Dimension.End.Row;
                    var lastCol = sheet.Dimension.End.Column;
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 1].Value = DateTime.Now;
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 2].Value = 1232344897.7832;
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 3].Value = true;
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 4].Value = "Jac1etuuigfddddk";
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 5].Value = "124";
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 6].Value = 8744873;
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 7].Value = "Jack dsdsd fddfgdgfh gfgf";
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 8].Value = "isidis ,,ksiii fdf";
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 9].Value = "HHkjdsjidfe";
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 10].Value = "Jack";
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 11].Value = DateTime.Now;
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 12].Value = 1232344897.7832;
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 13].Value = true;
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 14].Value = "Jac1etuuigfddddk";
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 15].Value = "124";
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 16].Value = 8744873;
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 17].Value = "Jack dsdsd fddfgdgfh gfgf";
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 18].Value = "isidis ,,ksiii fdf";
                    excel.Workbook.Worksheets[0].Cells[lastRow + 1, 19].Value = "HHkjdsjidfe";

                    excel.Save();
                }
            }

            Console.WriteLine( sw.ElapsedMilliseconds);
        }


        static int GetLastRow(ExcelWorksheet sheet)
        {
            return sheet.Dimension.End.Row;
        }
    }
}