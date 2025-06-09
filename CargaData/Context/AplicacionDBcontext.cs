using CargaData.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargaData.Context
{
    public class AplicacionDBcontext : DbContext
    {
        public AplicacionDBcontext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<ActividadEntity> ActividadEntity { get; set; }

        public DbSet<ComponenteEntity> ComponenteEntity { get; set; }

        public DbSet<EquivalenciaEntity> EquivalenciaEntity { get; set; }

        public DbSet<MatrizActividadEntity> MatrizActividadEntity { get; set; }

        public DbSet<MatrizComponenteEntity> MatrizComponenteEntity { get; set; }

        public DbSet<MatrizEntity> MatrizEntity { get; set; }

        public DbSet<MatrizGrupoEntity> MatrizGrupoEntity { get; set; }

        public DbSet<MetodoEntity> MetodoEntity { get; set; }

        public DbSet<TecnicaEntity> TecnicaEntity { get; set; }

        public DbSet<VariableEntity> VariableEntity { get; set; }

        public DbSet<ParametrosAcreditacionEntity> ParametrosAcreditacionEntity { get; set; }

        public DbSet<MatrizMetodoEntity> MatrizMetodoEntity { get; set; }

        public DbSet<MatrizTecnicaEntity> MatrizTecnicaEntity { get; set; }

        public DbSet<GrupoEntity> GrupoEntity { get; set; }

        public DbSet<MatrizVariableEntity> MatrizVariableEntity { get; set; }   
    }
}

