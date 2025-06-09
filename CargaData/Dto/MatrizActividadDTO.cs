using CargaData.Dto;
using System;

namespace CargaData.Dtos
{
    public class MatrizActividadDTO : ResponseBase
    {
        public int IdMatrizActividad { get; set; }
        public int IdMatrizComponente { get; set; }
        public int IdActividad { get; set; }
        public string UsuarioCreacion { get; set; } = string.Empty;
        public string UsuarioModificacion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}
