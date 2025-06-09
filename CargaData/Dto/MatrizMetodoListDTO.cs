using CargaData.Entities;
using System.Collections.Generic;

namespace CargaData.Dto
{
    public class MatrizMetodoListDTO : ResponseBase
    {
        public List<MatrizMetodoEntity> MatricesMetodo { get; set; }
    }
}