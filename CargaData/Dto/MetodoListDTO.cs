using CargaData.Entities;
using System.Collections.Generic;

namespace CargaData.Dto
{
    public class MetodoListDTO : ResponseBase
    {
        public List<MetodoEntity> Metodos { get; set; }
    }
}
