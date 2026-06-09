using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Data;
using System.IO;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.HSSF.UserModel;
using NPOI.HPSF;
using NPOI.SS.Util;
using Decimal = System.Decimal;
namespace SINVOICE
{
    public class ExcelLibs
    {
        #region Export Excel
        /// <summary>
        ///    Export excel from Datatable
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="sheetName"></param>
        /// <param name="ext"></param>
        public static string Export(DataTable dt, string sheetName = null, ExcelExtentions ext = ExcelExtentions.xlsx)
        {
            string dirPath = AppDomain.CurrentDomain.BaseDirectory + "\\temp\\";
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);
            string fileName = Guid.NewGuid() + "." + ext;
            string fullPath = dirPath + fileName;
            using (FileStream stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            {
                IWorkbook wb;
                if (ext == ExcelExtentions.xls)
                    wb = new HSSFWorkbook();
                else
                    wb = new XSSFWorkbook();
                ISheet sheet = wb.CreateSheet(sheetName ?? "Sheet1");
                ICreationHelper cH = wb.GetCreationHelper();
                IRow header = sheet.CreateRow(0);

                //ICellStyle c1Style = wb.CreateCellStyle();
                //c1Style.FillForegroundColor = IndexedColors.LightBlue.Index;
                //c1Style.FillPattern = FillPattern.NoFill;
                //c1Style.BorderBottom = BorderStyle.Dotted;

                //// Color
                //IFont c1Font = wb.CreateFont();
                //c1Font.Color = IndexedColors.DarkRed.Index;
                //c1Font.Boldweight = IndexedColors.DarkRed.Index;
                //c1Style.SetFont(c1Font);

                // For Header
                for (int a = 0; a < dt.Columns.Count; a++)
                {
                    ICell cell = header.CreateCell(a);
                    //cell.CellStyle = c1Style;
                    cell.SetCellValue(cH.CreateRichTextString(dt.Columns[a].ColumnName));
                }
                // For Rows
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    IRow row = sheet.CreateRow(i + 1);
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        ICell cell = row.CreateCell(j);
                        // create cell
                        if (isInt(dt.Rows[i][j].ToString()))
                        {
                            Int32 value = Convert.ToInt32(dt.Rows[i][j].ToString());
                            cell.SetCellValue(value);
                            cell.CellStyle.DataFormat = HSSFDataFormat.GetBuiltinFormat("0");
                        }
                        else if (isDouble(dt.Rows[i][j].ToString()))
                        {
                            Double value = Convert.ToDouble(dt.Rows[i][j].ToString());
                            cell.SetCellValue(value);
                            cell.CellStyle.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.0");
                        }
                        else if (isDate(dt.Rows[i][j].ToString()))
                        {
                            DateTime value = Convert.ToDateTime(dt.Rows[i][j].ToString());
                            cell.SetCellValue(value);
                            cell.CellStyle.DataFormat = HSSFDataFormat.GetBuiltinFormat("dd/MM/yyyy");
                        }
                        else
                        {
                            cell.SetCellValue(cH.CreateRichTextString(dt.Rows[i][j].ToString()));
                        }
                    }
                }
                wb.Write(stream);
                stream.Dispose();
            }
            return fullPath;
        }
        /// <summary>
        ///  Export with caption
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="sheetName"></param>
        /// <param name="ext"></param>
        /// <returns></returns>
        ///    Export excel from Datatable
        /// 
        /// <param name="dt"></param>
        /// <param name="sheetName"></param>
        /// <param name="columns">key=> column name; value=> caption</param>
        /// <param name="ext"></param>
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <param name="level">Level : 1,2,3.. </param>
        /// <param name="sheetName"></param>
        /// <param name="columns"></param>
        /// <param name="cellRange">List cell range address and header text group</param>
        /// <param name="ext"></param>
        /// <returns></returns>
        public static string ExportWithMerge(DataTable dt, int level, string sheetName, Dictionary<string, string> columns, IEnumerable<CellRange> cellRange, ExcelExtentions ext)
        {
            string dirPath = AppDomain.CurrentDomain.BaseDirectory + "\\temp\\";
            if (!Directory.Exists(dirPath))
                Directory.CreateDirectory(dirPath);
            string fileName = Guid.NewGuid() + "." + ext;
            string fullPath = dirPath + fileName;
            using (FileStream stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            {
                IWorkbook wb;
                if (ext == ExcelExtentions.xls)
                    wb = new HSSFWorkbook();
                else
                    wb = new XSSFWorkbook();
                ISheet sheet = wb.CreateSheet(sheetName ?? "Sheet1");
                sheet.SetColumnWidth(0, 450);
                ICreationHelper cH = wb.GetCreationHelper();

                // Create level group header
                if (level == 0)
                    level = 1;
                for (int i = 0; i < level; i++)
                {
                    IRow header = sheet.CreateRow(i);
                    // For Header
                    int d1 = 0;
                    foreach (var item in columns)
                    {
                        if (columns.Keys.Any(key => key.Equals(dt.Columns[item.Key].ColumnName, StringComparison.OrdinalIgnoreCase)))
                        {
                            // set width
                            if (dt.Columns[item.Key].ColumnName.IndexOf("ProductName", StringComparison.OrdinalIgnoreCase) >= 0)
                                sheet.SetColumnWidth(d1, (d1 * 50) + 75 * 100);
                            else
                                sheet.SetColumnWidth(d1, (d1 * 50) + 25 * 100);
                            //================Style header===============
                            ICellStyle c1Style = wb.CreateCellStyle();
                            c1Style.FillForegroundColor = IndexedColors.BlueGrey.Index;
                            c1Style.FillPattern = FillPattern.SolidForeground;
                            c1Style.BorderLeft = c1Style.BorderRight = c1Style.BorderTop = c1Style.BorderBottom = BorderStyle.Thin;
                            c1Style.LeftBorderColor = c1Style.RightBorderColor = c1Style.TopBorderColor = c1Style.BottomBorderColor = HSSFColor.White.Index;
                            c1Style.VerticalAlignment = VerticalAlignment.Center;

                            // Color
                            IFont c1Font = wb.CreateFont();
                            c1Font.Color = IndexedColors.White.Index;
                            c1Style.SetFont(c1Font);
                            //============End Style header================
                            if (dt.Columns[item.Key].DataType == typeof(Double) || dt.Columns[item.Key].DataType == typeof(Decimal) || dt.Columns[item.Key].DataType == typeof(Int32))
                            {
                                c1Style.Alignment = HorizontalAlignment.Right;
                            }
                            else
                            {
                                c1Style.Alignment = HorizontalAlignment.Left;
                            }
                            // create cell
                            ICell cell = header.CreateCell(d1);
                            cell.CellStyle = c1Style;
                            dt.Columns[item.Key].Caption = columns[dt.Columns[item.Key].ColumnName];
                            cell.SetCellValue(cH.CreateRichTextString(dt.Columns[item.Key].Caption));
                            d1++;
                        }
                    }
                }
                // For Rows
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    // create row
                    IRow row = sheet.CreateRow(i + level);
                    int d2 = 0;
                    foreach (var item in columns)
                    {
                        if (columns.Keys.Any(key => key.Equals(dt.Columns[item.Key].ColumnName, StringComparison.OrdinalIgnoreCase)))
                        {
                            // create cell
                            ICell cell = row.CreateCell(d2);
                            if (dt.Rows[i][item.Key].ToString().StartsWith("00"))
                            {
                                cell.SetCellValue(cH.CreateRichTextString(dt.Rows[i][item.Key].ToString()));
                            }
                            else if (isInt(dt.Rows[i][item.Key].ToString()))
                            {
                                Int32 value = Convert.ToInt32(dt.Rows[i][item.Key].ToString());
                                cell.SetCellValue(value);
                                cell.CellStyle.DataFormat = HSSFDataFormat.GetBuiltinFormat("0");
                            }
                            else if (isDouble(dt.Rows[i][item.Key].ToString()))
                            {
                                Double value = Convert.ToDouble(dt.Rows[i][item.Key].ToString());
                                cell.SetCellValue(value);
                                cell.CellStyle.DataFormat = HSSFDataFormat.GetBuiltinFormat("0.0");
                            }
                            else if (isDate(dt.Rows[i][item.Key].ToString()))
                            {
                                DateTime value = Convert.ToDateTime(dt.Rows[i][item.Key].ToString());
                                cell.SetCellValue(value);
                                cell.CellStyle.DataFormat = HSSFDataFormat.GetBuiltinFormat("dd/MM/yyyy");
                            }
                            else
                            {
                                cell.SetCellValue(cH.CreateRichTextString(dt.Rows[i][item.Key].ToString()));
                            }
                            d2++;
                        }
                    }
                }
                if (level > 1)
                {
                    MergeHeaderColumn(sheet, wb, cellRange, ext);
                }
                wb.Write(stream);
                stream.Dispose();
            }
            return fullPath;
        }
        private static void MergeHeaderColumn(ISheet sheet, IWorkbook wb, IEnumerable<CellRange> cellRange, ExcelExtentions ext)
        {
            foreach (var item in cellRange)
            {
                // get cell
                var cell = sheet.GetRow(item.CellRangeAddress.FirstRow).GetCell(item.CellRangeAddress.FirstColumn);

                // set style
                ICellStyle cStyle = wb.CreateCellStyle();
                cStyle.FillForegroundColor = IndexedColors.BlueGrey.Index;
                cStyle.FillPattern = FillPattern.SolidForeground;
                cStyle.BorderLeft = cStyle.BorderRight = cStyle.BorderTop = cStyle.BorderBottom = BorderStyle.Thin;
                cStyle.LeftBorderColor = cStyle.RightBorderColor = cStyle.TopBorderColor = cStyle.BottomBorderColor = HSSFColor.White.Index;
                if (item.CellRangeAddress.FirstRow == item.CellRangeAddress.LastRow)
                {
                    cStyle.Alignment = HorizontalAlignment.Center;
                }
                cStyle.VerticalAlignment = ext == ExcelExtentions.xls ? VerticalAlignment.Top : VerticalAlignment.Center;
                // set color
                IFont cFont = wb.CreateFont();
                cFont.Color = IndexedColors.White.Index;
                cStyle.SetFont(cFont);

                cell.CellStyle = cStyle;
                cell.SetCellValue(item.GroupName);
                sheet.AddMergedRegion(item.CellRangeAddress);
            }
        }
        #endregion

        #region Read Excel
        /// <summary>
        /// Read excel file bind to DataTable (.xls/.xlsx)
        /// </summary>
        /// <param name="filePath">Full file path</param>
        /// <returns>DataTable</returns>
        public static DataTable Read(string filePath)
        {
            ISheet sheet;
            string fileName = Path.GetFileName(filePath);
            var fileExt = Path.GetExtension(fileName);
            FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            if (fileExt != null && fileExt.Equals(".xls", StringComparison.CurrentCultureIgnoreCase))
            {
                HSSFWorkbook wb = new HSSFWorkbook(stream);
                sheet = wb.GetSheetAt(0);
            }
            else
            {
                XSSFWorkbook wb = new XSSFWorkbook(stream);
                sheet = wb.GetSheetAt(0);
            }
            DataTable table = new DataTable();
            IRow headerRow = sheet.GetRow(0);
            int cellCount = headerRow.LastCellNum;
            for (int i = headerRow.FirstCellNum; i < cellCount; i++)
            {
                DataColumn column = new DataColumn(headerRow.GetCell(i).StringCellValue);
                table.Columns.Add(column);
            }
            int rowCount = sheet.LastRowNum;
            for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                DataRow dataRow = table.NewRow();
                for (int j = row.FirstCellNum; j < cellCount; j++)
                {
                    if (row.GetCell(j) != null)
                    {
                        dataRow[j] = row.GetCell(j).ToString();
                    }
                }
                table.Rows.Add(dataRow);
            }
            return table;
        }

        /// <summary>
        /// Read excel file bind to DataTable (.xls/.xlsx)
        /// </summary>
        /// <param name="filePath">Full file path</param>
        /// <returns>DataTable</returns>
        public static DataSet ReadMultiSheet(string filePath)
        {
            ISheet[] sheet;

            string fileName = Path.GetFileName(filePath);
            var fileExt = Path.GetExtension(fileName);
            FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            if (fileExt != null && fileExt.Equals(".xls", StringComparison.CurrentCultureIgnoreCase))
            {
                HSSFWorkbook wb = new HSSFWorkbook(stream);
                sheet = new ISheet[wb.Count];
                for (int i = 0; i < wb.Count; i = i + 1)
                {
                    sheet[i] = wb.GetSheetAt(i);
                }
            }
            else
            {
                XSSFWorkbook wb = new XSSFWorkbook(stream);
                sheet = new ISheet[wb.Count];
                for (int i = 0; i < wb.Count; i = i + 1)
                {
                    sheet[i] = wb.GetSheetAt(i);
                }
            }

            DataSet dsRetrn = new DataSet();
            for (int i = 0; i < sheet.Length; i = i + 1)
            {
                DataTable table = new DataTable();
                IRow headerRow = sheet[i].GetRow(0);
                int cellCount = headerRow.LastCellNum;
                for (int j = headerRow.FirstCellNum; j < cellCount; j = j + 1)
                {
                    DataColumn column = new DataColumn(headerRow.GetCell(j).StringCellValue);
                    table.Columns.Add(column);
                }

                int rowCount = sheet[i].LastRowNum;
                for (int j = (sheet[i].FirstRowNum + 1); j <= sheet[i].LastRowNum; j = j + 1)
                {
                    IRow row = sheet[i].GetRow(j);
                    DataRow dataRow = table.NewRow();
                    for (int k = row.FirstCellNum; k < cellCount; k = k + 1)
                    {
                        if (row.GetCell(k) != null)
                        {
                            dataRow[k] = row.GetCell(k).ToString();
                        }
                    }
                    table.Rows.Add(dataRow);
                }
                dsRetrn.Tables.Add(table.Copy());
            }
            return dsRetrn;
        }

        public static DataTable Read(string filePath, Dictionary<string, string> columns)
        {
            if (columns == null)
                return null;
            ISheet sheet;
            string fileName = Path.GetFileName(filePath);
            var fileExt = Path.GetExtension(fileName);
            FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            if (fileExt != null && fileExt.Equals(".xls", StringComparison.CurrentCultureIgnoreCase))
            {
                HSSFWorkbook wb = new HSSFWorkbook(stream);
                sheet = wb.GetSheetAt(0);

                //create a entry of SummaryInformation
                SummaryInformation si = PropertySetFactory.CreateSummaryInformation();
                si.Author = "Abeo Viet Nam";
                wb.SummaryInformation = si;
            }
            else
            {
                XSSFWorkbook wb = new XSSFWorkbook(stream);
                sheet = wb.GetSheetAt(0);
            }
            // Swap dictionary
            columns = columns.ToDictionary(x => x.Value, x => x.Key);

            DataTable table = new DataTable();
            IRow headerRow = sheet.GetRow(0);
            int cellCount = headerRow.LastCellNum;
            for (int i = headerRow.FirstCellNum; i < cellCount; i++)
            {
                DataColumn column = new DataColumn(headerRow.GetCell(i).StringCellValue);
                if (columns.Keys.Any(x => x.Equals(column.ColumnName, StringComparison.OrdinalIgnoreCase)))
                {
                    try
                    {
                        column.ColumnName = columns[column.ColumnName];
                    }
                    catch (Exception)
                    {
                        return null;
                    }

                    table.Columns.Add(column);
                }
            }
            // update cell count
            cellCount = table.Columns.Count;
            for (int i = (sheet.FirstRowNum) + 1; i < sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                DataRow dataRow = table.NewRow();
                for (int j = row.FirstCellNum; j < cellCount; j++)
                {
                    var cell = row.GetCell(j);
                    if (cell != null)
                    {
                        if (cell.CellType == CellType.Formula)
                        {
                            dataRow[j] = cell.NumericCellValue;
                        }
                        else
                        {
                            dataRow[j] = cell.ToString();
                        }
                    }
                }
                table.Rows.Add(dataRow);
            }
            return table;
        }

        #endregion

        #region Enum
        public enum ExcelExtentions
        {
            xls,
            xlsx
        }
        #endregion

        #region "getobject filled object with property reconized"

        static List<T> DataTableToList<T>(DataTable datatable) where T : new()
        {
            List<T> Temp = new List<T>();
            try
            {
                List<string> columnsNames = (from DataColumn DataColumn in datatable.Columns select DataColumn.ColumnName).ToList();
                Temp = datatable.AsEnumerable().ToList().ConvertAll<T>(row => getObject<T>(row, columnsNames));
                return Temp;
            }
            catch
            {
                return Temp;
            }

        }
        static T getObject<T>(DataRow row, List<string> columnsName) where T : new()
        {
            T obj = new T();
            try
            {
                PropertyInfo[] Properties = typeof(T).GetProperties();
                foreach (PropertyInfo objProperty in Properties)
                {
                    string columnname = columnsName.Find(name => name.ToLower() == objProperty.Name.ToLower());
                    if (!string.IsNullOrEmpty(columnname))
                    {
                        string value = row[columnname].ToString();
                        if (!string.IsNullOrEmpty(value))
                        {
                            if (Nullable.GetUnderlyingType(objProperty.PropertyType) != null)
                            {
                                value = row[columnname].ToString().Replace("$", "").Replace(",", "");
                                objProperty.SetValue(obj, Convert.ChangeType(value, Type.GetType(Nullable.GetUnderlyingType(objProperty.PropertyType).ToString())), null);
                            }
                            else
                            {
                                value = row[columnname].ToString().Replace("%", "");
                                objProperty.SetValue(obj, Convert.ChangeType(value, Type.GetType(objProperty.PropertyType.ToString())), null);
                            }
                        }
                    }
                }
                return obj;
            }
            catch
            {
                return obj;
            }
        }

        #endregion

        #region Common
        static bool isInt(string str)
        {
            if (String.IsNullOrEmpty(str))
                return false;
            int i;
            return Int32.TryParse(str, out i);

        }
        static bool isDate(string str)
        {
            if (String.IsNullOrEmpty(str))
                return false;
            DateTime dt;
            return DateTime.TryParse(str, out dt);
        }
        static bool isDouble(string str)
        {
            if (String.IsNullOrEmpty(str))
                return false;
            double db;
            return Double.TryParse(str, out db);
        }
        #endregion
    }

    public class CellRange
    {
        public string GroupName { get; set; }
        public CellRangeAddress CellRangeAddress { get; set; }
    }

}
