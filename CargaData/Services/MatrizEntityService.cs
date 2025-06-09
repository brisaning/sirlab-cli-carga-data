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
    public class MatrizEntityService : IMatrizEntityInterface
    {
        private readonly AplicacionDBcontext _context;

        public MatrizEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<MatrizDTO> GetMatrizByIdAsync(int id)
        {
            MatrizDTO Result = new();
            try
            {
                var tmp = await _context.MatrizEntity.FindAsync(id);

                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Matriz no encontrada.";
                    return Result;
                }

                Result.IdMatriz = tmp.IdMatriz;
                Result.Descripcion = tmp.Descripcion;
                Result.AcreditacionAutorizacion = tmp.AcreditacionAutorizacion;
                Result.FechaCreacion = tmp.FechaCreacion;
                Result.UsuarioCreacion = tmp.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = tmp.UsuarioModificacion ?? string.Empty;
                Result.FechaModificacion = tmp.FechaModificacion;

                Result.Error = false;
                Result.Message = "Matriz encontrada correctamente.";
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

        public async Task<MatrizListDTO> GetAllMatrizAsync()
        {
            MatrizListDTO Result = new();
            try
            {
                List<MatrizEntity> tmp = await _context.MatrizEntity.ToListAsync();
                if (tmp.Count > 0)
                {
                    Result.Matrices = tmp;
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

        public async Task<MatrizDTO> PostMatrizAsync(MatrizEntity entity)
        {
            MatrizDTO Result = new();
            try
            {
                _context.MatrizEntity.Add(entity);
                await _context.SaveChangesAsync();

                Result.IdMatriz = entity.IdMatriz;
                Result.Descripcion = entity.Descripcion;
                Result.AcreditacionAutorizacion = entity.AcreditacionAutorizacion;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.UsuarioCreacion = entity.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = entity.UsuarioModificacion ?? string.Empty;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Matriz creada correctamente.";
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

        public async Task<MatrizListDTO> PostListMatrizAsync(List<MatrizEntity> entities)
        {
            MatrizListDTO Result = new();
            int error = 0;
            List<string> errorMessages = new();

            foreach (var item in entities)
            {
                try
                {
                    _context.MatrizEntity.Add(item);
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

        public async Task<MatrizDTO> PutMatrizAsync(MatrizEntity entity)
        {
            MatrizDTO Result = new();

            try
            {
                var tmp = await _context.MatrizEntity.FindAsync(entity.IdMatriz);
                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Matriz no encontrada.";
                    return Result;
                }

                entity.FechaModificacion = DateTime.Now;
                entity.Descripcion = entity.Descripcion ?? tmp.Descripcion;
                entity.AcreditacionAutorizacion = entity.AcreditacionAutorizacion != 0 ? entity.AcreditacionAutorizacion : tmp.AcreditacionAutorizacion;
                entity.UsuarioModificacion = entity.UsuarioModificacion ?? tmp.UsuarioModificacion;

                _context.Entry(entity).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                Result.IdMatriz = entity.IdMatriz;
                Result.Descripcion = entity.Descripcion;
                Result.AcreditacionAutorizacion = entity.AcreditacionAutorizacion;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.UsuarioCreacion = entity.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = entity.UsuarioModificacion ?? string.Empty;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Matriz actualizada correctamente.";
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
