using CargaData.Entities;
using System.Collections.Generic;

namespace CargaData.Dto
{
    public class MatrizListDTO : ResponseBase
    {
        public List<MatrizEntity> Matrices { get; set; }
    }
}
