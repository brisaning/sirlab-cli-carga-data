using CargaData.Dto;
using CargaData.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CargaData.Interfaces
{
    public interface IMatrizTecnicaEntityInterface
    {
        Task<MatrizTecnicaListDTO> GetAllMatricesTecnicasAsync();

        Task<MatrizTecnicaDTO> GetMatrizTecnicaByIdAsync(int id);

        Task<MatrizTecnicaDTO> PutMatrizTecnicaAsync(MatrizTecnicaEntity matrizTecnicaEntity);

        Task<MatrizTecnicaDTO> PostMatrizTecnicaAsync(MatrizTecnicaEntity matrizTecnicaEntity);

        Task<MatrizTecnicaListDTO> PostListMatricesTecnicasAsync(List<MatrizTecnicaEntity> matrizTecnicaEntities);
    }
}