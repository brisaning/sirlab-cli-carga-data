using CargaData.Dto;
using CargaData.Dtos;
using CargaData.Entities;

namespace CargaData.Interfaces
{
    public interface IMatrizActividadEntityInterface
    {
        Task<MatrizActividadListDTO> GetAllMatrizActividadAsync();

        Task<MatrizActividadDTO> GetMatrizActividadByIdAsync(int id);

        Task<MatrizActividadDTO> PutMatrizActividadAsync(MatrizActividadEntity matrizActividadEntity);

        Task<MatrizActividadDTO> PostMatrizActividadAsync(MatrizActividadEntity matrizActividadEntity);

        Task<MatrizActividadListDTO> PostListMatrizActividadAsync(List<MatrizActividadEntity> matrizActividadEntities);
    }
}
