using CargaData.Dto;
using CargaData.Dtos;
using CargaData.Entities;

namespace CargaData.Interfaces
{
    public interface IVariableEntityInterface
    {
        Task<VariableListDTO> GetAllVariablesAsync();

        Task<VariableDTO> GetVariableByIdAsync(int id);

        Task<VariableDTO> PutVariableAsync(VariableEntity variableEntity);

        Task<VariableDTO> PostVariableAsync(VariableEntity variableEntity);

        Task<VariableListDTO> PostListVariableAsync(List<VariableEntity> variableEntities);
    }
}
