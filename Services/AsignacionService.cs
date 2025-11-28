using Api_arquitectura.Data.Dto;
using Api_arquitectura.Entity;
using Api_arquitectura.Repositories;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Api_arquitectura.Services
{
    public class AsignacionService : IAsignacionService
    {
        private readonly IAsignacionRepository _repository;
        private readonly IEquipoRepository _equipoRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public AsignacionService(
            IAsignacionRepository repository,
            IEquipoRepository equipoRepository,
            IUsuarioRepository usuarioRepository)
        {
            _repository = repository;
            _equipoRepository = equipoRepository;
            _usuarioRepository = usuarioRepository;

            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async Task<IEnumerable<Asignacion>> FindAllAsync()
            => await _repository.FindAllAsync();

        public async Task<IEnumerable<Asignacion>> FindByEstadoAsync(int estado)
        {
            if (estado != 0 && estado != 1)
            {
                throw new ArgumentException("El estado debe ser 0 (Devuelto) o 1 (Vigente)");
            }
            return await _repository.FindByEstadoAsync(estado);
        }

        public async Task<Asignacion?> FindByIdAsync(long id)
            => await _repository.FindByIdAsync(id);

        public async Task<Asignacion> InsertAsync(Asignacion asignacion)
        {
            var equipo = await _equipoRepository.GetByIdAsync(asignacion.EquipoId);
            if (equipo == null)
            {
                throw new ArgumentException("El equipo especificado no existe.");
            }

            var usuario = await _usuarioRepository.GetByIdAsync(asignacion.UsuarioId);
            if (usuario == null)
            {
                throw new ArgumentException("El usuario especificado no existe.");
            }

            var existeCode = await _repository.ExistsCodeAsync(asignacion.CodeAsigned);
            if (existeCode)
            {
                throw new InvalidOperationException($"Ya existe una asignación con el código '{asignacion.CodeAsigned}'.");
            }

            // Validar que el equipo NO tenga una asignación vigente
            var asignacionVigente = await _repository.ObtenerAsignacionVigenteDelEquipoAsync(asignacion.EquipoId);
            if (asignacionVigente != null)
            {
                throw new InvalidOperationException(
                    $"El equipo tiene una asignación vigente con código: {asignacionVigente.CodeAsigned}");
            }

            asignacion.StPrestamo = 1;
            asignacion.FDevolucion = null;

            // ✅ NUEVO: Cambiar estado del equipo a 1 (Asignado)
            await _equipoRepository.ActualizarEstadoAsync(asignacion.EquipoId, 1);

            return await _repository.InsertAsync(asignacion);
        }

        public async Task<Asignacion> UpdateAsync(Asignacion asignacion)
        {
            var existingAsignacion = await _repository.FindByIdAsync(asignacion.Id);
            if (existingAsignacion == null)
            {
                throw new ArgumentException("Asignación no encontrada.");
            }

            var equipo = await _equipoRepository.GetByIdAsync(asignacion.EquipoId);
            if (equipo == null)
            {
                throw new ArgumentException("El equipo especificado no existe.");
            }

            var usuario = await _usuarioRepository.GetByIdAsync(asignacion.UsuarioId);
            if (usuario == null)
            {
                throw new ArgumentException("El usuario especificado no existe.");
            }

            var existeCode = await _repository.ExistsCodeAsync(asignacion.CodeAsigned, asignacion.Id);
            if (existeCode)
            {
                throw new InvalidOperationException($"Ya existe una asignación con el código '{asignacion.CodeAsigned}'.");
            }

            // Si se está cambiando el equipo
            if (existingAsignacion.EquipoId != asignacion.EquipoId)
            {
                // Validar que el nuevo equipo NO tenga asignación vigente
                var asignacionVigente = await _repository.ObtenerAsignacionVigenteDelEquipoAsync(
                    asignacion.EquipoId,
                    asignacion.Id);

                if (asignacionVigente != null)
                {
                    throw new InvalidOperationException(
                        $"El equipo tiene una asignación vigente con código: {asignacionVigente.CodeAsigned}");
                }

                // ✅ NUEVO: Cambiar estado del equipo antiguo a 2 (Disponible)
                await _equipoRepository.ActualizarEstadoAsync(existingAsignacion.EquipoId, 2);

                // ✅ NUEVO: Cambiar estado del nuevo equipo a 1 (Asignado)
                await _equipoRepository.ActualizarEstadoAsync(asignacion.EquipoId, 1);
            }

            return await _repository.UpdateAsync(asignacion);
        }

        public async Task DeleteAsync(long id)
            => await _repository.DeleteAsync(id);

        // CAMBIAR ESTADO DE LA ASIGNACIÓN
        public async Task<Asignacion?> CambiarEstadoAsync(long id, int nuevoEstado)
        {
            if (nuevoEstado != 0 && nuevoEstado != 1)
            {
                throw new ArgumentException("El estado debe ser 0 (Devuelto) o 1 (Vigente)");
            }
            return await _repository.CambiarEstadoAsync(id, nuevoEstado);
        }

        // ✅ MODIFICADO: Cerrar asignación y cambiar estado del equipo a 2 (Disponible)
        public async Task<Asignacion?> CerrarAsignacionAsync(long id)
        {
            var asignacion = await _repository.FindByIdAsync(id);
            if (asignacion == null)
            {
                throw new ArgumentException($"No se encontró la asignación con ID: {id}");
            }

            if (asignacion.StPrestamo == 0)
            {
                throw new InvalidOperationException("La asignación ya está cerrada.");
            }

            // ✅ NUEVO: Cambiar estado del equipo a 2 (Disponible)
            await _equipoRepository.ActualizarEstadoAsync(asignacion.EquipoId, 2);

            return await _repository.CerrarAsignacionAsync(id);
        }

        public async Task<byte[]> GeneratePdfAsync(long id)
        {
            var asignacion = await _repository.FindByIdAsync(id);
            if (asignacion == null)
                throw new ArgumentException("Asignación no encontrada.");

            var primary = Colors.Blue.Darken3;
            var accent = Colors.Grey.Lighten3;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(0.8f, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontColor(Colors.Black));

                    page.Header().Background(primary).Padding(20).Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("DATOS DE ASIGNACION DE EQUIPO")
                                .FontSize(22).SemiBold().FontColor(Colors.White);
                            col.Item().Text($"Codigo de asignacion: {asignacion.CodeAsigned}")
                                .FontSize(12).FontColor(Colors.Grey.Lighten3);
                        });
                    });

                    page.Content().PaddingVertical(15).Column(column =>
                    {
                        column.Spacing(25);
                        column.Item().Background(accent).Padding(15).Border(1).BorderColor(Colors.Grey.Lighten1)
                              .Element(ComposeAsignacionInfo);
                        column.Item().Background(Colors.White).Padding(15).BorderBottom(1).BorderColor(accent)
                              .Element(ComposeEquipoInfo);
                        column.Item().Background(Colors.White).Padding(15).BorderBottom(1).BorderColor(accent)
                              .Element(ComposeUsuarioInfo);
                        column.Item().PaddingTop(20).Element(ComposeFirmas);
                    });

                    page.Footer().AlignCenter().Text($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}")
                        .FontSize(9).FontColor(Colors.Grey.Medium);
                });
            });

            return document.GeneratePdf();

            void ComposeAsignacionInfo(IContainer c) => c.Column(col =>
            {
                col.Item().Text("Información de la Asignación")
                   .FontSize(16).SemiBold().FontColor(primary);
                col.Item().PaddingTop(8).Table(t =>
                {
                    t.ColumnsDefinition(x => { x.ConstantColumn(140); x.RelativeColumn(); });
                    Cell(t, "Fecha Préstamo:", asignacion.FPrestamo.ToString("dd/MM/yyyy"));
                    if (asignacion.FDevolucion.HasValue)
                        Cell(t, "Fecha Devolución:", asignacion.FDevolucion.Value.ToString("dd/MM/yyyy"));
                    Cell(t, "Estado:", asignacion.StPrestamo == 1 ? "VIGENTE" : "DEVUELTO",
                        asignacion.StPrestamo == 1 ? Colors.Green.Medium : Colors.Red.Medium);
                    Cell(t, "Ubicación:", asignacion.Ubicacion ?? "No especificada");
                    Cell(t, "Observaciones:", asignacion.Observaciones ?? "Ninguna");
                });
            });

            void ComposeEquipoInfo(IContainer c) => c.Column(col =>
            {
                col.Item().Text("Datos del Equipo")
                   .FontSize(16).SemiBold().FontColor(primary);
                col.Item().PaddingTop(8).Table(t =>
                {
                    t.ColumnsDefinition(x => { x.ConstantColumn(140); x.RelativeColumn(); });
                    Cell(t, "Hostname:", asignacion.Equipo?.Hostname);
                    Cell(t, "Serie:", asignacion.Equipo?.Serie);
                    Cell(t, "Modelo:", asignacion.Equipo?.Modelo);
                    Cell(t, "Marca:", asignacion.Equipo?.Marcas?.NameMarca);
                    Cell(t, "Tipo:", asignacion.Equipo?.Dispositivo?.NomDispositivo);
                    Cell(t, "Procesador:", asignacion.Equipo?.Procesador);
                    Cell(t, "Memoria:", asignacion.Equipo?.Memoria);
                    Cell(t, "Disco:", asignacion.Equipo?.Disco);
                    Cell(t, "Ficha Activo:", asignacion.Equipo?.FichaActivo);
                });
            });

            void ComposeUsuarioInfo(IContainer c) => c.Column(col =>
            {
                col.Item().Text("Datos del Usuario")
                   .FontSize(16).SemiBold().FontColor(primary);
                col.Item().PaddingTop(8).Table(t =>
                {
                    t.ColumnsDefinition(x => { x.ConstantColumn(140); x.RelativeColumn(); });
                    Cell(t, "Nombres:", asignacion.Usuario?.Nombres);
                    Cell(t, "Apellidos:", asignacion.Usuario?.Apellidos);
                    Cell(t, "Correo:", asignacion.Usuario?.Correo);
                    Cell(t, "Area:", asignacion.Usuario?.Cargo?.name_cargo);
                    Cell(t, "Empresa:", asignacion.Usuario?.Empresa?.NomEmpresa);
                });
            });

            void ComposeFirmas(IContainer c) => c.Row(row =>
            {
                row.Spacing(40);
                Firma(row.RelativeItem(), "Usuario que entrega");
                Firma(row.RelativeItem(), "Usuario que recibe");
            });

            void Cell(TableDescriptor t, string label, string? value, string? color = null)
            {
                t.Cell().Text(label).SemiBold();
                var txt = t.Cell().Text(value ?? "No especificado");
                if (!string.IsNullOrEmpty(color)) txt.FontColor(color);
            }
            void Firma(IContainer c, string titulo) => c.Column(col =>
            {
                col.Item().AlignCenter().Text(titulo).FontSize(12).SemiBold();
                col.Item().PaddingTop(35).AlignCenter().Text("_________________________");
                col.Item().AlignCenter().Text("Firma").FontSize(10).FontColor(Colors.Grey.Medium);
            });
        }

        public async Task<AsignacionesUsuarioResponseDTO?> GetAsignacionesByUsuarioIdAsync(long usuarioId)
        {
            var usuario = await _repository.GetUsuarioByIdAsync(usuarioId);
            if (usuario == null)
            {
                return null;
            }

            var asignaciones = await _repository.GetAsignacionesByUsuarioIdAsync(usuarioId);

            var asignacionesDTO = asignaciones.Select(a => new AsignacionDTO
            {
                Id = a.Id,
                CodeAsigned = a.CodeAsigned,
                Observaciones = a.Observaciones,
                FPrestamo = a.FPrestamo,
                FDevolucion = a.FDevolucion,
                Ubicacion = a.Ubicacion,
                StPrestamo = a.StPrestamo,
                EstadoPrestamo = a.StPrestamo == 1 ? "Activo" : "Devuelto",
                Equipo = new EquipoAsignacionDTO
                {
                    Id = a.Equipo!.Id,
                    Hostname = a.Equipo.Hostname,
                    Serie = a.Equipo.Serie,
                    Modelo = a.Equipo.Modelo,
                    TipoAdquisicion = a.Equipo.TipoAdquisicion,
                    FechaCompra = a.Equipo.FechaCompra,
                    Procesador = a.Equipo.Procesador,
                    Memoria = a.Equipo.Memoria,
                    Disco = a.Equipo.Disco,
                    FichaActivo = a.Equipo.FichaActivo,
                    NombreMarca = a.Equipo.Marcas?.NameMarca ?? "N/A",
                    NombreDispositivo = a.Equipo.Dispositivo?.NomDispositivo ?? "N/A"
                }
            }).ToList();

            var response = new AsignacionesUsuarioResponseDTO
            {
                UsuarioId = usuario.Id,
                NombreCompleto = $"{usuario.Nombres} {usuario.Apellidos}",
                Correo = usuario.Correo,
                TotalAsignaciones = asignacionesDTO.Count,
                AsignacionesActivas = asignacionesDTO.Count(a => a.StPrestamo == 1),
                AsignacionesDevueltas = asignacionesDTO.Count(a => a.StPrestamo != 1),
                Asignaciones = asignacionesDTO
            };

            return response;
        }
    }
}