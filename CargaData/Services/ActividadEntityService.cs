using CargaData.Context;
using CargaData.Dto;
using CargaData.Entities;
using CargaData.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargaData.Services
{
    public class ActividadEntityService : IActividadEntityInterface
    {
        private readonly AplicacionDBcontext _context;
        public ActividadEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<ActividadDTO> GetActividadByIdAsync(int id)
        {
            ActividadDTO Result = new();
            try
            {
                ActividadEntity tmp = await _context.ActividadEntity.FindAsync(id);

                Result.IdActividad = tmp.IdActividad;
                Result.Descripcion = tmp.Descripcion;
                Result.FechaCreacion = tmp.FechaCreacion;
                Result.FechaModificacion = tmp.FechaModificacion;

                Result.Error = false;
                Result.Message = "Actividad encontrada correctamente.";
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

        public async Task<ActividadListDTO> GetAllActividadesAsync()
        {
            ActividadListDTO Result = new();
            try
            {
                List<ActividadEntity> tmp = await _context.ActividadEntity.ToListAsync();
                if (tmp.Count > 0)
                {
                    Result.Actividades = tmp;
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

        public async Task<ActividadDTO> PostActividadesAsync(ActividadEntity actividadEntities)
        {
            ActividadDTO Result = new();
            try
            {
                _context.ActividadEntity.Add(actividadEntities);
                await _context.SaveChangesAsync();

                Result.IdActividad = actividadEntities.IdActividad;
                Result.Descripcion = actividadEntities.Descripcion;
                Result.FechaCreacion = actividadEntities.FechaCreacion;
                Result.FechaModificacion = actividadEntities.FechaModificacion;

                Result.Error = false;
                Result.Message = "Actividad creada correctamente.";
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

        public async Task<ActividadListDTO> PostListActividadesAsync(List<ActividadEntity> actividadEntities)
        {
            ActividadListDTO Result = new();

            int error = 0;
            List<string> errorMessages = new();
            foreach (ActividadEntity item in actividadEntities)
            {
                try
                {
                    _context.ActividadEntity.Add(item);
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

        public async Task<ActividadDTO> PutActividadAsync(ActividadEntity actividadEntity)
        {
            ActividadDTO Result = new();

            try
            {
                ActividadEntity tmp = await _context.ActividadEntity.FindAsync(actividadEntity.IdActividad);
                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Actividad no encontrada.";
                    return Result;
                }

                actividadEntity.FechaModificacion = DateTime.Now;
                actividadEntity.Descripcion = tmp.Descripcion != actividadEntity.Descripcion ? actividadEntity.Descripcion : tmp.Descripcion;

                _context.Entry(actividadEntity).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                Result.IdActividad = actividadEntity.IdActividad;
                Result.Descripcion = actividadEntity.Descripcion;
                Result.FechaCreacion = actividadEntity.FechaCreacion;
                Result.FechaModificacion = actividadEntity.FechaModificacion;

                Result.Error = false;
                Result.Message = "Actividad actualizada correctamente usando Modified.";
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
