using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace CargaData.Entities
{
    [ExcludeFromCodeCoverage]
    [Table("DMNSTRCN_T006_ACTIVIDAD", Schema = "ADMINISTRACION")]
    public class ActividadEntity
    {
        [Key]
        [Column("A006_IDACTIVIDAD", TypeName = "int")]
        public int IdActividad { get; set; }

        [Column("A006_DESCRIPCION", TypeName = "Varchar(100)")]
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