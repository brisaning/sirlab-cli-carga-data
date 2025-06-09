using CargaData.Dto;
using CargaData.Dtos;
using CargaData.Entities;

namespace CargaData.Interfaces
{
    public interface IEquivalenciaEntityInterface
    {
        Task<EquivalenciaDTO> GetEquivalenciaByIdAsync(int id);

        Task<EquivalenciaListDTO> GetAllEquivalenciasAsync();

        Task<EquivalenciaDTO> PostEquivalenciaAsync(EquivalenciaEntity equivalenciaEntity);

        Task<EquivalenciaDTO> PutEquivalenciaAsync(EquivalenciaEntity equivalenciaEntity);

        Task<EquivalenciaListDTO> PostListEquivalenciasAsync(List<EquivalenciaEntity> equivalencias);
    }
}
