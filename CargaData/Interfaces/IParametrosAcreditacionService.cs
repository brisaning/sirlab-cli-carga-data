using CargaData.Dto;
using CargaData.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CargaData.Interfaces
{
    public interface IParametrosAcreditacionService
    {
        
        Task<ParametrosAcreditacionListDTO> GetAllParametrosAcreditacionAsync();

        Task<ParametrosAcreditacionDTO> GetParametroAcreditacionByIdAsync(int id);

        Task<ParametrosAcreditacionDTO> PutParametroAcreditacionAsync(ParametrosAcreditacionEntity parametroAcreditacionEntity);

        Task<ParametrosAcreditacionDTO> PostParametroAcreditacionAsync(ParametrosAcreditacionEntity parametroAcreditacionEntity);

        Task<ParametrosAcreditacionListDTO> PostListParametrosAcreditacionAsync(List<ParametrosAcreditacionEntity> parametrosAcreditacionEntities);
    }
}