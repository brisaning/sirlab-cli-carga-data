using CargaData.Entities;
using System.Collections.Generic;

namespace CargaData.Dto
{
    public class MatrizComponenteListDTO : ResponseBase
    {
        public List<MatrizComponenteEntity> MatrizComponentes { get; set; }
    }
}
