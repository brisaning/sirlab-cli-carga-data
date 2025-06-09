namespace CargaData.Dto
{
    public class MatrizMetodoDTO : ResponseBase
    {
        public int IdMatrizMetodo { get; set; }

        public long IdMatrizTecnica { get; set; }

        public long IdMetodo { get; set; }

        public string UsuarioCreacion { get; set; } = string.Empty;

        public string UsuarioModificacion { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; }

        public DateTime FechaModificacion { get; set; }
    }
}