using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace BibliotecaIpaa.Views.ExportarParaExcel
{
    public static class ExcelExporter
    {
        public static void Exportar(DataGridView dgv, string nomeArquivo)
        {
            var excel = new Excel.Application();
            var workbook = excel.Workbooks.Add(Type.Missing);
            var sheet = (Excel.Worksheet)workbook.ActiveSheet;

            sheet.Name = "Relatorio";

            // Cabeçalhos
            for (int i = 1; i < dgv.Columns.Count + 1; i++)
            {
                sheet.Cells[1, i] = dgv.Columns[i - 1].HeaderText;
            }

            // Dados
            for (int i = 0; i < dgv.Rows.Count; i++)
            {
                for (int j = 0; j < dgv.Columns.Count; j++)
                {
                    sheet.Cells[i + 2, j + 1] = dgv.Rows[i].Cells[j].Value?.ToString();
                }
            }

            string path = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                nomeArquivo + ".xlsx"
            );

            workbook.SaveAs(path);
            workbook.Close();
            excel.Quit();

            MessageBox.Show("Exportado com sucesso!\n" + path);
        }
    }
}
