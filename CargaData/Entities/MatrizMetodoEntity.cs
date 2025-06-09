using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace CargaData.Entities
{
    [ExcludeFromCodeCoverage]
    [Table("DMNSTRCN_T015_MATRIZMETODO", Schema = "ADMINISTRACION")]
    public class MatrizMetodoEntity
    {
        [Key]
        [Column("A015_IDMATRIZMETODO", TypeName = "serial4")]
        public int IdMatrizMetodo { get; set; }

        [Column("A015_IDMATRIZTECNICA", TypeName = "int8")]
        public long IdMatrizTecnica { get; set; }

        [Column("A015_IDMETODO", TypeName = "int8")]
        public long IdMetodo { get; set; }

        private DateTime _FechaCreacion;

        [Column("FECHACREACION", TypeName = "timestamptz")]
        public DateTime FechaCreacion
        {
            get { return _FechaCreacion; }
            set { _FechaCreacion = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
        }

        [Column("USUARIOCREACION", TypeName = "bpchar(100)")]
        public string UsuarioCreacion { get; set; } = string.Empty;

        private DateTime _FechaModificacion;

        [Column("FECHAMODIFICACION", TypeName = "timestamptz")]
        public DateTime FechaModificacion
        {
            get { return _FechaModificacion; }
            set { _FechaModificacion = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
        }

        [Column("USUARIOMODIFICACION", TypeName = "bpchar(100)")]
        public string UsuarioModificacion { get; set; } = string.Empty;
    }
}