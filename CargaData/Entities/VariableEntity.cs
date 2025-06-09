using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace CargaData.Entities
{
    [ExcludeFromCodeCoverage]
    [Table("DMNSTRCN_T010_VARIABLE", Schema = "ADMINISTRACION")]
    public class VariableEntity
    {
        [Key]
        [Column("A010_IDVARIABLE", TypeName = "int")]
        public int IdVariable { get; set; }

        [Column("A010_DESCRIPCION", TypeName = "Varchar(100)")]
        public string Descripcion { get; set; } = string.Empty;

        [Column("USUARIOCREACION", TypeName = "Varchar(100)")]
        public string UsuarioCreacion { get; set; } = string.Empty;

#nullable enable
        [Column("USUARIOMODIFICACION", TypeName = "Varchar(100)")]
        public string? UsuarioModificacion { get; set; } = string.Empty;

        private DateTime _FechaCreacion;

        [Column("FECHACREACION", TypeName = "datetime2")]
        public DateTime FechaCreacion
        {
            get { return _FechaCreacion; }
            set { _FechaCreacion = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
        }

        private DateTime? _FechaModificacion;

        [Column("FECHAMODIFICACION", TypeName = "datetime2")]
        public DateTime? FechaModificacion
        {
            get { return _FechaModificacion; }
            set { _FechaModificacion = value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : (DateTime?)null; }
        }
    }
}