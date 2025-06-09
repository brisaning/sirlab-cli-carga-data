using CargaData.Entities;
using System.Collections.Generic;

namespace CargaData.Dto
{
    public class MatrizTecnicaListDTO : ResponseBase
    {
        public List<MatrizTecnicaEntity> MatricesTecnica { get; set; }
    }
}