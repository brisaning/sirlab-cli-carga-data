using CargaData.Dto;
using ExcelDataReader;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Data;
using System.Text;

namespace CargaData.Utils
{
    public class Excel : IDisposable
    {
        private bool disposing;
        public ValidacionArchivo ObtenerExcelBase(DownloadObject Data)
        {
            ValidacionArchivo Result = new();
            try
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                using (MemoryStream Archivo = new(Data.Archivo))
                {
                    DataSet Contenido = new();
                    if (Data.NombreArchivo.EndsWith(".xls"))
                    {
                        using (IExcelDataReader reader = ExcelReaderFactory.CreateBinaryReader(Archivo))
                        {
                            Contenido = reader.AsDataSet(new ExcelDataSetConfiguration()
                            {
                                ConfigureDataTable = (_) => new ExcelDataTableConfiguration() { UseHeaderRow = true }
                            });
                        }
                    }
                    else
                    {
                        using (IExcelDataReader reader = ExcelReaderFactory.CreateOpenXmlReader(Archivo))
                        {
                            Contenido = reader.AsDataSet(new ExcelDataSetConfiguration()
                            {
                                ConfigureDataTable = (_) => new ExcelDataTableConfiguration() { UseHeaderRow = true }
                            });
                        }
                    }

                    string TableName = Contenido.Tables.Cast<DataTable>().FirstOrDefault().TableName;
                    Result.Excel = Contenido.Tables[TableName];

                    //if (Contenido.Tables.Cast<DataTable>().Any(t => t.TableName.ToUpper().Contains(nombrePagina)))
                    //{
                    //    foreach (var tableName in Contenido.Tables.Cast<DataTable>().Where(t => t.TableName.ToUpper().Contains(nombrePagina)).Select(s => s.TableName))
                    //    {
                    //        Result.Excel = Contenido.Tables[tableName];
                    //    }
                    //}
                    //else
                    //{
                    //    Result.Error = true;

                    //    Result.Message = $"El archivo {Data.NombreArchivo}, no tiene la pagina {Data.NombrePagina}";
                    //}
                }
            }
            catch (Exception ex)
            {
                Result.Error = true;
                Result.Message = ex.Message;
            }
            return Result;
        }

        public void Dispose()
        {
            if (disposing)
            {
                return;
            }
            disposing = true;
        }
    }
}
