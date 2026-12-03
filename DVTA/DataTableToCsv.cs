// Copyright (c) 2026 Cass

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace DVTA
{
    public static class DataTableToCsv
    {
        /// <summary>
        /// Exports the columns and rows of a <see cref="DataTable"/> to a CSV file at the specified path.
        /// </summary>
        /// <param name="dataTable">The <see cref="DataTable"/> whose contents will be written to CSV.</param>
        /// <param name="filePath">The destination file path for the generated CSV file.</param>
        /// <returns>None (<c>void</c>); writes the formatted CSV text directly to <paramref name="filePath"/>.</returns>
        public static void WriteToCsvFile(this DataTable dataTable, string filePath)
        {
            StringBuilder fileContent = new StringBuilder();
            foreach (var column in dataTable.Columns)
            {
                fileContent.Append(column.ToString() + ",");
            }
            fileContent.Replace(",", System.Environment.NewLine, fileContent.Length - 1, 1);
            foreach (DataRow dataRow in dataTable.Rows)
            {
                foreach (var cellValue in dataRow.ItemArray)
                {
                    fileContent.Append("\"" + cellValue.ToString() + "\",");
                }
                fileContent.Replace(",", System.Environment.NewLine, fileContent.Length - 1, 1);
            }

            System.IO.File.WriteAllText(filePath, fileContent.ToString());
        }
    }
}
