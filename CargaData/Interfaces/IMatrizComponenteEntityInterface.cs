using CargaData.Dto;
using CargaData.Dtos;
using CargaData.Entities;

namespace CargaData.Interfaces
{
    public interface IMatrizComponenteEntityInterface
    {
        Task<MatrizComponenteListDTO> GetAllMatrizComponentesAsync();

        Task<MatrizComponenteDTO> GetMatrizComponenteByIdAsync(int id);

        Task<MatrizComponenteDTO> PutMatrizComponenteAsync(MatrizComponenteEntity matrizComponenteEntity);

        Task<MatrizComponenteDTO> PostMatrizComponentesAsync(MatrizComponenteEntity matrizComponenteEntity);

        Task<MatrizComponenteListDTO> PostListMatrizComponentesAsync(List<MatrizComponenteEntity> matrizComponenteEntities);
    }
}
