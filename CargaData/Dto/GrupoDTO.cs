namespace CargaData.Dto
{
    public class GrupoDTO : ResponseBase
    {
        public int IdGrupo { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public string UsuarioCreacion { get; set; } = string.Empty;

        public string UsuarioModificacion { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; }

        public DateTime FechaModificacion { get; set; }
    }
}
