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
    public class MatrizGrupoEntityService : IMatrizGrupoEntityInterface
    {
        private readonly AplicacionDBcontext _context;

        public MatrizGrupoEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<MatrizGrupoDTO> GetMatrizGrupoByIdAsync(int id)
        {
            MatrizGrupoDTO Result = new();
            try
            {
                var tmp = await _context.MatrizGrupoEntity.FindAsync(id);

                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "MatrizGrupo no encontrada.";
                    return Result;
                }

                Result.IdMatrizGrupo = tmp.IdMatrizGrupo;
                Result.IdMatrizActividad = tmp.IdMatrizActividad;
                Result.IdGrupo = tmp.IdGrupo;
                Result.UsuarioCreacion = tmp.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = tmp.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = tmp.FechaCreacion;
                Result.FechaModificacion = tmp.FechaModificacion;

                Result.Error = false;
                Result.Message = "MatrizGrupo encontrada correctamente.";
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

        public async Task<MatrizGrupoListDTO> GetAllMatrizGrupoAsync()
        {
            MatrizGrupoListDTO Result = new();
            try
            {
                List<MatrizGrupoEntity> tmp = await _context.MatrizGrupoEntity.ToListAsync();
                if (tmp.Count > 0)
                {
                    Result.MatrizGrupos = tmp;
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

        public async Task<MatrizGrupoDTO> PostMatrizGrupoAsync(MatrizGrupoEntity entity)
        {
            MatrizGrupoDTO Result = new();
            try
            {
                _context.MatrizGrupoEntity.Add(entity);
                await _context.SaveChangesAsync();

                Result.IdMatrizGrupo = entity.IdMatrizGrupo;
                Result.IdMatrizActividad = entity.IdMatrizActividad;
                Result.IdGrupo = entity.IdGrupo;
                Result.UsuarioCreacion = entity.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = entity.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "MatrizGrupo creada correctamente.";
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

        public async Task<MatrizGrupoListDTO> PostListMatrizGrupoAsync(List<MatrizGrupoEntity> entities)
        {
            MatrizGrupoListDTO Result = new();
            int error = 0;
            List<string> errorMessages = new();

            foreach (var item in entities)
            {
                try
                {
                    _context.MatrizGrupoEntity.Add(item);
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

        public async Task<MatrizGrupoDTO> PutMatrizGrupoAsync(MatrizGrupoEntity entity)
        {
            MatrizGrupoDTO Result = new();

            try
            {
                var tmp = await _context.MatrizGrupoEntity.FindAsync(entity.IdMatrizGrupo);
                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "MatrizGrupo no encontrada.";
                    return Result;
                }

                entity.FechaModificacion = DateTime.Now;
                entity.UsuarioModificacion = entity.UsuarioModificacion ?? tmp.UsuarioModificacion;

                _context.Entry(entity).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                Result.IdMatrizGrupo = entity.IdMatrizGrupo;
                Result.IdMatrizActividad = entity.IdMatrizActividad;
                Result.IdGrupo = entity.IdGrupo;
                Result.UsuarioCreacion = entity.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = entity.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "MatrizGrupo actualizada correctamente.";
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
