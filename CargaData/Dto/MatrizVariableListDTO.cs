using CargaData.Entities;
using System.Collections.Generic;

namespace CargaData.Dto
{
    public class MatrizVariableListDTO : ResponseBase
    {
        public List<MatrizVariableEntity> MatrizVariables { get; set; }
    }
}