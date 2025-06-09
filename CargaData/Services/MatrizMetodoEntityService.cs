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
    public class MatrizMetodoEntityService : IMatrizMetodoEntityInterface
    {
        private readonly AplicacionDBcontext _context;

        public MatrizMetodoEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<MatrizMetodoDTO> GetMatrizMetodoByIdAsync(int id)
        {
            MatrizMetodoDTO Result = new();
            try
            {
                MatrizMetodoEntity tmp = await _context.MatrizMetodoEntity.FindAsync(id);

                if (tmp != null)
                {
                    Result.IdMatrizMetodo = tmp.IdMatrizMetodo;
                    Result.IdMatrizTecnica = tmp.IdMatrizTecnica;
                    Result.IdMetodo = tmp.IdMetodo;
                    Result.FechaCreacion = tmp.FechaCreacion;
                    Result.FechaModificacion = tmp.FechaModificacion;

                    Result.Error = false;
                    Result.Message = "Matriz Método encontrada correctamente.";
                }
                else
                {
                    Result.Error = true;
                    Result.Message = "Matriz Método no encontrada.";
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
                Result.Message = ex.InnerException.Message;
            }
            return Result;
        }

        public async Task<MatrizMetodoListDTO> GetAllMatricesMetodosAsync()
        {
            MatrizMetodoListDTO Result = new();
            try
            {
                List<MatrizMetodoEntity> tmp = await _context.MatrizMetodoEntity.ToListAsync();
                Result.MatricesMetodo = tmp;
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

        public async Task<MatrizMetodoDTO> PostMatrizMetodoAsync(MatrizMetodoEntity matrizMetodoEntity)
        {
            MatrizMetodoDTO Result = new();
            try
            {
                _context.MatrizMetodoEntity.Add(matrizMetodoEntity);
                await _context.SaveChangesAsync();

                Result.IdMatrizMetodo = matrizMetodoEntity.IdMatrizMetodo;
                Result.IdMatrizTecnica = matrizMetodoEntity.IdMatrizTecnica;
                Result.IdMetodo = matrizMetodoEntity.IdMetodo;
                Result.FechaCreacion = matrizMetodoEntity.FechaCreacion;
                Result.FechaModificacion = matrizMetodoEntity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Matriz Método creada correctamente.";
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

        public async Task<MatrizMetodoListDTO> PostListMatricesMetodosAsync(List<MatrizMetodoEntity> matrizMetodoEntities)
        {
            MatrizMetodoListDTO Result = new();
            int errorCount = 0;
            List<string> errorMessages = new();
            foreach (var entity in matrizMetodoEntities)
            {
                try
                {
                    _context.MatrizMetodoEntity.Add(entity);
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

        public async Task<MatrizMetodoDTO> PutMatrizMetodoAsync(MatrizMetodoEntity matrizMetodoEntity)
        {
            MatrizMetodoDTO Result = new();
            try
            {
                var existingEntity = await _context.MatrizMetodoEntity.FindAsync(matrizMetodoEntity.IdMatrizMetodo);
                if (existingEntity == null)
                {
                    Result.Error = true;
                    Result.Message = "Matriz Método no encontrada.";
                    return Result;
                }

                existingEntity.IdMatrizTecnica = matrizMetodoEntity.IdMatrizTecnica;
                existingEntity.IdMetodo = matrizMetodoEntity.IdMetodo;
                existingEntity.FechaModificacion = DateTime.Now;

                await _context.SaveChangesAsync();

                Result.IdMatrizMetodo = existingEntity.IdMatrizMetodo;
                Result.IdMatrizTecnica = existingEntity.IdMatrizTecnica;
                Result.IdMetodo = existingEntity.IdMetodo;
                Result.FechaCreacion = existingEntity.FechaCreacion;
                Result.FechaModificacion = existingEntity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Matriz Método actualizada correctamente.";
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