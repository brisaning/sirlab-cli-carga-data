namespace CargaData.Dto
{
    public class ResponseBase
    {
        public bool Error { get; set; }
        public int CodigoError { get; set; }
        public string Message { get; set; }
        public string Description { get; set; }
    }
}
