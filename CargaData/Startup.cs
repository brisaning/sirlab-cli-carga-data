using CargaData.Context;
using CargaData.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CargaData
{
    public class Startup
    {
        public static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // Configurar DbContext con PostgreSQL
            services.AddDbContext<AplicacionDBcontext>(options =>
            {
                options.UseNpgsql("Host=localhost;Port=5432;Database=softgic;Username=postgres;Password=Abcde123456");
            });

            //se agregron las clases o servicios que voy a trabajar con el contexto a travez de injeccion de dependencias
            services.AddScoped<ActividadEntityService>();
            services.AddScoped<ComponenteEntityService>();
            services.AddScoped<EquivalenciaEntityService>();
            services.AddScoped<MatrizActividadEntityService>();
            services.AddScoped<MatrizComponenteEntityService>();
            services.AddScoped<MatrizEntityService>();
            services.AddScoped<MatrizGrupoEntityService>();
            services.AddScoped<MetodoEntityService>();
            services.AddScoped<TecnicaEntityService>();
            services.AddScoped<VariableEntityService>();
            services.AddScoped<ParametrosAcreditacionService>();
            services.AddScoped<GrupoEntityService>();
            services.AddScoped<MatrizVariableEntityService>();
            services.AddScoped<MatrizTecnicaEntityService>();
            services.AddScoped<MatrizMetodoEntityService>();

            return services.BuildServiceProvider();
        }
    }
}
