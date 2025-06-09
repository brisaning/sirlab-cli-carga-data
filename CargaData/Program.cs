using CargaData;
using CargaData.Context;
using CargaData.Dto;
using CargaData.Dtos;
using CargaData.Entities;
using CargaData.Services;
using CargaData.Utils;
using Microsoft.Extensions.DependencyInjection;
using System.Data;

try
{
    Console.WriteLine("Iniciando la carga de datos...");
    Console.WriteLine(@"Escriba el path del archi: ejemplo c:\archivo.xlsx");
    string path = Console.ReadLine();

    ValidacionArchivo contenidoExcel = new();
    using (Excel util = new())
    {

        contenidoExcel = util.ObtenerExcelBase(new DownloadObject
        {
            NombreArchivo = path,
            NombrePagina = "Hoja1",
            Archivo = File.ReadAllBytes(path)
        });
    }

    string Capitalize(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        string resultado = string.Join(" ", input.Split(' ')
            .Where(word => !string.IsNullOrEmpty(word)) // Solo procesar palabras no vacías
            .Select(word => char.ToUpper(word[0]) + word.Substring(1)));

        return resultado.Trim(); // Elimina espacios al inicio y al final   
    }

    if (!contenidoExcel.Error)
    {

        foreach (DataRow fila in contenidoExcel.Excel.Rows)
        {
            foreach (DataColumn columna in contenidoExcel.Excel.Columns)
            {
                fila[columna] = Capitalize(fila[columna].ToString().Trim()); // Elimina espacios, convierte a minúsculas y luego capitaliza
            }
        }


        #region lista_base

        List<string> Matrices = contenidoExcel.Excel.AsEnumerable()
        .Select(row =>row.Field<string>("MATRIZ")?.Trim()) // Elimina espacios en blanco
        .Distinct() // Elimina duplicados
        .ToList();

        List<MatrizEntity> MatricesDto = Matrices.Select(m => new MatrizEntity { Descripcion = m, FechaCreacion = DateTime.Now, UsuarioCreacion = "administrador" }).ToList();

        List<string> componentes = contenidoExcel.Excel.AsEnumerable()
        .Select(row =>row.Field<string>("COMPONENTE")?.Trim())// Elimina espacios, convierte a minúsculas y luego capitaliza
        .Distinct() // Elimina duplicados
        .ToList();

        List<ComponenteEntity> ComponentesDto = componentes.Select(c => new ComponenteEntity { Descripcion = c, FechaCreacion = DateTime.Now, UsuarioCreacion = "administrador" }).ToList();
        List<string> actividades = contenidoExcel.Excel.AsEnumerable()
            .Select(row =>row.Field<string>("actividad")?.Trim())
            .Distinct()
            .ToList();

        List<ActividadEntity> ActividadesDto = actividades.Select(a => new ActividadEntity { Descripcion = a, FechaCreacion = DateTime.Now, UsuarioCreacion = "administrador" }).ToList();
        List<string> grupos = contenidoExcel.Excel.AsEnumerable()
        .Select(row =>row.Field<string>("grupo")?.Trim())
        .Distinct()
        .ToList();

        List<GrupoEntity> grupoEntities = grupos.Select(g => new GrupoEntity { Descripcion = g, FechaCreacion = DateTime.Now, UsuarioCreacion = "administrador" }).ToList();


        List<string> variables = contenidoExcel.Excel.AsEnumerable()
        .Select(row =>row.Field<string>("variable")?.Trim())
        .Distinct()
        .ToList();

        List<VariableEntity> variableEntities = variables.Select(v => new VariableEntity { Descripcion = v, FechaCreacion = DateTime.Now, UsuarioCreacion = "administrador" }).ToList();

        List<string> tecnicas = contenidoExcel.Excel.AsEnumerable()
        .Select(row =>row.Field<string>("técnica")?.Trim())
        .Distinct()
        .ToList();

        List<TecnicaEntity> tecnicaEntities = tecnicas.Select(t => new TecnicaEntity { Descripcion = t, FechaCreacion = DateTime.Now, UsuarioCreacion = "administrador" }).ToList();

        List<string> metodos = contenidoExcel.Excel.AsEnumerable()
        .Select(row =>row.Field<string>("método")?.Trim())
        .Distinct()
        .ToList();

        List<MetodoEntity> metodoEntities = metodos.Select(m => new MetodoEntity { Descripcion = m, FechaCreacion = DateTime.Now, UsuarioCreacion = "administrador" }).ToList();


        #endregion

        #region servicios 
        var serviceProvider = Startup.ConfigureServices();
        using var scope = serviceProvider.CreateScope();

        //haga lo mismo con cada columna parametrica que necesite
        var dbContext = scope.ServiceProvider.GetRequiredService<AplicacionDBcontext>();
        var actividadService = scope.ServiceProvider.GetRequiredService<ActividadEntityService>();
        var matrizEntityService = scope.ServiceProvider.GetRequiredService<MatrizEntityService>();
        var componenteService = scope.ServiceProvider.GetRequiredService<ComponenteEntityService>();
        var matrizComponenteService = scope.ServiceProvider.GetRequiredService<MatrizComponenteEntityService>();
        var matrizGrupoService = scope.ServiceProvider.GetRequiredService<MatrizGrupoEntityService>();
        var variableService = scope.ServiceProvider.GetRequiredService<VariableEntityService>();
        var tecnicaService = scope.ServiceProvider.GetRequiredService<TecnicaEntityService>();
        var metodoService = scope.ServiceProvider.GetRequiredService<MetodoEntityService>();
        var equivalenciaService = scope.ServiceProvider.GetRequiredService<EquivalenciaEntityService>();
        var parametrosAcreditacionService = scope.ServiceProvider.GetRequiredService<ParametrosAcreditacionService>();
        var GrupoService = scope.ServiceProvider.GetRequiredService<GrupoEntityService>();
        var matrizActividadService = scope.ServiceProvider.GetRequiredService<MatrizActividadEntityService>();
        var martizVariableService = scope.ServiceProvider.GetRequiredService<MatrizVariableEntityService>();
        var matrizTecnicaService = scope.ServiceProvider.GetRequiredService<MatrizTecnicaEntityService>();
        var matrizMetodoService = scope.ServiceProvider.GetRequiredService<MatrizMetodoEntityService>();
        #endregion

        #region ALMACENAR_ENTIDADES        
        List<MatrizDTO> NuevasMatrices = new();
        foreach (var item in MatricesDto)
        {
            MatrizDTO nuevo = await matrizEntityService.PostMatrizAsync(item);
            if (!nuevo.Error)
            {
                NuevasMatrices.Add(nuevo);
            }
        }

        List<ComponenteDTO> NuevosComponentes = new();
        foreach (var item in ComponentesDto)
        {
            ComponenteDTO nuevo = await componenteService.PostComponenteAsync(item);
            if (!nuevo.Error)
            {
                NuevosComponentes.Add(nuevo);
            }
        }

        List<ActividadDTO> NuevasActividades = new();
        foreach (var item in ActividadesDto)
        {
            ActividadDTO nuevo = await actividadService.PostActividadesAsync(item);
            if (!nuevo.Error)
            {
                NuevasActividades.Add(nuevo);
            }
        }

        List<GrupoDTO> NuevosGrupos = new();
        foreach (var item in grupoEntities)
        {
            GrupoDTO nuevo = await GrupoService.PostGrupoAsync(item);
            if (!nuevo.Error)
            {
                NuevosGrupos.Add(nuevo);
            }
        }

        List<VariableDTO> NuevasVariables = new();
        foreach (var item in variableEntities)
        {
            VariableDTO nuevo = await variableService.PostVariableAsync(item);
            if (!nuevo.Error)
            {
                NuevasVariables.Add(nuevo);
            }
        }

        List<TecnicaDTO> NuevasTecnicas = new();
        foreach (var item in tecnicaEntities)
        {
            TecnicaDTO nuevo = await tecnicaService.PostTecnicaAsync(item);
            if (!nuevo.Error)
            {
                NuevasTecnicas.Add(nuevo);
            }
        }

        List<MetodoDTO> NuevosMetodos = new();
        foreach (var item in metodoEntities)
        {
            MetodoDTO nuevo = await metodoService.PostMetodoAsync(item);
            if (!nuevo.Error)
            {
                NuevosMetodos.Add(nuevo);
            }
        }



        #endregion

        #region Listas_relaciones
        List<MatrizComponenteDTO> NuevasMatricesComponentes = new();
        List<MatrizActividadDTO> NuevaMatrizActividad = new();
        List<MatrizGrupoDTO> NuevasMatricesGrupos = new();
        List<MatrizTecnicaDTO> NuevasMatrizTecnicas = new();
        List<ParametrosAcreditacionDTO> NuevasParametrosAcreditacion = new();
        List<MatrizVariableDTO> NuevasMatrizVariables = new();
        List<MatrizMetodoDTO> NuevasMatrizMetodos = new();

        List<ParametrosAcreditacionDTO> ResultadoInsesion = new();
        #endregion

        foreach (DataRow fila in contenidoExcel.Excel.Rows)
        {
            EquivalenciaDTO nuevaEquivalencia = await equivalenciaService.PostEquivalenciaAsync(new EquivalenciaEntity(){
                Descripcion = fila["Equivalencia"].ToString(),
                FechaCreacion = DateTime.Now,
                UsuarioCreacion = "administrador"
            });

            MatrizComponenteDTO NuevoMC = new();
            if (NuevasMatrices.Any(m => m.Descripcion == fila["MATRIZ"].ToString()) && NuevosComponentes.Any(c => c.Descripcion == fila["COMPONENTE"].ToString()))
            {
                MatrizDTO matriz = NuevasMatrices.FirstOrDefault(m => m.Descripcion == fila["MATRIZ"].ToString());
                ComponenteDTO componente = NuevosComponentes.FirstOrDefault(m => m.Descripcion == fila["COMPONENTE"].ToString());

                if (!NuevasMatricesComponentes.Any(m => m.IdMatriz == matriz.IdMatriz && m.IdComponente == componente.IdComponente))
                {
                    NuevoMC = await matrizComponenteService.PostMatrizComponentesAsync(new MatrizComponenteEntity
                    {
                        IdMatriz = matriz.IdMatriz,
                        IdComponente = componente.IdComponente,
                        FechaCreacion = DateTime.Now,
                        UsuarioCreacion = "administrador"
                    });
                    NuevasMatricesComponentes.Add(NuevoMC);
                }
                else
                {                    
                    NuevoMC = NuevasMatricesComponentes.FirstOrDefault(m => m.IdMatriz == matriz.IdMatriz && m.IdComponente == componente.IdComponente);
                }
            }
           

            MatrizActividadDTO NuevaMA = new();
            if (NuevasActividades.Any(a => a.Descripcion == fila["actividad"].ToString()))
            {
                ActividadDTO actividad = NuevasActividades.FirstOrDefault(a => a.Descripcion == fila["actividad"].ToString());
                if (!NuevaMatrizActividad.Any(a => a.IdActividad == actividad.IdActividad && a.IdMatrizComponente == NuevoMC.IdMatrizComponente))
                {
                    NuevaMA = await matrizActividadService.PostMatrizActividadAsync(new MatrizActividadEntity
                    {
                        IdActividad = actividad.IdActividad,
                        IdMatrizComponente = NuevoMC.IdMatrizComponente,
                        FechaCreacion = DateTime.Now,
                        UsuarioCreacion = "administrador"
                    });
                }
                else
                {
                    NuevaMA = NuevaMatrizActividad.FirstOrDefault(a => a.IdActividad == actividad.IdActividad && a.IdMatrizComponente == NuevoMC.IdMatrizComponente);
                }
            }            

            MatrizGrupoDTO NuevaMG = new();
            if (NuevosGrupos.Any(g => g.Descripcion == fila["grupo"].ToString()))
            {
                GrupoDTO grupo = NuevosGrupos.FirstOrDefault(g => g.Descripcion == fila["grupo"].ToString());
                if (!NuevasMatricesGrupos.Any(g => g.IdGrupo == grupo.IdGrupo && g.IdMatrizActividad == NuevaMA.IdMatrizActividad))
                {
                    NuevaMG = await matrizGrupoService.PostMatrizGrupoAsync(new MatrizGrupoEntity
                    {
                        IdGrupo = grupo.IdGrupo,
                        IdMatrizActividad = NuevaMA.IdMatrizActividad,
                        FechaCreacion = DateTime.Now,
                        UsuarioCreacion = "administrador",                        
                    });
                    NuevasMatricesGrupos.Add(NuevaMG);
                }
                else
                {
                    NuevaMG = NuevasMatricesGrupos.FirstOrDefault(g => g.IdGrupo == grupo.IdGrupo && g.IdMatrizActividad == NuevaMA.IdMatrizActividad);
                }
            }
           

            MatrizVariableDTO NuevaMV = new();

            if (NuevasVariables.Any(v => v.Descripcion == fila["variable"].ToString()))
            {
                VariableDTO variable = NuevasVariables.FirstOrDefault(v => v.Descripcion == fila["variable"].ToString());
                if (!NuevasMatrizVariables.Any(v => v.IdVariable == variable.IdVariable && v.IdMatrizGrupo == NuevaMG.IdMatrizGrupo))
                {
                    NuevaMV = await martizVariableService.PostMatrizVariableAsync(new MatrizVariableEntity
                    {
                        IdVariable = variable.IdVariable,
                        IdMatrizGrupo = NuevaMG.IdMatrizGrupo,                        
                        FechaCreacion = DateTime.Now,
                        UsuarioCreacion = "administrador",
                        Agrupado = false,
                        ValorConstante = 0
                    });
                    NuevasMatrizVariables.Add(NuevaMV);
                }
                else
                {
                    NuevaMV = NuevasMatrizVariables.FirstOrDefault(v => v.IdVariable == variable.IdVariable && v.IdMatrizGrupo == NuevaMG.IdMatrizGrupo);
                }
            }            

            MatrizTecnicaDTO NuevaMT = new();

            if (NuevasTecnicas.Any(n => n.Descripcion == fila["técnica"].ToString()))
            {
                TecnicaDTO tecnica = NuevasTecnicas.FirstOrDefault(n => n.Descripcion == fila["técnica"].ToString());
                if (!NuevasMatrizTecnicas.Any(t => t.IdTecnica == tecnica.IdTecnica && t.IdMatrizVariable == NuevaMV.IdMatrizVariable))
                {
                    NuevaMT = await matrizTecnicaService.PostMatrizTecnicaAsync(new MatrizTecnicaEntity
                    {
                        IdMatrizVariable = NuevaMV.IdMatrizVariable,
                        IdTecnica = tecnica.IdTecnica,
                        FechaCreacion = DateTime.Now,
                        UsuarioCreacion = "administrador"
                    });
                    NuevasMatrizTecnicas.Add(NuevaMT);
                }
                else
                {
                    NuevaMT = NuevasMatrizTecnicas.FirstOrDefault(t => t.IdTecnica == tecnica.IdTecnica && t.IdMatrizVariable == NuevaMV.IdMatrizVariable);
                }
            }

            MatrizMetodoDTO NuevaMM = new();

            if (NuevosMetodos.Any(m => m.Descripcion == fila["método"].ToString()))
            {
                MetodoDTO metodo = NuevosMetodos.FirstOrDefault(m => m.Descripcion == fila["método"].ToString());
                if (!NuevasMatrizMetodos.Any(t => t.IdMetodo == metodo.IdMetodo && t.IdMatrizTecnica == NuevaMT.IdMatrizTecnica))
                {
                    NuevaMM = await matrizMetodoService.PostMatrizMetodoAsync(new MatrizMetodoEntity
                    {
                        IdMatrizTecnica = NuevaMT.IdMatrizTecnica,
                        IdMetodo = metodo.IdMetodo,
                        FechaCreacion = DateTime.Now,
                        UsuarioCreacion = "administrador"
                    });
                    NuevasMatrizMetodos.Add(NuevaMM);
                }
                else
                {
                    NuevaMM = NuevasMatrizMetodos.FirstOrDefault(t => t.IdMetodo == metodo.IdMetodo && t.IdMatrizTecnica == NuevaMT.IdMatrizTecnica);
                }
            }
            
            ParametrosAcreditacionDTO NuevaPA = await parametrosAcreditacionService.PostParametroAcreditacionAsync(new ParametrosAcreditacionEntity
            {
                IdActividad = NuevaMA.IdActividad,
                IdComponente = NuevoMC.IdComponente,
                IdEquivalencia = nuevaEquivalencia.IdEquivalencia,
                IdGrupo = NuevaMG.IdGrupo,
                IdMatriz = NuevoMC.IdMatriz,
                IdMetodo = NuevaMM.IdMetodo,
                IdTecnica = NuevaMT.IdTecnica,
                IdVariable = NuevaMV.IdVariable
            });
            ResultadoInsesion.Add(NuevaPA);
        }

        Console.WriteLine($"Se han insertado {ResultadoInsesion.Count(c => !c.Error)} parámetros de acreditación correctamente de {ResultadoInsesion.Count}");
    }
    else
    {
        Console.WriteLine($"Error al cargar el archivo: {contenidoExcel.Message}");
    }

}
catch (Exception ex)
{
    Console.WriteLine(ex.ToString());
}
Console.ReadKey();