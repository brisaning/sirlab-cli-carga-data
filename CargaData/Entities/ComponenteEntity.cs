using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace CargaData.Entities
{
    [ExcludeFromCodeCoverage]
    [Table("DMNSTRCN_T004_COMPONENTE", Schema = "ADMINISTRACION")]
    public class ComponenteEntity
    {
        [Key]
        [Column("A004_IDCOMPONENTE", TypeName = "int")]
        public int IdComponente { get; set; }

        [Column("A004_DESCRIPCION", TypeName = "Varchar(100)")]
        public string Descripcion { get; set; } = string.Empty;

        [Column("USUARIOCREACION", TypeName = "Varchar(100)")]
        public string UsuarioCreacion { get; set; } = string.Empty;

        [Column("USUARIOMODIFICACION", TypeName = "Varchar(100)")]
        public string UsuarioModificacion { get; set; } = string.Empty;

        private DateTime _FechaCreacion;

        [Column("FECHACREACION", TypeName = "datetime2")]
        public DateTime FechaCreacion
        {
            get { return _FechaCreacion; }
            set { _FechaCreacion = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
        }

        private DateTime _FechaModificacion;

        [Column("FECHAMODIFICACION", TypeName = "datetime2")]
        public DateTime FechaModificacion
        {
            get { return _FechaModificacion; }
            set { _FechaModificacion = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
        }
    }
}