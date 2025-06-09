namespace CargaData.Dto
{
    public class MatrizTecnicaDTO : ResponseBase
    {
        public int IdMatrizTecnica { get; set; }

        public long IdMatrizVariable { get; set; }

        public long IdTecnica { get; set; }

        public string UsuarioCreacion { get; set; } = string.Empty;

        public string UsuarioModificacion { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; }

        public DateTime FechaModificacion { get; set; }
    }
}