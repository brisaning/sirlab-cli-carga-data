using CargaData.Dto;
using CargaData.Dtos;
using CargaData.Entities;

namespace CargaData.Interfaces
{
    public interface IMetodoEntityInterface
    {
        Task<MetodoListDTO> GetAllMetodoAsync();

        Task<MetodoDTO> GetMetodoByIdAsync(int id);

        Task<MetodoDTO> PutMetodoAsync(MetodoEntity metodoEntity);

        Task<MetodoDTO> PostMetodoAsync(MetodoEntity metodoEntity);

        Task<MetodoListDTO> PostListMetodoAsync(List<MetodoEntity> metodoEntities);
    }
}
