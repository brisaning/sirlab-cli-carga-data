using CargaData.Entities;
using System.Collections.Generic;

namespace CargaData.Dto
{
    public class VariableListDTO : ResponseBase
    {
        public List<VariableEntity> Variables { get; set; }
    }
}
