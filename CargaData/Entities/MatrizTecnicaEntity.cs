using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace CargaData.Entities
{
    [ExcludeFromCodeCoverage]
    [Table("DMNSTRCN_T013_MATRIZTECNICA", Schema = "ADMINISTRACION")]
    public class MatrizTecnicaEntity
    {
        [Key]
        [Column("A013_IDMATRIZTECNICA", TypeName = "serial4")]
        public int IdMatrizTecnica { get; set; }

        [Column("A013_IDMATRIZVARIABLE", TypeName = "int8")]
        public long IdMatrizVariable { get; set; }

        [Column("A013_IDTECNICA", TypeName = "int8")]
        public long IdTecnica { get; set; }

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