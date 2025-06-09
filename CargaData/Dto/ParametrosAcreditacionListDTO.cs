using CargaData.Entities;
using System.Collections.Generic;

namespace CargaData.Dto
{
    public class ParametrosAcreditacionListDTO : ResponseBase
    {
        public List<ParametrosAcreditacionEntity> ParametrosAcreditacion { get; set; }
    }
}