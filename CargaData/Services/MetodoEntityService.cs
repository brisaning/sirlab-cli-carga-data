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
    public class MetodoEntityService : IMetodoEntityInterface
    {
        private readonly AplicacionDBcontext _context;

        public MetodoEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<MetodoDTO> GetMetodoByIdAsync(int id)
        {
            MetodoDTO Result = new();
            try
            {
                var tmp = await _context.MetodoEntity.FindAsync(id);

                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Método no encontrado.";
                    return Result;
                }

                Result.IdMetodo = tmp.IdMetodo;
                Result.Descripcion = tmp.Descripcion;
                Result.UsuarioCreacion = tmp.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = tmp.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = tmp.FechaCreacion;
                Result.FechaModificacion = tmp.FechaModificacion;

                Result.Error = false;
                Result.Message = "Método encontrado correctamente.";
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

        public async Task<MetodoListDTO> GetAllMetodoAsync()
        {
            MetodoListDTO Result = new();
            try
            {
                List<MetodoEntity> tmp = await _context.MetodoEntity.ToListAsync();
                if (tmp.Count > 0)
                {
                    Result.Metodos = tmp;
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

        public async Task<MetodoDTO> PostMetodoAsync(MetodoEntity entity)
        {
            MetodoDTO Result = new();
            try
            {
                _context.MetodoEntity.Add(entity);
                await _context.SaveChangesAsync();

                Result.IdMetodo = entity.IdMetodo;
                Result.Descripcion = entity.Descripcion;
                Result.UsuarioCreacion = entity.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = entity.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Método creado correctamente.";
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

        public async Task<MetodoListDTO> PostListMetodoAsync(List<MetodoEntity> entities)
        {
            MetodoListDTO Result = new();
            int error = 0;
            List<string> errorMessages = new();

            foreach (var item in entities)
            {
                try
                {
                    _context.MetodoEntity.Add(item);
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

        public async Task<MetodoDTO> PutMetodoAsync(MetodoEntity entity)
        {
            MetodoDTO Result = new();

            try
            {
                var tmp = await _context.MetodoEntity.FindAsync(entity.IdMetodo);
                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Método no encontrado.";
                    return Result;
                }

                entity.FechaModificacion = DateTime.Now;
                entity.UsuarioModificacion = entity.UsuarioModificacion ?? tmp.UsuarioModificacion;

                _context.Entry(entity).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                Result.IdMetodo = entity.IdMetodo;
                Result.Descripcion = entity.Descripcion;
                Result.UsuarioCreacion = entity.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = entity.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Método actualizado correctamente.";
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
