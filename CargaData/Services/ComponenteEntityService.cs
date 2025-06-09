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
    public class ComponenteEntityService : IComponenteEntityInterface
    {
        private readonly AplicacionDBcontext _context;

        public ComponenteEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<ComponenteDTO> GetComponenteByIdAsync(int id)
        {
            ComponenteDTO Result = new();
            try
            {
                ComponenteEntity tmp = await _context.ComponenteEntity.FindAsync(id);
                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Componente no encontrado.";
                    return Result;
                }

                Result.IdComponente = tmp.IdComponente;
                Result.Descripcion = tmp.Descripcion;
                Result.UsuarioCreacion = tmp.UsuarioCreacion;
                Result.UsuarioModificacion = tmp.UsuarioModificacion;
                Result.FechaCreacion = tmp.FechaCreacion;
                Result.FechaModificacion = tmp.FechaModificacion;

                Result.Error = false;
                Result.Message = "Componente encontrado correctamente.";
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

        public async Task<ComponenteListDTO> GetAllComponentesAsync()
        {
            ComponenteListDTO Result = new();
            try
            {
                List<ComponenteEntity> tmp = await _context.ComponenteEntity.ToListAsync();
                Result.Componentes = tmp;
                Result.Error = false;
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

        public async Task<ComponenteDTO> PostComponenteAsync(ComponenteEntity componenteEntity)
        {
            ComponenteDTO Result = new();
            try
            {
                _context.ComponenteEntity.Add(componenteEntity);
                await _context.SaveChangesAsync();

                Result.IdComponente = componenteEntity.IdComponente;
                Result.Descripcion = componenteEntity.Descripcion;
                Result.UsuarioCreacion = componenteEntity.UsuarioCreacion;
                Result.UsuarioModificacion = componenteEntity.UsuarioModificacion;
                Result.FechaCreacion = componenteEntity.FechaCreacion;
                Result.FechaModificacion = componenteEntity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Componente creado correctamente.";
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

        public async Task<ComponenteListDTO> PostListComponentesAsync(List<ComponenteEntity> componenteEntities)
        {
            ComponenteListDTO Result = new();
            int error = 0;
            List<string> errorMessages = new();
            foreach (ComponenteEntity item in componenteEntities)
            {
                try
                {
                    _context.ComponenteEntity.Add(item);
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
            else
            {
                Result.Error = false;
                Result.Message = "Todos los componentes se guardaron correctamente.";
            }

            return Result;
        }

        public async Task<ComponenteDTO> PutComponenteAsync(ComponenteEntity componenteEntity)
        {
            ComponenteDTO Result = new();
            try
            {
                ComponenteEntity tmp = await _context.ComponenteEntity.FindAsync(componenteEntity.IdComponente);
                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Componente no encontrado.";
                    return Result;
                }

                tmp.Descripcion = componenteEntity.Descripcion;
                tmp.UsuarioModificacion = componenteEntity.UsuarioModificacion;
                tmp.FechaModificacion = DateTime.Now;

                _context.Entry(tmp).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                Result.IdComponente = tmp.IdComponente;
                Result.Descripcion = tmp.Descripcion;
                Result.UsuarioCreacion = tmp.UsuarioCreacion;
                Result.UsuarioModificacion = tmp.UsuarioModificacion;
                Result.FechaCreacion = tmp.FechaCreacion;
                Result.FechaModificacion = tmp.FechaModificacion;

                Result.Error = false;
                Result.Message = "Componente actualizado correctamente.";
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
