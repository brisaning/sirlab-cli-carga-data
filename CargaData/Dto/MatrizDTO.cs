using CargaData.Dto;
using System;

namespace CargaData.Dtos
{
    public class MatrizDTO : ResponseBase
    {
        public int IdMatriz { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public int AcreditacionAutorizacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string UsuarioCreacion { get; set; } = string.Empty;
        public string UsuarioModificacion { get; set; } = string.Empty;
        public DateTime FechaModificacion { get; set; }
    }
}
