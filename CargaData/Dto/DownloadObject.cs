namespace CargaData.Dto
{
    public class DownloadObject : ResponseBase
    {
        public string NombreArchivo { get; set; }
        public string NombrePagina { get; set; }
        public byte[] Archivo { get; set; }
    }
}
