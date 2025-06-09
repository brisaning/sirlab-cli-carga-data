using CargaData.Entities;
using System.Collections.Generic;

namespace CargaData.Dto
{
    public class MatrizGrupoListDTO : ResponseBase
    {
        public List<MatrizGrupoEntity> MatrizGrupos { get; set; }
    }
}