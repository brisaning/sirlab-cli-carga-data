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
    public class VariableEntityService : IVariableEntityInterface
    {
        private readonly AplicacionDBcontext _context;
        public VariableEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<VariableDTO> GetVariableByIdAsync(int id)
        {
            VariableDTO Result = new();
            try
            {
                VariableEntity tmp = await _context.VariableEntity.FindAsync(id);
                if (tmp != null)
                {
                    Result.IdVariable = tmp.IdVariable;
                    Result.Descripcion = tmp.Descripcion;
                    Result.UsuarioCreacion = tmp.UsuarioCreacion;
                    Result.UsuarioModificacion = tmp.UsuarioModificacion ?? string.Empty;
                    Result.FechaCreacion = tmp.FechaCreacion;
                    Result.FechaModificacion = tmp.FechaModificacion;

                    Result.Error = false;
                    Result.Message = "Variable encontrada correctamente.";
                }
                else
                {
                    Result.Error = true;
                    Result.Message = "Variable no encontrada.";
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

        public async Task<VariableListDTO> GetAllVariablesAsync()
        {
            VariableListDTO Result = new();
            try
            {
                List<VariableEntity> tmp = await _context.VariableEntity.ToListAsync();
                if (tmp.Count > 0)
                {
                    Result.Variables = tmp;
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

        public async Task<VariableDTO> PostVariableAsync(VariableEntity entity)
        {
            VariableDTO Result = new();
            try
            {
                _context.VariableEntity.Add(entity);
                await _context.SaveChangesAsync();

                Result.IdVariable = entity.IdVariable;
                Result.Descripcion = entity.Descripcion;
                Result.UsuarioCreacion = entity.UsuarioCreacion;
                Result.UsuarioModificacion = entity.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Variable creada correctamente.";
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

        public async Task<VariableListDTO> PostListVariableAsync(List<VariableEntity> entities)
        {
            VariableListDTO Result = new();
            int error = 0;
            List<string> errorMessages = new();

            foreach (var item in entities)
            {
                try
                {
                    _context.VariableEntity.Add(item);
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

        public async Task<VariableDTO> PutVariableAsync(VariableEntity entity)
        {
            VariableDTO Result = new();
            try
            {
                var tmp = await _context.VariableEntity.FindAsync(entity.IdVariable);
                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Variable no encontrada.";
                    return Result;
                }

                entity.FechaModificacion = DateTime.Now;
                entity.Descripcion = tmp.Descripcion != entity.Descripcion ? entity.Descripcion : tmp.Descripcion;

                _context.Entry(entity).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                Result.IdVariable = entity.IdVariable;
                Result.Descripcion = entity.Descripcion;
                Result.UsuarioCreacion = entity.UsuarioCreacion;
                Result.UsuarioModificacion = entity.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Variable actualizada correctamente.";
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
