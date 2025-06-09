using CargaData.Dto;
using CargaData.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CargaData.Interfaces
{
    public interface IMatrizVariableEntityInterface
    {
        Task<MatrizVariableListDTO> GetAllMatrizVariablesAsync();

        Task<MatrizVariableDTO> GetMatrizVariableByIdAsync(int id);

        Task<MatrizVariableDTO> PutMatrizVariableAsync(MatrizVariableEntity matrizVariableEntity);

        Task<MatrizVariableDTO> PostMatrizVariableAsync(MatrizVariableEntity matrizVariableEntity);

        Task<MatrizVariableListDTO> PostListMatrizVariablesAsync(List<MatrizVariableEntity> matrizVariableEntities);
    }
}