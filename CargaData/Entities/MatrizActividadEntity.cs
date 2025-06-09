using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargaData.Entities
{
    [ExcludeFromCodeCoverage]
    [Table("DMNSTRCN_T007_MATRIZACTIVIDAD", Schema = "ADMINISTRACION")]
    /*MatrizActividad*/
    public class MatrizActividadEntity
    {
        [Key]
        [Column("A007_IDMATRIZACTIVIDAD", TypeName = "int")]
        public int IdMatrizActividad { get; set; }

        [Column("A007_IDMATRIZCOMPONENTE", TypeName = "int")]
        public int IdMatrizComponente { get; set; }

        [Column("A007_IDACTIVIDAD", TypeName = "int")]
        public int IdActividad { get; set; }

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