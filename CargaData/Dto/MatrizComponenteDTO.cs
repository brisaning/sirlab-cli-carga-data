using CargaData.Dto;
using System;

namespace CargaData.Dtos
{
    public class MatrizComponenteDTO : ResponseBase
    {
        public int IdMatrizComponente { get; set; }
        public int IdMatriz { get; set; }
        public int IdComponente { get; set; }
        public string UsuarioCreacion { get; set; } = string.Empty;
        public string UsuarioModificacion { get; set; } = string.Empty;
        public DateTime? FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}
