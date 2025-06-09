using CargaData.Entities;
using System.Collections.Generic;

namespace CargaData.Dto
{
    public class EquivalenciaListDTO : ResponseBase
    {
        public List<EquivalenciaEntity> Equivalencias { get; set; }
    }
}
