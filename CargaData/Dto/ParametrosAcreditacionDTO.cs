namespace CargaData.Dto
{
    public class ParametrosAcreditacionDTO : ResponseBase
    {
        public int IdParametrosAcreditacion { get; set; }

        public long IdMatriz { get; set; }

        public long IdComponente { get; set; }

        public long IdActividad { get; set; }

        public long IdGrupo { get; set; }

        public long IdVariable { get; set; }

        public long IdTecnica { get; set; }

        public long IdMetodo { get; set; }

        public long IdEquivalencia { get; set; }
    }
}
