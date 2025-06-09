using CargaData.Dto;
using CargaData.Dtos;
using CargaData.Entities;

namespace CargaData.Interfaces
{
    public interface IComponenteEntityInterface
    {
        Task<ComponenteListDTO> GetAllComponentesAsync();

        Task<ComponenteDTO> GetComponenteByIdAsync(int id);

        Task<ComponenteDTO> PutComponenteAsync(ComponenteEntity componenteEntity);

        Task<ComponenteDTO> PostComponenteAsync(ComponenteEntity componenteEntity);

        Task<ComponenteListDTO> PostListComponentesAsync(List<ComponenteEntity> componenteEntities);
    }
}
