using CargaData.Context;
using CargaData.Dto;
using CargaData.Dtos;
using CargaData.Entities;
using CargaData.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CargaData.Services
{
    public class EquivalenciaEntityService : IEquivalenciaEntityInterface
    {
        private readonly AplicacionDBcontext _context;

        public EquivalenciaEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<EquivalenciaDTO> GetEquivalenciaByIdAsync(int id)
        {
            EquivalenciaDTO Result = new();
            try
            {
                EquivalenciaEntity tmp = await _context.EquivalenciaEntity.FindAsync(id);

                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Equivalencia no encontrada.";
                    return Result;
                }

                Result.IdEquivalencia = tmp.IdEquivalencia;
                Result.Descripcion = tmp.Descripcion;
                Result.UsuarioCreacion = tmp.UsuarioCreacion;
                Result.UsuarioModificacion = tmp.UsuarioModificacion;
                Result.FechaCreacion = tmp.FechaCreacion;
                Result.FechaModificacion = tmp.FechaModificacion;

                Result.Error = false;
                Result.Message = "Equivalencia encontrada correctamente.";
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

        public async Task<EquivalenciaListDTO> GetAllEquivalenciasAsync()
        {
            EquivalenciaListDTO Result = new();
            try
            {
                List<EquivalenciaEntity> tmp = await _context.EquivalenciaEntity.ToListAsync();
                if (tmp.Count > 0)
                {
                    Result.Equivalencias = tmp;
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

        public async Task<EquivalenciaDTO> PostEquivalenciaAsync(EquivalenciaEntity entity)
        {
            EquivalenciaDTO Result = new();
            try
            {
                _context.EquivalenciaEntity.Add(entity);
                await _context.SaveChangesAsync();

                Result.IdEquivalencia = entity.IdEquivalencia;
                Result.Descripcion = entity.Descripcion;
                Result.UsuarioCreacion = entity.UsuarioCreacion;
                Result.UsuarioModificacion = entity.UsuarioModificacion;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Equivalencia creada correctamente.";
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

        public async Task<EquivalenciaListDTO> PostListEquivalenciasAsync(List<EquivalenciaEntity> entities)
        {
            EquivalenciaListDTO Result = new();
            int error = 0;
            List<string> errorMessages = new();

            foreach (var item in entities)
            {
                try
                {
                    _context.EquivalenciaEntity.Add(item);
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

        public async Task<EquivalenciaDTO> PutEquivalenciaAsync(EquivalenciaEntity entity)
        {
            EquivalenciaDTO Result = new();

            try
            {
                EquivalenciaEntity tmp = await _context.EquivalenciaEntity.FindAsync(entity.IdEquivalencia);
                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Equivalencia no encontrada.";
                    return Result;
                }

                entity.FechaModificacion = DateTime.Now;
                entity.Descripcion = tmp.Descripcion != entity.Descripcion ? entity.Descripcion : tmp.Descripcion;

                _context.Entry(entity).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                Result.IdEquivalencia = entity.IdEquivalencia;
                Result.Descripcion = entity.Descripcion;
                Result.UsuarioCreacion = entity.UsuarioCreacion;
                Result.UsuarioModificacion = entity.UsuarioModificacion;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Equivalencia actualizada correctamente.";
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
