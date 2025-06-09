using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace CargaData.Entities
{
    [ExcludeFromCodeCoverage]
    [Table("DMNSTRCN_T009_MATRIZGRUPO", Schema = "ADMINISTRACION")]
    public class MatrizGrupoEntity
    {
        [Key]
        [Column("A009_IDMATRIZGRUPO", TypeName = "int")]
        public int IdMatrizGrupo { get; set; }

        [Column("A009_IDMATRIZACTIVIDAD", TypeName = "int")]
        public int IdMatrizActividad { get; set; }

        [Column("A009_IDGRUPO", TypeName = "int")]
        public int IdGrupo { get; set; }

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

        private DateTime? _FechaModificacion;

        [Column("FECHAMODIFICACION", TypeName = "datetime2")]
        public DateTime? FechaModificacion
        {
            get { return _FechaModificacion; }
            set { _FechaModificacion = value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : (DateTime?)null; }
        }
    }
}