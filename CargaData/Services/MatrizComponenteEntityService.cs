using CargaData.Context;
using CargaData.Dto;
using CargaData.Dtos;
using CargaData.Entities;
using CargaData.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CargaData.Services
{
    public class MatrizComponenteEntityService : IMatrizComponenteEntityInterface
    {
        private readonly AplicacionDBcontext _context;

        public MatrizComponenteEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<MatrizComponenteDTO> GetMatrizComponenteByIdAsync(int id)
        {
            MatrizComponenteDTO Result = new();
            try
            {
                var tmp = await _context.MatrizComponenteEntity.FindAsync(id);

                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "MatrizComponente no encontrada.";
                    return Result;
                }

                Result.IdMatrizComponente = tmp.IdMatrizComponente;
                Result.IdMatriz = tmp.IdMatriz;
                Result.IdComponente = tmp.IdComponente;
                Result.UsuarioCreacion = tmp.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = tmp.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = tmp.FechaCreacion;
                Result.FechaModificacion = tmp.FechaModificacion;

                Result.Error = false;
                Result.Message = "MatrizComponente encontrada correctamente.";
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

        public async Task<MatrizComponenteListDTO> GetAllMatrizComponentesAsync()
        {
            MatrizComponenteListDTO Result = new();
            try
            {
                List<MatrizComponenteEntity> tmp = await _context.MatrizComponenteEntity.ToListAsync();
                if (tmp.Count > 0)
                {
                    Result.MatrizComponentes = tmp;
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

        public async Task<MatrizComponenteDTO> PostMatrizComponentesAsync(MatrizComponenteEntity entity)
        {
            MatrizComponenteDTO Result = new();
            try
            {
                _context.MatrizComponenteEntity.Add(entity);
                await _context.SaveChangesAsync();

                Result.IdMatrizComponente = entity.IdMatrizComponente;
                Result.IdMatriz = entity.IdMatriz;
                Result.IdComponente = entity.IdComponente;
                Result.UsuarioCreacion = entity.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = entity.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "MatrizComponente creada correctamente.";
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

        public async Task<MatrizComponenteListDTO> PostListMatrizComponentesAsync(List<MatrizComponenteEntity> entities)
        {
            MatrizComponenteListDTO Result = new();
            int error = 0;
            List<string> errorMessages = new();

            foreach (var item in entities)
            {
                try
                {
                    _context.MatrizComponenteEntity.Add(item);
                    await _context.SaveChangesAsync();
                }
                catch (PostgresException pgEx)
                {
                    error++;
                    errorMessages.Add(pgEx.Message);
                }
                catch (Exception ex)
                {
                    error++;
                    errorMessages.Add(ex.Message);
                }
            }

            if (error > 0)
            {
                Result.Error = true;
                Result.Message = string.Join("\n", errorMessages);
            }

            return Result;
        }

        public async Task<MatrizComponenteDTO> PutMatrizComponenteAsync(MatrizComponenteEntity entity)
        {
            MatrizComponenteDTO Result = new();

            try
            {
                var tmp = await _context.MatrizComponenteEntity.FindAsync(entity.IdMatrizComponente);
                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "MatrizComponente no encontrada.";
                    return Result;
                }

                entity.FechaModificacion = DateTime.Now;
                entity.IdMatriz = tmp.IdMatriz != entity.IdMatriz ? entity.IdMatriz : tmp.IdMatriz;
                entity.IdComponente = tmp.IdComponente != entity.IdComponente ? entity.IdComponente : tmp.IdComponente;
                entity.UsuarioModificacion = entity.UsuarioModificacion ?? tmp.UsuarioModificacion;

                _context.Entry(entity).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                Result.IdMatrizComponente = entity.IdMatrizComponente;
                Result.IdMatriz = entity.IdMatriz;
                Result.IdComponente = entity.IdComponente;
                Result.UsuarioCreacion = entity.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = entity.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "MatrizComponente actualizada correctamente.";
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
