using System.Data;

namespace CargaData.Dto
{
    public class ValidacionArchivo : ResponseBase
    {
        public DataTable Excel { get; set; }
    }
}
