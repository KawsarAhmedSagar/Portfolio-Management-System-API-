import * as XLSX from "xlsx";

/**
 * Export rows to an .xlsx file using the grid's column headers.
 * @param {Array} rows     data rows
 * @param {Array} columns  DataGrid columns ({ field, headerName, valueFormatter? })
 * @param {string} fileName without extension
 */
export const exportToExcel = (rows, columns, fileName) => {
  const data = rows.map((row) => {
    const out = {};
    columns.forEach((c) => {
      out[c.headerName || c.field] = row[c.field] ?? "";
    });
    return out;
  });

  const sheet = XLSX.utils.json_to_sheet(data);
  const book = XLSX.utils.book_new();
  XLSX.utils.book_append_sheet(book, sheet, "Data");
  XLSX.writeFile(book, `${fileName}.xlsx`);
};
