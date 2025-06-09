namespace CargaData.Dto
{
    public class MatrizVariableDTO : ResponseBase
    {
        public int IdMatrizVariable { get; set; }

        public int IdMatrizGrupo { get; set; }

        public int IdVariable { get; set; }

        public int ValorConstante { get; set; }

        public DateTime FechaCreacion { get; set; }

        public string UsuarioCreacion { get; set; } = string.Empty;

        public DateTime FechaModificacion { get; set; }

        public string UsuarioModificacion { get; set; } = string.Empty;

        public bool Agrupado { get; set; }
    }
}