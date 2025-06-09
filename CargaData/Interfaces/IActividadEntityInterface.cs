using CargaData.Dto;
using CargaData.Entities;

namespace CargaData.Interfaces
{
    public interface IActividadEntityInterface
    {
        Task<ActividadListDTO> GetAllActividadesAsync();

        Task<ActividadDTO> GetActividadByIdAsync(int id);

        Task<ActividadDTO> PutActividadAsync(ActividadEntity actividadEntity);

        Task<ActividadDTO> PostActividadesAsync(ActividadEntity actividadEntities);

        Task<ActividadListDTO> PostListActividadesAsync(List<ActividadEntity> actividadEntities);

    }
}
