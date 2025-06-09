using CargaData.Context;
using CargaData.Dto;
using CargaData.Entities;
using CargaData.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CargaData.Services
{
    public class MatrizTecnicaEntityService : IMatrizTecnicaEntityInterface
    {
        private readonly AplicacionDBcontext _context;

        public MatrizTecnicaEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<MatrizTecnicaDTO> GetMatrizTecnicaByIdAsync(int id)
        {
            MatrizTecnicaDTO Result = new();
            try
            {
                MatrizTecnicaEntity tmp = await _context.MatrizTecnicaEntity.FindAsync(id);

                if (tmp != null)
                {
                    Result.IdMatrizTecnica = tmp.IdMatrizTecnica;
                    Result.IdMatrizVariable = tmp.IdMatrizVariable;
                    Result.IdTecnica = tmp.IdTecnica;
                    Result.FechaCreacion = tmp.FechaCreacion;
                    Result.FechaModificacion = tmp.FechaModificacion;

                    Result.Error = false;
                    Result.Message = "Matriz Técnica encontrada correctamente.";
                }
                else
                {
                    Result.Error = true;
                    Result.Message = "Matriz Técnica no encontrada.";
                }
            }
            catch (PostgresException pgEx)
            {
                Result.Error = true;
                Result.Message = pgEx.Message;
            }
            catch (Exception ex)
            {
                Result.Error = true;
                Result.Message = ex.Message;
            }
            return Result;
        }

        public async Task<MatrizTecnicaListDTO> GetAllMatricesTecnicasAsync()
        {
            MatrizTecnicaListDTO Result = new();
            try
            {
                List<MatrizTecnicaEntity> tmp = await _context.MatrizTecnicaEntity.ToListAsync();
                Result.MatricesTecnica = tmp;
            }
            catch (PostgresException pgEx)
            {
                Result.Error = true;
                Result.Message = pgEx.Message;
            }
            catch (Exception ex)
            {
                Result.Error = true;
                Result.Message = ex.Message;
            }
            return Result;
        }

        public async Task<MatrizTecnicaDTO> PostMatrizTecnicaAsync(MatrizTecnicaEntity matrizTecnicaEntity)
        {
            MatrizTecnicaDTO Result = new();
            try
            {
                _context.MatrizTecnicaEntity.Add(matrizTecnicaEntity);
                await _context.SaveChangesAsync();

                Result.IdMatrizTecnica = matrizTecnicaEntity.IdMatrizTecnica;
                Result.IdMatrizVariable = matrizTecnicaEntity.IdMatrizVariable;
                Result.IdTecnica = matrizTecnicaEntity.IdTecnica;
                Result.FechaCreacion = matrizTecnicaEntity.FechaCreacion;
                Result.FechaModificacion = matrizTecnicaEntity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Matriz Técnica creada correctamente.";
            }
            catch (PostgresException pgEx)
            {
                Result.Error = true;
                Result.Message = pgEx.Message;
            }
            catch (Exception ex)
            {
                Result.Error = true;
                Result.Message = ex.InnerException.Message;
            }
            return Result;
        }

        public async Task<MatrizTecnicaListDTO> PostListMatricesTecnicasAsync(List<MatrizTecnicaEntity> matrizTecnicaEntities)
        {
            MatrizTecnicaListDTO Result = new();
            int errorCount = 0;
            List<string> errorMessages = new();
            foreach (var entity in matrizTecnicaEntities)
            {
                try
                {
                    _context.MatrizTecnicaEntity.Add(entity);
                    await _context.SaveChangesAsync();
                }
                catch (PostgresException pgEx)
                {
                    errorCount++;
                    errorMessages.Add(pgEx.Message);
                }
                catch (Exception ex)
                {
                    errorCount++;
                    errorMessages.Add(ex.Message);
                }
            }
            if (errorCount > 0)
            {
                Result.Error = true;
                Result.Message = string.Join("\n", errorMessages);
            }
            return Result;
        }

        public async Task<MatrizTecnicaDTO> PutMatrizTecnicaAsync(MatrizTecnicaEntity matrizTecnicaEntity)
        {
            MatrizTecnicaDTO Result = new();
            try
            {
                var existingEntity = await _context.MatrizTecnicaEntity.FindAsync(matrizTecnicaEntity.IdMatrizTecnica);
                if (existingEntity == null)
                {
                    Result.Error = true;
                    Result.Message = "Matriz Técnica no encontrada.";
                    return Result;
                }

                existingEntity.IdMatrizVariable = matrizTecnicaEntity.IdMatrizVariable;
                existingEntity.IdTecnica = matrizTecnicaEntity.IdTecnica;
                existingEntity.FechaModificacion = DateTime.Now;

                await _context.SaveChangesAsync();

                Result.IdMatrizTecnica = existingEntity.IdMatrizTecnica;
                Result.IdMatrizVariable = existingEntity.IdMatrizVariable;
                Result.IdTecnica = existingEntity.IdTecnica;
                Result.FechaCreacion = existingEntity.FechaCreacion;
                Result.FechaModificacion = existingEntity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Matriz Técnica actualizada correctamente.";
            }
            catch (PostgresException pgEx)
            {
                Result.Error = true;
                Result.Message = pgEx.Message;
            }
            catch (Exception ex)
            {
                Result.Error = true;
                Result.Message = ex.Message;
            }
            return Result;
        }
    }
}