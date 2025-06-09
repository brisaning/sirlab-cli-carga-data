using CargaData.Dto;
using CargaData.Dtos;
using CargaData.Entities;

namespace CargaData.Interfaces
{
    public interface IMatrizEntityInterface
    {
        Task<MatrizListDTO> GetAllMatrizAsync();

        Task<MatrizDTO> GetMatrizByIdAsync(int id);

        Task<MatrizDTO> PutMatrizAsync(MatrizEntity matrizEntity);

        Task<MatrizDTO> PostMatrizAsync(MatrizEntity matrizEntity);

        Task<MatrizListDTO> PostListMatrizAsync(List<MatrizEntity> matrizEntities);
    }
}
