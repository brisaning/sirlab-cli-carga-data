using CargaData.Dto;
using CargaData.Dtos;
using CargaData.Entities;

namespace CargaData.Interfaces
{
    public interface IMatrizGrupoEntityInterface
    {
        Task<MatrizGrupoListDTO> GetAllMatrizGrupoAsync();

        Task<MatrizGrupoDTO> GetMatrizGrupoByIdAsync(int id);

        Task<MatrizGrupoDTO> PutMatrizGrupoAsync(MatrizGrupoEntity matrizGrupoEntity);

        Task<MatrizGrupoDTO> PostMatrizGrupoAsync(MatrizGrupoEntity matrizGrupoEntity);

        Task<MatrizGrupoListDTO> PostListMatrizGrupoAsync(List<MatrizGrupoEntity> matrizGrupoEntities);
    }
}
