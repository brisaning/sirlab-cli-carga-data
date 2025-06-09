using CargaData.Dto;
using CargaData.Entities;

namespace CargaData.Interfaces
{
    public interface IGrupoEntityInterface
    {
        Task<GrupoListDTO> GetAllGruposAsync();

        Task<GrupoDTO> GetGrupoByIdAsync(int id);

        Task<GrupoDTO> PutGrupoAsync(GrupoEntity grupoEntity);

        Task<GrupoDTO> PostGrupoAsync(GrupoEntity grupoEntity);

        Task<GrupoListDTO> PostListGruposAsync(List<GrupoEntity> grupoEntities);
    }
}
