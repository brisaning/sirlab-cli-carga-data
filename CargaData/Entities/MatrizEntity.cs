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
    [Table("DMNSTRCN_T003_MATRIZ", Schema = "ADMINISTRACION")]
    public class MatrizEntity
    {
        [Key]
        [Column("A003_IDMATRIZ", TypeName = "int")]
        public int IdMatriz { get; set; }

        [Column("A003_DESCRIPCION", TypeName = "Varchar(100)")]
        public string Descripcion { get; set; } = string.Empty;

        [Column("A003_ACREDITACIONAUTORIZACION", TypeName = "int")]
        public int AcreditacionAutorizacion { get; set; }


        private DateTime _Fechacreacion;

        [Column("FECHACREACION")]
        public DateTime FechaCreacion
        {
            get { return _Fechacreacion; }
            set { _Fechacreacion = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
        }

        [Column("USUARIOCREACION", TypeName = "Varchar(100)")]
        public string UsuarioCreacion { get; set; } = string.Empty;

        [Column("USUARIOMODIFICACION", TypeName = "Varchar(100)")]
        public string UsuarioModificacion { get; set; } = string.Empty;

        private DateTime _FechaModificacion;

        [Column("FECHAMODIFICACION")]
        public DateTime FechaModificacion
        {
            get { return _FechaModificacion; }
            set { _FechaModificacion = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
        }
    }
}