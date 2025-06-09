using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CargaData.Entities
{
    [Table("DMNSTRCN_T018_PARAMETROSACREDITACION", Schema = "ADMINISTRACION")]
    public class ParametrosAcreditacionEntity
    {
        [Key]
        [Column("A018_IDPARAMETROSACREDITACION", TypeName = "int")]
        public int IdParametrosAcreditacion { get; set; }

        [Column("A018_IDMATRIZ", TypeName = "bigint")]
        public long IdMatriz { get; set; }

        [Column("A018_IDCOMPONENTE", TypeName = "bigint")]
        public long IdComponente { get; set; }

        [Column("A018_IDACTIVIDAD", TypeName = "bigint")]
        public long IdActividad { get; set; }

        [Column("A018_IDGRUPO", TypeName = "bigint")]
        public long IdGrupo { get; set; }

        [Column("A018_IDVARIABLE", TypeName = "bigint")]
        public long IdVariable { get; set; }

        [Column("A018_IDTECNICA", TypeName = "bigint")]
        public long IdTecnica { get; set; }

        [Column("A018_IDMETODO", TypeName = "bigint")]
        public long IdMetodo { get; set; }

        [Column("A018_IDEQUIVALENCIA", TypeName = "bigint")]

        public long IdEquivalencia { get; set; }
    }
}
