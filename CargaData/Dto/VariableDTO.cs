using CargaData.Dto;
using System;

namespace CargaData.Dtos
{
    public class VariableDTO : ResponseBase
    {
        public int IdVariable { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public string UsuarioCreacion { get; set; } = string.Empty;
        public string UsuarioModificacion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}
