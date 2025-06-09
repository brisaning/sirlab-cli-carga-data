using CargaData.Context;
using CargaData.Dto;
using CargaData.Entities;
using CargaData.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CargaData.Services
{
    public class GrupoEntityService : IGrupoEntityInterface
    {
        private readonly AplicacionDBcontext _context;
        public GrupoEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<GrupoDTO> GetGrupoByIdAsync(int id)
        {
            GrupoDTO Result = new();
            try
            {
                GrupoEntity tmp = await _context.GrupoEntity.FindAsync(id);

                Result.IdGrupo = tmp.IdGrupo;
                Result.Descripcion = tmp.Descripcion;
                Result.FechaCreacion = tmp.FechaCreacion;
                Result.FechaModificacion = tmp.FechaModificacion;

                Result.Error = false;
                Result.Message = "Grupo encontrado correctamente.";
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

        public async Task<GrupoListDTO> GetAllGruposAsync()
        {
            GrupoListDTO Result = new();
            try
            {
                List<GrupoEntity> tmp = await _context.GrupoEntity.ToListAsync();
                if (tmp.Count > 0)
                {
                    Result.Grupos = tmp;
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

        public async Task<GrupoDTO> PostGrupoAsync(GrupoEntity grupoEntity)
        {
            GrupoDTO Result = new();
            try
            {
                _context.GrupoEntity.Add(grupoEntity);
                await _context.SaveChangesAsync();

                Result.IdGrupo = grupoEntity.IdGrupo;
                Result.Descripcion = grupoEntity.Descripcion;
                Result.FechaCreacion = grupoEntity.FechaCreacion;
                Result.FechaModificacion = grupoEntity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Grupo creado correctamente.";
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

        public async Task<GrupoListDTO> PostListGruposAsync(List<GrupoEntity> grupoEntities)
        {
            GrupoListDTO Result = new();

            int error = 0;
            List<string> errorMessages = new();
            foreach (GrupoEntity item in grupoEntities)
            {
                try
                {
                    _context.GrupoEntity.Add(item);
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

        public async Task<GrupoDTO> PutGrupoAsync(GrupoEntity grupoEntity)
        {
            GrupoDTO Result = new();
            try
            {
                GrupoEntity tmp = await _context.GrupoEntity.FindAsync(grupoEntity.IdGrupo);
                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Grupo no encontrado.";
                    return Result;
                }

                grupoEntity.FechaModificacion = DateTime.Now;
                grupoEntity.Descripcion = tmp.Descripcion != grupoEntity.Descripcion ? grupoEntity.Descripcion : tmp.Descripcion;

                _context.Entry(grupoEntity).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                Result.IdGrupo = grupoEntity.IdGrupo;
                Result.Descripcion = grupoEntity.Descripcion;
                Result.FechaCreacion = grupoEntity.FechaCreacion;
                Result.FechaModificacion = grupoEntity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Grupo actualizado correctamente usando Modified.";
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
