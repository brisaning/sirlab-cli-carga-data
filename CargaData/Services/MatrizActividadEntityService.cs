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
    public class MatrizActividadEntityService : IMatrizActividadEntityInterface
    {
        private readonly AplicacionDBcontext _context;

        public MatrizActividadEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<MatrizActividadDTO> GetMatrizActividadByIdAsync(int id)
        {
            MatrizActividadDTO Result = new();
            try
            {
                var tmp = await _context.MatrizActividadEntity.FindAsync(id);

                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "MatrizActividad no encontrada.";
                    return Result;
                }

                Result.IdMatrizActividad = tmp.IdMatrizActividad;
                Result.IdMatrizComponente = tmp.IdMatrizComponente;
                Result.IdActividad = tmp.IdActividad;
                Result.UsuarioCreacion = tmp.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = tmp.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = tmp.FechaCreacion;
                Result.FechaModificacion = tmp.FechaModificacion;

                Result.Error = false;
                Result.Message = "MatrizActividad encontrada correctamente.";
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

        public async Task<MatrizActividadListDTO> GetAllMatrizActividadAsync()
        {
            MatrizActividadListDTO Result = new();
            try
            {
                List<MatrizActividadEntity> tmp = await _context.MatrizActividadEntity.ToListAsync();
                if (tmp.Count > 0)
                {
                    Result.MatrizActividades = tmp;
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

        public async Task<MatrizActividadDTO> PostMatrizActividadAsync(MatrizActividadEntity entity)
        {
            MatrizActividadDTO Result = new();
            try
            {
                _context.MatrizActividadEntity.Add(entity);
                await _context.SaveChangesAsync();

                Result.IdMatrizActividad = entity.IdMatrizActividad;
                Result.IdMatrizComponente = entity.IdMatrizComponente;
                Result.IdActividad = entity.IdActividad;
                Result.UsuarioCreacion = entity.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = entity.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "MatrizActividad creada correctamente.";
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

        public async Task<MatrizActividadListDTO> PostListMatrizActividadAsync(List<MatrizActividadEntity> entities)
        {
            MatrizActividadListDTO Result = new();
            int error = 0;
            List<string> errorMessages = new();

            foreach (var item in entities)
            {
                try
                {
                    _context.MatrizActividadEntity.Add(item);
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

        public async Task<MatrizActividadDTO> PutMatrizActividadAsync(MatrizActividadEntity entity)
        {
            MatrizActividadDTO Result = new();

            try
            {
                var tmp = await _context.MatrizActividadEntity.FindAsync(entity.IdMatrizActividad);
                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "MatrizActividad no encontrada.";
                    return Result;
                }

                entity.FechaModificacion = DateTime.Now;
                entity.IdMatrizComponente = tmp.IdMatrizComponente != entity.IdMatrizComponente ? entity.IdMatrizComponente : tmp.IdMatrizComponente;
                entity.IdActividad = tmp.IdActividad != entity.IdActividad ? entity.IdActividad : tmp.IdActividad;
                entity.UsuarioModificacion = entity.UsuarioModificacion ?? tmp.UsuarioModificacion;

                _context.Entry(entity).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                Result.IdMatrizActividad = entity.IdMatrizActividad;
                Result.IdMatrizComponente = entity.IdMatrizComponente;
                Result.IdActividad = entity.IdActividad;
                Result.UsuarioCreacion = entity.UsuarioCreacion ?? string.Empty;
                Result.UsuarioModificacion = entity.UsuarioModificacion ?? string.Empty;
                Result.FechaCreacion = entity.FechaCreacion;
                Result.FechaModificacion = entity.FechaModificacion;

                Result.Error = false;
                Result.Message = "MatrizActividad actualizada correctamente.";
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
