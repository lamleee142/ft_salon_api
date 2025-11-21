namespace Core.Application.Helpers
{
    public static class ExcelHelper
    {
        //public static void InsertTable(this IXLCell cell, ExcelColumnData[] columns, object[] data, Func<dynamic, object[]> rowMapper)
        //{
        //    var sheet = cell.Worksheet;
        //    var firstColumnNumber = cell.Address.ColumnNumber;
        //    var firstRowNumber = cell.Address.RowNumber;
        //    var lastRowNumber = firstRowNumber + data.Length;

        //    var dataTable = new DataTable();
        //    foreach (var column in columns)
        //        dataTable.Columns.Add((column.IsRequired ? "(*) " : string.Empty) + column.Name, column.DataType);
        //    foreach (var item in data)
        //        dataTable.Rows.Add(rowMapper.Invoke(item));
        //    cell.InsertTable(dataTable);

        //    for (var i = 0; i < columns.Length; i++)
        //    {
        //        var column = columns[i];
        //        var columnNumber = firstColumnNumber + i;
        //        var description = new List<string>();

        //        if (column.IsRequired)
        //            description.Add("không được bỏ trống");
        //        if (column.AllowedValues.IsNotNullOrEmpty())
        //            description.Add($"giá trị phải là {column.AllowedValues.Select(x => $"'{x}'").ToString(", ")}");
        //        if (column.DataType == typeof(DateTime))
        //            description.Add("giá trị phải là ngày");
        //        if (Type.GetTypeCode(column.DataType) >= TypeCode.SByte && Type.GetTypeCode(column.DataType) <= TypeCode.Decimal)
        //        {
        //            description.Add("giá trị phải là số"
        //                + (column.MinValue.IsNotNullOrEmpty() ? $" từ {column.MinValue}" : string.Empty)
        //                + (column.MaxValue.IsNotNullOrEmpty() ? $" đến {column.MaxValue}" : string.Empty));
        //        }

        //        if (column.Descriptions.IsNotNullOrEmpty())
        //            description.AddRange(column.Descriptions);

        //        if (description.IsNotNullOrEmpty())
        //        {
        //            var comment = sheet.Cell(firstRowNumber, columnNumber).CreateComment();
        //            comment.AddText(description.Select(x => "- " + x).ToString("\n"));
        //        }
        //    }
        //}
    }
}
