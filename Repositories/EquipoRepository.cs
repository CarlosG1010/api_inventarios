using Api_arquitectura.Data;
using Api_arquitectura.Entity;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;

namespace Api_arquitectura.Repositories
{
    public class EquipoRepository : IEquipoRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<Equipo> _equipos;
        private readonly ILogger<EquipoRepository>? _logger;

        public EquipoRepository(ApplicationDbContext context, ILogger<EquipoRepository>? logger = null)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _equipos = context.Set<Equipo>();
            _logger = logger;
        }

        public async Task<IEnumerable<Equipo>> GetAllAsync()
        {
            try
            {
                _logger?.LogInformation("Obteniendo todos los equipos");

                var equipos = await _equipos
                    .AsNoTracking()
                    .Include(e => e.Empresa)
                    .Include(e => e.Dispositivo)
                    .Include(e => e.Marcas)
                    .Select(e => new Equipo
                    {
                        Id = e.Id,
                        Hostname = e.Hostname ?? string.Empty,
                        Serie = e.Serie ?? string.Empty,
                        Modelo = e.Modelo ?? string.Empty,
                        TipoAdquisicion = e.TipoAdquisicion ?? string.Empty,
                        FechaCompra = e.FechaCompra,
                        Procesador = e.Procesador ?? string.Empty,
                        Memoria = e.Memoria ?? string.Empty,
                        Disco = e.Disco ?? string.Empty,
                        FichaActivo = e.FichaActivo ?? string.Empty,
                        Facturas = e.Facturas ?? string.Empty,
                        Orden_compra = e.Orden_compra ?? string.Empty,
                        Estado = e.Estado,
                        EmpresaId = e.EmpresaId,
                        DispositivoId = e.DispositivoId,
                        MarcasId = e.MarcasId,
                        Empresa = e.Empresa == null ? null : new Empresa
                        {
                            Id = e.Empresa.Id,
                            NomEmpresa = e.Empresa.NomEmpresa ?? "Sin nombre"
                        },
                        Dispositivo = e.Dispositivo == null ? null : new Dispositivo
                        {
                            Id = e.Dispositivo.Id,
                            NomDispositivo = e.Dispositivo.NomDispositivo ?? "Sin nombre"
                        },
                        Marcas = e.Marcas == null ? null : new Marcas
                        {
                            Id = e.Marcas.Id,
                            NameMarca = e.Marcas.NameMarca ?? "Sin nombre"
                        }
                    })
                    .OrderByDescending(e => e.Id)
                    .ToListAsync();

                _logger?.LogInformation("Se obtuvieron {Count} equipos", equipos.Count);
                return equipos;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al obtener todos los equipos");
                throw new Exception($"Error al obtener equipos de la base de datos: {ex.Message}", ex);
            }
        }

        public async Task<Equipo?> GetByIdAsync(long id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger?.LogWarning("ID inválido proporcionado: {Id}", id);
                    return null;
                }

                _logger?.LogInformation("Buscando equipo con ID: {Id}", id);

                var equipo = await _equipos
                    .AsNoTracking()
                    .Include(e => e.Empresa)
                    .Include(e => e.Dispositivo)
                    .Include(e => e.Marcas)
                    .Where(e => e.Id == id)
                    .Select(e => new Equipo
                    {
                        Id = e.Id,
                        Hostname = e.Hostname ?? string.Empty,
                        Serie = e.Serie ?? string.Empty,
                        Modelo = e.Modelo ?? string.Empty,
                        TipoAdquisicion = e.TipoAdquisicion ?? string.Empty,
                        FechaCompra = e.FechaCompra,
                        Procesador = e.Procesador ?? string.Empty,
                        Memoria = e.Memoria ?? string.Empty,
                        Disco = e.Disco ?? string.Empty,
                        FichaActivo = e.FichaActivo ?? string.Empty,
                        Facturas = e.Facturas ?? string.Empty,
                        Orden_compra = e.Orden_compra ?? string.Empty,
                        Estado = e.Estado,
                        EmpresaId = e.EmpresaId,
                        DispositivoId = e.DispositivoId,
                        MarcasId = e.MarcasId,
                        Empresa = e.Empresa == null ? null : new Empresa
                        {
                            Id = e.Empresa.Id,
                            NomEmpresa = e.Empresa.NomEmpresa ?? "Sin nombre"
                        },
                        Dispositivo = e.Dispositivo == null ? null : new Dispositivo
                        {
                            Id = e.Dispositivo.Id,
                            NomDispositivo = e.Dispositivo.NomDispositivo ?? "Sin nombre"
                        },
                        Marcas = e.Marcas == null ? null : new Marcas
                        {
                            Id = e.Marcas.Id,
                            NameMarca = e.Marcas.NameMarca ?? "Sin nombre"
                        }
                    })
                    .FirstOrDefaultAsync();

                if (equipo == null)
                    _logger?.LogWarning("No se encontró equipo con ID: {Id}", id);
                else
                    _logger?.LogInformation("Equipo encontrado: {Hostname}", equipo.Hostname);

                return equipo;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al buscar equipo por ID: {Id}", id);
                throw new Exception($"Error al buscar equipo por ID: {ex.Message}", ex);
            }
        }

        public async Task<Equipo> CreateAsync(Equipo equipo)
        {
            try
            {
                if (equipo == null)
                    throw new ArgumentNullException(nameof(equipo), "El equipo no puede ser nulo");

                _logger?.LogInformation("Creando nuevo equipo: {Hostname}", equipo.Hostname);

                await ValidateRelatedEntitiesAsync(equipo);

                _equipos.Add(equipo);
                await _context.SaveChangesAsync();

                _logger?.LogInformation("Equipo creado con ID: {Id}", equipo.Id);

                var createdEquipo = await GetByIdAsync(equipo.Id);
                return createdEquipo ?? equipo;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al crear equipo: {Hostname}", equipo?.Hostname ?? "Unknown");
                throw new Exception($"Error al crear equipo: {ex.Message}", ex);
            }
        }

        public async Task<Equipo> UpdateAsync(Equipo equipo)
        {
            try
            {
                if (equipo == null)
                    throw new ArgumentNullException(nameof(equipo));

                _logger?.LogInformation("Actualizando equipo ID: {Id}", equipo.Id);

                await ValidateRelatedEntitiesAsync(equipo);

                _context.Entry(equipo).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                _logger?.LogInformation("Equipo actualizado: {Id}", equipo.Id);

                var updatedEquipo = await GetByIdAsync(equipo.Id);
                return updatedEquipo ?? equipo;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al actualizar equipo ID: {Id}", equipo?.Id);
                throw new Exception($"Error al actualizar equipo: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteAsync(long id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger?.LogWarning("ID inválido para eliminar: {Id}", id);
                    return false;
                }

                _logger?.LogInformation("Eliminando equipo ID: {Id}", id);

                var equipo = await _equipos.FindAsync(id);
                if (equipo == null)
                {
                    _logger?.LogWarning("Equipo no encontrado para eliminar: {Id}", id);
                    return false;
                }

                _equipos.Remove(equipo);
                await _context.SaveChangesAsync();

                _logger?.LogInformation("Equipo eliminado: {Id}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al eliminar equipo ID: {Id}", id);
                throw new Exception($"Error al eliminar equipo: {ex.Message}", ex);
            }
        }

        public async Task<bool> ExistsAsync(long id)
        {
            try
            {
                if (id <= 0) return false;

                var exists = await _equipos.AnyAsync(e => e.Id == id);
                _logger?.LogInformation("Equipo {Id} existe: {Exists}", id, exists);
                return exists;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al verificar existencia del equipo ID: {Id}", id);
                return false;
            }
        }

        private async Task ValidateRelatedEntitiesAsync(Equipo equipo)
        {
            try
            {
                var empresaExists = await _context.Set<Empresa>().AnyAsync(e => e.Id == equipo.EmpresaId);
                if (!empresaExists)
                    throw new InvalidOperationException($"La empresa con ID {equipo.EmpresaId} no existe");

                var dispositivoExists = await _context.Set<Dispositivo>().AnyAsync(d => d.Id == equipo.DispositivoId);
                if (!dispositivoExists)
                    throw new InvalidOperationException($"El dispositivo con ID {equipo.DispositivoId} no existe");

                var marcaExists = await _context.Set<Marcas>().AnyAsync(m => m.Id == equipo.MarcasId);
                if (!marcaExists)
                    throw new InvalidOperationException($"La marca con ID {equipo.MarcasId} no existe");
            }
            catch (Exception ex) when (!(ex is InvalidOperationException))
            {
                _logger?.LogError(ex, "Error al validar entidades relacionadas");
            }
        }

        public async Task<IEnumerable<Equipo>> GetEquiposDisponiblesAsync(string? query = null)
        {
            try
            {
                _logger?.LogInformation("Obteniendo equipos disponibles. Query: {Query}", query ?? "Sin filtro");

                var estadosPermitidos = new[] { 1, 2, 3, 4 };

                var queryable = _equipos
                    .AsNoTracking()
                    .Include(e => e.Empresa)
                    .Include(e => e.Dispositivo)
                    .Include(e => e.Marcas)
                    .Where(e => estadosPermitidos.Contains(e.Estado));

                if (!string.IsNullOrWhiteSpace(query))
                {
                    var searchTerm = query.Trim().ToLower();
                    queryable = queryable.Where(e =>
                        (e.Serie != null && e.Serie.ToLower().Contains(searchTerm)) ||
                        (e.Hostname != null && e.Hostname.ToLower().Contains(searchTerm)) ||
                        (e.Modelo != null && e.Modelo.ToLower().Contains(searchTerm))
                    );
                }

                var equipos = await queryable
                    .Select(e => new Equipo
                    {
                        Id = e.Id,
                        Hostname = e.Hostname ?? string.Empty,
                        Serie = e.Serie ?? string.Empty,
                        Modelo = e.Modelo ?? string.Empty,
                        TipoAdquisicion = e.TipoAdquisicion ?? string.Empty,
                        FechaCompra = e.FechaCompra,
                        Procesador = e.Procesador ?? string.Empty,
                        Memoria = e.Memoria ?? string.Empty,
                        Disco = e.Disco ?? string.Empty,
                        FichaActivo = e.FichaActivo ?? string.Empty,
                        Facturas = e.Facturas ?? string.Empty,
                        Orden_compra = e.Orden_compra ?? string.Empty,
                        Estado = e.Estado,
                        EmpresaId = e.EmpresaId,
                        DispositivoId = e.DispositivoId,
                        MarcasId = e.MarcasId,
                        Empresa = e.Empresa == null ? null : new Empresa
                        {
                            Id = e.Empresa.Id,
                            NomEmpresa = e.Empresa.NomEmpresa ?? "Sin nombre"
                        },
                        Dispositivo = e.Dispositivo == null ? null : new Dispositivo
                        {
                            Id = e.Dispositivo.Id,
                            NomDispositivo = e.Dispositivo.NomDispositivo ?? "Sin nombre"
                        },
                        Marcas = e.Marcas == null ? null : new Marcas
                        {
                            Id = e.Marcas.Id,
                            NameMarca = e.Marcas.NameMarca ?? "Sin nombre"
                        }
                    })
                    .OrderBy(e => e.Serie)
                    .Take(50)
                    .ToListAsync();

                _logger?.LogInformation("Se obtuvieron {Count} equipos disponibles", equipos.Count);
                return equipos;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al obtener equipos disponibles");
                throw new Exception($"Error al obtener equipos disponibles: {ex.Message}", ex);
            }
        }

        public async Task ActualizarEstadoAsync(long equipoId, int nuevoEstado)
        {
            var equipo = await _context.Equipos
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == equipoId);

            if (equipo != null)
            {
                equipo.Estado = nuevoEstado;
                _context.Equipos.Update(equipo);
                await _context.SaveChangesAsync();
                _context.Entry(equipo).State = EntityState.Detached;
            }
        }

        public async Task<IEnumerable<Equipo>> GetEquiposFiltradosAsync(long empresaId, int estado)
        {
            try
            {
                _logger?.LogInformation("Filtrando equipos por EmpresaId: {EmpresaId} y Estado: {Estado}", empresaId, estado);

                var equipos = await _equipos
                    .AsNoTracking()
                    .Include(e => e.Empresa)
                    .Include(e => e.Dispositivo)
                    .Include(e => e.Marcas)
                    .Where(e => e.EmpresaId == empresaId && e.Estado == estado)
                    .Select(e => new Equipo
                    {
                        Id = e.Id,
                        Hostname = e.Hostname ?? string.Empty,
                        Serie = e.Serie ?? string.Empty,
                        Modelo = e.Modelo ?? string.Empty,
                        TipoAdquisicion = e.TipoAdquisicion ?? string.Empty,
                        FechaCompra = e.FechaCompra,
                        Procesador = e.Procesador ?? string.Empty,
                        Memoria = e.Memoria ?? string.Empty,
                        Disco = e.Disco ?? string.Empty,
                        FichaActivo = e.FichaActivo ?? string.Empty,
                        Facturas = e.Facturas ?? string.Empty,
                        Orden_compra = e.Orden_compra ?? string.Empty,
                        Estado = e.Estado,
                        EmpresaId = e.EmpresaId,
                        DispositivoId = e.DispositivoId,
                        MarcasId = e.MarcasId,
                        Empresa = e.Empresa == null ? null : new Empresa
                        {
                            Id = e.Empresa.Id,
                            NomEmpresa = e.Empresa.NomEmpresa ?? "Sin nombre"
                        },
                        Dispositivo = e.Dispositivo == null ? null : new Dispositivo
                        {
                            Id = e.Dispositivo.Id,
                            NomDispositivo = e.Dispositivo.NomDispositivo ?? "Sin nombre"
                        },
                        Marcas = e.Marcas == null ? null : new Marcas
                        {
                            Id = e.Marcas.Id,
                            NameMarca = e.Marcas.NameMarca ?? "Sin nombre"
                        }
                    })
                    .OrderByDescending(e => e.Id)
                    .ToListAsync();

                _logger?.LogInformation("Se encontraron {Count} equipos con EmpresaId: {EmpresaId} y Estado: {Estado}",
                    equipos.Count, empresaId, estado);

                return equipos;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al filtrar equipos por empresa y estado");
                throw new Exception($"Error al filtrar equipos: {ex.Message}", ex);
            }
        }

        // ============ MÉTODO CORREGIDO PARA PAGINACIÓN ============
        public async Task<(IEnumerable<Equipo> Equipos, int TotalCount)> GetEquiposPaginadosAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger?.LogInformation("Obteniendo equipos paginados - Página: {PageNumber}, Tamaño: {PageSize}",
                    pageNumber, pageSize);

                // Validar parámetros
                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1) pageSize = 10;
                if (pageSize > 100) pageSize = 100;

                // Contar total de registros
                var totalCount = await _equipos.CountAsync();

                _logger?.LogInformation("Total de equipos en la base de datos: {TotalCount}", totalCount);

                // Si no hay registros, retornar lista vacía
                if (totalCount == 0)
                {
                    _logger?.LogWarning("No hay equipos en la base de datos");
                    return (new List<Equipo>(), 0);
                }

                // Calcular skip
                var skip = (pageNumber - 1) * pageSize;

                // SOLUCIÓN: Cargar los datos en memoria primero y luego hacer la proyección
                var equiposRaw = await _equipos
                    .AsNoTracking()
                    .Include(e => e.Empresa)
                    .Include(e => e.Dispositivo)
                    .Include(e => e.Marcas)
                    .OrderByDescending(e => e.Id)
                    .Skip(skip)
                    .Take(pageSize)
                    .ToListAsync();

                // Mapear en memoria para evitar problemas con valores nulos
                var equipos = equiposRaw.Select(e => new Equipo
                {
                    Id = e.Id,
                    Hostname = e.Hostname ?? string.Empty,
                    Serie = e.Serie ?? string.Empty,
                    Modelo = e.Modelo ?? string.Empty,
                    TipoAdquisicion = e.TipoAdquisicion ?? string.Empty,
                    FechaCompra = e.FechaCompra,
                    Procesador = e.Procesador ?? string.Empty,
                    Memoria = e.Memoria ?? string.Empty,
                    Disco = e.Disco ?? string.Empty,
                    FichaActivo = e.FichaActivo ?? string.Empty,
                    Facturas = e.Facturas ?? string.Empty,
                    Orden_compra = e.Orden_compra ?? string.Empty,
                    Estado = e.Estado,
                    EmpresaId = e.EmpresaId,
                    DispositivoId = e.DispositivoId,
                    MarcasId = e.MarcasId,
                    Empresa = e.Empresa != null ? new Empresa
                    {
                        Id = e.Empresa.Id,
                        NomEmpresa = e.Empresa.NomEmpresa ?? "Sin nombre"
                    } : null,
                    Dispositivo = e.Dispositivo != null ? new Dispositivo
                    {
                        Id = e.Dispositivo.Id,
                        NomDispositivo = e.Dispositivo.NomDispositivo ?? "Sin nombre"
                    } : null,
                    Marcas = e.Marcas != null ? new Marcas
                    {
                        Id = e.Marcas.Id,
                        NameMarca = e.Marcas.NameMarca ?? "Sin nombre"
                    } : null
                }).ToList();

                _logger?.LogInformation("Se obtuvieron {Count} equipos de {TotalCount} totales - Página {PageNumber}",
                    equipos.Count, totalCount, pageNumber);

                return (equipos, totalCount);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al obtener equipos paginados");
                throw new Exception($"Error al obtener equipos paginados: {ex.Message}", ex);
            }
        }

        public async Task<Equipo?> GetDetalleCompletoAsync(long equipoId)
        {
            try
            {
                if (equipoId <= 0)
                {
                    _logger?.LogWarning("ID de equipo inválido: {EquipoId}", equipoId);
                    return null;
                }

                _logger?.LogInformation("Obteniendo detalle completo del equipo ID: {EquipoId}", equipoId);

                var equipo = await _equipos
                    .AsNoTracking()
                    .Include(e => e.Empresa)
                    .Include(e => e.Dispositivo)
                    .Include(e => e.Marcas)
                    .Where(e => e.Id == equipoId)
                    .FirstOrDefaultAsync();

                if (equipo == null)
                {
                    _logger?.LogWarning("No se encontró equipo con ID: {EquipoId}", equipoId);
                    return null;
                }

                // Mapear en memoria para evitar problemas con valores nulos
                var equipoMapeado = new Equipo
                {
                    Id = equipo.Id,
                    Hostname = equipo.Hostname ?? string.Empty,
                    Serie = equipo.Serie ?? string.Empty,
                    Modelo = equipo.Modelo ?? string.Empty,
                    TipoAdquisicion = equipo.TipoAdquisicion ?? string.Empty,
                    FechaCompra = equipo.FechaCompra,
                    Procesador = equipo.Procesador ?? string.Empty,
                    Memoria = equipo.Memoria ?? string.Empty,
                    Disco = equipo.Disco ?? string.Empty,
                    FichaActivo = equipo.FichaActivo ?? string.Empty,
                    Facturas = equipo.Facturas ?? string.Empty,
                    Orden_compra = equipo.Orden_compra ?? string.Empty,
                    Estado = equipo.Estado,
                    EmpresaId = equipo.EmpresaId,
                    DispositivoId = equipo.DispositivoId,
                    MarcasId = equipo.MarcasId,
                    Empresa = equipo.Empresa != null ? new Empresa
                    {
                        Id = equipo.Empresa.Id,
                        NomEmpresa = equipo.Empresa.NomEmpresa ?? "Sin nombre",
                        Direccion = equipo.Empresa.Direccion ?? "Sin dirección",
                        StEmpresa = equipo.Empresa.StEmpresa
                    } : null,
                    Dispositivo = equipo.Dispositivo != null ? new Dispositivo
                    {
                        Id = equipo.Dispositivo.Id,
                        NomDispositivo = equipo.Dispositivo.NomDispositivo ?? "Sin nombre",
                        EstadoDp = equipo.Dispositivo.EstadoDp
                    } : null,
                    Marcas = equipo.Marcas != null ? new Marcas
                    {
                        Id = equipo.Marcas.Id,
                        NameMarca = equipo.Marcas.NameMarca ?? "Sin nombre",
                        Estado = equipo.Marcas.Estado
                    } : null
                };

                _logger?.LogInformation("Detalle completo obtenido para equipo ID: {EquipoId}", equipoId);

                return equipoMapeado;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al obtener detalle completo del equipo ID: {EquipoId}", equipoId);
                throw new Exception($"Error al obtener detalle completo del equipo: {ex.Message}", ex);
            }
        }

        public async Task<Asignacion?> GetAsignacionVigenteAsync(long equipoId)
        {
            try
            {
                _logger?.LogInformation("Buscando asignación vigente para equipo ID: {EquipoId}", equipoId);

                var asignacion = await _context.Set<Asignacion>()
                    .AsNoTracking()
                    .Include(a => a.Usuario)
                        .ThenInclude(u => u!.Empresa)
                    .Include(a => a.Usuario)
                        .ThenInclude(u => u!.Cargo)
                    .Include(a => a.Equipo)
                    .Where(a => a.EquipoId == equipoId && a.StPrestamo == 1)
                    .OrderByDescending(a => a.FPrestamo)
                    .FirstOrDefaultAsync();

                if (asignacion != null)
                {
                    _logger?.LogInformation("Asignación vigente encontrada - ID: {AsignacionId}, Usuario: {UsuarioNombre}",
                        asignacion.Id,
                        asignacion.Usuario != null ? $"{asignacion.Usuario.Nombres} {asignacion.Usuario.Apellidos}" : "Sin usuario");
                }
                else
                {
                    _logger?.LogInformation("No se encontró asignación vigente para equipo ID: {EquipoId}", equipoId);
                }

                return asignacion;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al obtener asignación vigente para equipo ID: {EquipoId}", equipoId);
                throw new Exception($"Error al obtener asignación vigente: {ex.Message}", ex);
            }
        }
    }
}