using CargaData.Entities;
using System.Collections.Generic;

namespace CargaData.Dto
{
    public class MatrizActividadListDTO : ResponseBase
    {
        public List<MatrizActividadEntity> MatrizActividades { get; set; }
    }
}
