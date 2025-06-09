using CargaData.Entities;

namespace CargaData.Dto
{
    public class GrupoListDTO : ResponseBase
    {
        public List<GrupoEntity> Grupos { get; set; }
    }
}