using CargaData.Entities;

namespace CargaData.Dto
{
    public class ActividadListDTO : ResponseBase
    {
        public List<ActividadEntity> Actividades { get; set; }
    }
}
