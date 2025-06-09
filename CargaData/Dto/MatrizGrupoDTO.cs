using CargaData.Dto;
using System;

namespace CargaData.Dtos
{
    public class MatrizGrupoDTO : ResponseBase
    {
        public int IdMatrizGrupo { get; set; }
        public int IdMatrizActividad { get; set; }
        public int IdGrupo { get; set; }
        public string UsuarioCreacion { get; set; } = string.Empty;
        public string UsuarioModificacion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}
