using CargaData.Dto;
using CargaData.Dtos;
using CargaData.Entities;

namespace CargaData.Interfaces
{
    public interface ITecnicaEntityInterface
    {
        Task<TecnicaListDTO> GetAllTecnicasAsync();

        Task<TecnicaDTO> GetTecnicaByIdAsync(int id);

        Task<TecnicaDTO> PutTecnicaAsync(TecnicaEntity tecnicaEntity);

        Task<TecnicaDTO> PostTecnicaAsync(TecnicaEntity tecnicaEntity);

        Task<TecnicaListDTO> PostListTecnicaAsync(List<TecnicaEntity> tecnicaEntities);
    }
}
