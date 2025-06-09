using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargaData.Entities
{
    [Table("DMNSTRCN_T011_MATRIZVARIABLE", Schema = "ADMINISTRACION")]
    public class MatrizVariableEntity
    {
        [Key]
        [Column("A011_IDMATRIZVARIABLE", TypeName = "int")]
        public int IdMatrizVariable { get; set; }

        [Column("A011_IDMATRIZGRUPO", TypeName = "int")]
        public int IdMatrizGrupo { get; set; }

        [Column("A011_IDVARIABLE", TypeName = "int")]
        public int IdVariable { get; set; }

        [Column("A011_VALORCONSTANTE", TypeName = "int")]
        public int ValorConstante { get; set; }

        private DateTime _Fechacreacion;

        [Column("FECHACREACION")]
        public DateTime FechaCreacion
        {
            get { return _Fechacreacion; }
            set { _Fechacreacion = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
        }

        [Column("USUARIOCREACION", TypeName = "varchar(100)")]
        public string UsuarioCreacion { get; set; } = string.Empty;

        private DateTime _FechaModificacion;

        [Column("FECHAMODIFICACION")]
        public DateTime FechaModificacion
        {
            get { return _FechaModificacion; }
            set { _FechaModificacion = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
        }

        [Column("USUARIOMODIFICACION", TypeName = "varchar(100)")]
        public string UsuarioModificacion { get; set; } = string.Empty;

        [Column("A011_AGRUPADO")]
        public bool Agrupado { get; set; }
    }
}