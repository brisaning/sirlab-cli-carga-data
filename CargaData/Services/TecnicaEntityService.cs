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
    public class TecnicaEntityService : ITecnicaEntityInterface
    {
        private readonly AplicacionDBcontext _context;

        public TecnicaEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<TecnicaDTO> GetTecnicaByIdAsync(int id)
        {
            TecnicaDTO Result = new();
            try
            {
                TecnicaEntity tmp = await _context.TecnicaEntity.FindAsync(id);

                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Técnica no encontrada.";
                    return Result;
                }

                Result.IdTecnica = tmp.IdTecnica;
                Result.Descripcion = tmp.Descripcion;
                Result.UsuarioCreacion = tmp.UsuarioCreacion;
                Result.UsuarioModificacion = tmp.UsuarioModificacion;
                Result.FechaCreacion = tmp.FechaCreacion;
                Result.FechaModificacion = tmp.FechaModificacion;

                Result.Error = false;
                Result.Message = "Técnica encontrada correctamente.";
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

        public async Task<TecnicaListDTO> GetAllTecnicasAsync()
        {
            TecnicaListDTO Result = new();
            try
            {
                List<TecnicaEntity> tmp = await _context.TecnicaEntity.ToListAsync();
                if (tmp.Count > 0)
                {
                    Result.Tecnicas = tmp;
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

        public async Task<TecnicaDTO> PostTecnicaAsync(TecnicaEntity tecnicaEntity)
        {
            TecnicaDTO Result = new();
            try
            {
                _context.TecnicaEntity.Add(tecnicaEntity);
                await _context.SaveChangesAsync();

                Result.IdTecnica = tecnicaEntity.IdTecnica;
                Result.Descripcion = tecnicaEntity.Descripcion;
                Result.UsuarioCreacion = tecnicaEntity.UsuarioCreacion;
                Result.UsuarioModificacion = tecnicaEntity.UsuarioModificacion;
                Result.FechaCreacion = tecnicaEntity.FechaCreacion;
                Result.FechaModificacion = tecnicaEntity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Técnica creada correctamente.";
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

        public async Task<TecnicaListDTO> PostListTecnicaAsync(List<TecnicaEntity> tecnicaEntities)
        {
            TecnicaListDTO Result = new();
            int error = 0;
            List<string> errorMessages = new();

            foreach (TecnicaEntity item in tecnicaEntities)
            {
                try
                {
                    _context.TecnicaEntity.Add(item);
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

        public async Task<TecnicaDTO> PutTecnicaAsync(TecnicaEntity tecnicaEntity)
        {
            TecnicaDTO Result = new();

            try
            {
                TecnicaEntity tmp = await _context.TecnicaEntity.FindAsync(tecnicaEntity.IdTecnica);
                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Técnica no encontrada.";
                    return Result;
                }

                tecnicaEntity.FechaModificacion = DateTime.Now;
                tecnicaEntity.Descripcion = tmp.Descripcion != tecnicaEntity.Descripcion ? tecnicaEntity.Descripcion : tmp.Descripcion;

                _context.Entry(tecnicaEntity).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                Result.IdTecnica = tecnicaEntity.IdTecnica;
                Result.Descripcion = tecnicaEntity.Descripcion;
                Result.UsuarioCreacion = tecnicaEntity.UsuarioCreacion;
                Result.UsuarioModificacion = tecnicaEntity.UsuarioModificacion;
                Result.FechaCreacion = tecnicaEntity.FechaCreacion;
                Result.FechaModificacion = tecnicaEntity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Técnica actualizada correctamente usando Modified.";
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
