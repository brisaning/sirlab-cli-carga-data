using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace CargaData.Entities
{
    [ExcludeFromCodeCoverage]
    [Table("DMNSTRCN_T008_GRUPO", Schema = "ADMINISTRACION")]
    public class GrupoEntity
    {
        [Key]
        [Column("A008_IDGRUPO", TypeName = "int")]
        public int IdGrupo { get; set; }

        [Column("A008_DESCRIPCION", TypeName = "bpchar(100)")]
        public string Descripcion { get; set; } = string.Empty;

        [Column("USUARIOCREACION", TypeName = "bpchar(100)")]
        public string UsuarioCreacion { get; set; } = string.Empty;

        [Column("USUARIOMODIFICACION", TypeName = "bpchar(100)")]
        public string UsuarioModificacion { get; set; } = string.Empty;

        private DateTime _FechaCreacion;

        [Column("FECHACREACION", TypeName = "timestamptz")]
        public DateTime FechaCreacion
        {
            get { return _FechaCreacion; }
            set { _FechaCreacion = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
        }

        private DateTime _FechaModificacion;

        [Column("FECHAMODIFICACION", TypeName = "timestamptz")]
        public DateTime FechaModificacion
        {
            get { return _FechaModificacion; }
            set { _FechaModificacion = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
        }
    }
}