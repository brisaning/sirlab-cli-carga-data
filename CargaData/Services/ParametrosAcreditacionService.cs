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
    public class ParametrosAcreditacionService : IParametrosAcreditacionService
    {
        private readonly AplicacionDBcontext _context;

        public ParametrosAcreditacionService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<ParametrosAcreditacionListDTO> GetAllParametrosAcreditacionAsync()
        {
            var result = new ParametrosAcreditacionListDTO();
            try
            {
                List<ParametrosAcreditacionEntity> list = await _context.ParametrosAcreditacionEntity.ToListAsync();
                result.ParametrosAcreditacion = list;

                result.Error = false;
                result.Message = "Parámetros encontrados correctamente.";
            }
            catch (PostgresException pgEx)
            {
                result.Error = true;
                result.Message = pgEx.Message;
            }
            catch (Exception ex)
            {
                result.Error = true;
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<ParametrosAcreditacionDTO> GetParametroAcreditacionByIdAsync(int id)
        {
            var result = new ParametrosAcreditacionDTO();
            try
            {
                ParametrosAcreditacionEntity entity = await _context.ParametrosAcreditacionEntity.FindAsync(id);

                if (entity != null)
                {
                    result.IdParametrosAcreditacion = entity.IdParametrosAcreditacion;
                    result.IdMatriz = entity.IdMatriz;
                    result.IdComponente = entity.IdComponente;
                    result.IdActividad = entity.IdActividad;
                    result.IdGrupo = entity.IdGrupo;
                    result.IdVariable = entity.IdVariable;
                    result.IdTecnica = entity.IdTecnica;
                    result.IdMetodo = entity.IdMetodo;
                    result.IdEquivalencia = entity.IdEquivalencia;

                    result.Error = false;
                    result.Message = "Parámetro encontrado correctamente.";
                }
                else
                {
                    result.Error = true;
                    result.Message = "Parámetro no encontrado.";
                }
            }
            catch (PostgresException pgEx)
            {
                result.Error = true;
                result.Message = pgEx.Message;
            }
            catch (Exception ex)
            {
                result.Error = true;
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<ParametrosAcreditacionDTO> PostParametroAcreditacionAsync(ParametrosAcreditacionEntity parametroAcreditacionEntity)
        {
            var Result = new ParametrosAcreditacionDTO();
            try
            {
                _context.ParametrosAcreditacionEntity.Add(parametroAcreditacionEntity);
                await _context.SaveChangesAsync();

                Result.IdParametrosAcreditacion = parametroAcreditacionEntity.IdParametrosAcreditacion;
                Result.IdMatriz = parametroAcreditacionEntity.IdMatriz;
                Result.IdComponente = parametroAcreditacionEntity.IdComponente;
                Result.IdActividad = parametroAcreditacionEntity.IdActividad;
                Result.IdGrupo = parametroAcreditacionEntity.IdGrupo;
                Result.IdVariable = parametroAcreditacionEntity.IdVariable;
                Result.IdTecnica = parametroAcreditacionEntity.IdTecnica;
                Result.IdMetodo = parametroAcreditacionEntity.IdMetodo;
                Result.IdEquivalencia = parametroAcreditacionEntity.IdEquivalencia;

                Result.Error = false;
                Result.Message = "Parámetro creado correctamente.";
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

        public async Task<ParametrosAcreditacionListDTO> PostListParametrosAcreditacionAsync(List<ParametrosAcreditacionEntity> parametrosAcreditacionEntities)
        {
            var result = new ParametrosAcreditacionListDTO();
            int error = 0;
            List<string> errorMessages = new();

            foreach (var entity in parametrosAcreditacionEntities)
            {
                try
                {
                    _context.ParametrosAcreditacionEntity.Add(entity);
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
                result.Error = true;
                result.Message = string.Join("\n", errorMessages);
            }

            result.ParametrosAcreditacion = parametrosAcreditacionEntities;
            return result;
        }

        public async Task<ParametrosAcreditacionDTO> PutParametroAcreditacionAsync(ParametrosAcreditacionEntity parametroAcreditacionEntity)
        {
            var result = new ParametrosAcreditacionDTO();
            try
            {
                ParametrosAcreditacionEntity existingEntity = await _context.ParametrosAcreditacionEntity.FindAsync(parametroAcreditacionEntity.IdParametrosAcreditacion);
                if (existingEntity == null)
                {
                    result.Error = true;
                    result.Message = "Parámetro no encontrado.";
                    return result;
                }

                // Actualizar campos
                existingEntity.IdMatriz = parametroAcreditacionEntity.IdMatriz;
                existingEntity.IdComponente = parametroAcreditacionEntity.IdComponente;
                existingEntity.IdActividad = parametroAcreditacionEntity.IdActividad;
                existingEntity.IdGrupo = parametroAcreditacionEntity.IdGrupo;
                existingEntity.IdVariable = parametroAcreditacionEntity.IdVariable;
                existingEntity.IdTecnica = parametroAcreditacionEntity.IdTecnica;
                existingEntity.IdMetodo = parametroAcreditacionEntity.IdMetodo;
                existingEntity.IdEquivalencia = parametroAcreditacionEntity.IdEquivalencia;

                _context.Entry(existingEntity).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                result.IdParametrosAcreditacion = existingEntity.IdParametrosAcreditacion;
                result.IdMatriz = existingEntity.IdMatriz;
                result.IdComponente = existingEntity.IdComponente;
                result.IdActividad = existingEntity.IdActividad;
                result.IdGrupo = existingEntity.IdGrupo;
                result.IdVariable = existingEntity.IdVariable;
                result.IdTecnica = existingEntity.IdTecnica;
                result.IdMetodo = existingEntity.IdMetodo;
                result.IdEquivalencia = existingEntity.IdEquivalencia;

                result.Error = false;
                result.Message = "Parámetro actualizado correctamente.";
            }
            catch (PostgresException pgEx)
            {
                result.Error = true;
                result.Message = pgEx.Message;
            }
            catch (Exception ex)
            {
                result.Error = true;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}