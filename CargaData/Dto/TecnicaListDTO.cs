using CargaData.Entities;
using System.Collections.Generic;

namespace CargaData.Dto
{
    public class TecnicaListDTO : ResponseBase
    {
        public List<TecnicaEntity> Tecnicas { get; set; }
    }
}
