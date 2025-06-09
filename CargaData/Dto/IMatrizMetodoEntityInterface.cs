using CargaData.Dto;
using CargaData.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CargaData.Interfaces
{
    public interface IMatrizMetodoEntityInterface
    {
        Task<MatrizMetodoListDTO> GetAllMatricesMetodosAsync();

        Task<MatrizMetodoDTO> GetMatrizMetodoByIdAsync(int id);

        Task<MatrizMetodoDTO> PutMatrizMetodoAsync(MatrizMetodoEntity matrizMetodoEntity);

        Task<MatrizMetodoDTO> PostMatrizMetodoAsync(MatrizMetodoEntity matrizMetodoEntity);

        Task<MatrizMetodoListDTO> PostListMatricesMetodosAsync(List<MatrizMetodoEntity> matrizMetodoEntities);
    }
}