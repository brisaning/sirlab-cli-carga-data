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
    public class MatrizVariableEntityService : IMatrizVariableEntityInterface
    {
        private readonly AplicacionDBcontext _context;
        public MatrizVariableEntityService(AplicacionDBcontext context)
        {
            _context = context;
        }

        public async Task<MatrizVariableDTO> GetMatrizVariableByIdAsync(int id)
        {
            MatrizVariableDTO Result = new();
            try
            {
                MatrizVariableEntity tmp = await _context.MatrizVariableEntity.FindAsync(id);

                if (tmp != null)
                {
                    Result.IdMatrizVariable = tmp.IdMatrizVariable;
                    Result.IdMatrizGrupo = tmp.IdMatrizGrupo;
                    Result.IdVariable = tmp.IdVariable;
                    Result.ValorConstante = tmp.ValorConstante;
                    Result.FechaCreacion = tmp.FechaCreacion;
                    Result.FechaModificacion = tmp.FechaModificacion;
                    Result.UsuarioCreacion = tmp.UsuarioCreacion;
                    Result.UsuarioModificacion = tmp.UsuarioModificacion;
                    Result.Agrupado = tmp.Agrupado;

                    Result.Error = false;
                    Result.Message = "Matriz Variable encontrada correctamente.";
                }
                else
                {
                    Result.Error = true;
                    Result.Message = "Matriz Variable no encontrada.";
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

        public async Task<MatrizVariableListDTO> GetAllMatrizVariablesAsync()
        {
            MatrizVariableListDTO Result = new();
            try
            {
                List<MatrizVariableEntity> tmp = await _context.MatrizVariableEntity.ToListAsync();
                Result.MatrizVariables = tmp;
                Result.Error = false;
                Result.Message = "Matriz Variables encontradas correctamente.";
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

        public async Task<MatrizVariableDTO> PostMatrizVariableAsync(MatrizVariableEntity matrizVariableEntity)
        {
            MatrizVariableDTO Result = new();
            try
            {
                _context.MatrizVariableEntity.Add(matrizVariableEntity);
                await _context.SaveChangesAsync();

                Result.IdMatrizVariable = matrizVariableEntity.IdMatrizVariable;
                Result.IdMatrizGrupo = matrizVariableEntity.IdMatrizGrupo;
                Result.IdVariable = matrizVariableEntity.IdVariable;
                Result.ValorConstante = matrizVariableEntity.ValorConstante;
                Result.FechaCreacion = matrizVariableEntity.FechaCreacion;
                Result.FechaModificacion = matrizVariableEntity.FechaModificacion;
                Result.UsuarioCreacion = matrizVariableEntity.UsuarioCreacion;
                Result.UsuarioModificacion = matrizVariableEntity.UsuarioModificacion;
                Result.Agrupado = matrizVariableEntity.Agrupado;

                Result.Error = false;
                Result.Message = "Matriz Variable creada correctamente.";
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

        public async Task<MatrizVariableListDTO> PostListMatrizVariablesAsync(List<MatrizVariableEntity> matrizVariableEntities)
        {
            MatrizVariableListDTO Result = new();

            int error = 0;
            List<string> errorMessages = new();
            foreach (MatrizVariableEntity item in matrizVariableEntities)
            {
                try
                {
                    _context.MatrizVariableEntity.Add(item);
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
                Result.MatrizVariables = matrizVariableEntities;
                Result.Error = false;
                Result.Message = "Matriz Variables creadas correctamente.";
            }
            return Result;
        }

        public async Task<MatrizVariableDTO> PutMatrizVariableAsync(MatrizVariableEntity matrizVariableEntity)
        {
            MatrizVariableDTO Result = new();

            try
            {
                MatrizVariableEntity tmp = await _context.MatrizVariableEntity.FindAsync(matrizVariableEntity.IdMatrizVariable);
                if (tmp == null)
                {
                    Result.Error = true;
                    Result.Message = "Matriz Variable no encontrada.";
                    return Result;
                }

                matrizVariableEntity.FechaModificacion = DateTime.Now;
                _context.Entry(matrizVariableEntity).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                Result.IdMatrizVariable = matrizVariableEntity.IdMatrizVariable;
                Result.IdMatrizGrupo = matrizVariableEntity.IdMatrizGrupo;
                Result.IdVariable = matrizVariableEntity.IdVariable;
                Result.ValorConstante = matrizVariableEntity.ValorConstante;
                Result.FechaCreacion = matrizVariableEntity.FechaCreacion;
                Result.FechaModificacion = matrizVariableEntity.FechaModificacion;
                Result.UsuarioCreacion = matrizVariableEntity.UsuarioCreacion;
                Result.UsuarioModificacion = matrizVariableEntity.UsuarioModificacion;
                Result.Agrupado = matrizVariableEntity.Agrupado;

                Result.Error = false;
                Result.Message = "Matriz Variable actualizada correctamente.";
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
