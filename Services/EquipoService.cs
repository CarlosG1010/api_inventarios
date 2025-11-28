using Api_arquitectura.Data.Dto;
using Api_arquitectura.Entity;
using Api_arquitectura.Repositories;
using ClosedXML.Excel;
using System.Drawing;
using System.Drawing.Imaging;
// AGREGAR ESTOS IMPORTS PARA CÓDIGO DE BARRAS:
using ZXing;
using ZXing.Common;

namespace Api_arquitectura.Services
{
    public class EquipoService : IEquipoService
    {
        private readonly IEquipoRepository _equipoRepository;
        private readonly ILogger<EquipoService>? _logger;

        public EquipoService(IEquipoRepository equipoRepository, ILogger<EquipoService>? logger = null)
        {
            _equipoRepository = equipoRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<EquipoResponseDto>> GetAllEquiposAsync()
        {
            try
            {
                var equipos = await _equipoRepository.GetAllAsync();
                if (equipos == null)
                {
                    _logger?.LogWarning("GetAllAsync returned null");
                    return new List<EquipoResponseDto>();
                }

                return equipos.Select(MapToResponseDto);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error en GetAllEquiposAsync");
                throw new Exception($"Error al obtener equipos: {ex.Message}", ex);
            }
        }

        public async Task<EquipoResponseDto?> GetEquipoByIdAsync(long id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger?.LogWarning("ID inválido: {Id}", id);
                    return null;
                }

                var equipo = await _equipoRepository.GetByIdAsync(id);
                return equipo != null ? MapToResponseDto(equipo) : null;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error en GetEquipoByIdAsync para ID: {Id}", id);
                throw new Exception($"Error al obtener equipo por ID: {ex.Message}", ex);
            }
        }

        public async Task<EquipoResponseDto> CreateEquipoAsync(EquipoDTO createEquipoDto)
        {
            try
            {
                if (createEquipoDto == null)
                    throw new ArgumentNullException(nameof(createEquipoDto), "Los datos del equipo no pueden ser nulos");

                ValidateRequiredFields(createEquipoDto);

                var equipo = new Equipo
                {
                    Hostname = createEquipoDto.Hostname?.Trim() ?? string.Empty,
                    Serie = createEquipoDto.Serie?.Trim() ?? string.Empty,
                    Modelo = createEquipoDto.Modelo?.Trim() ?? string.Empty,
                    TipoAdquisicion = createEquipoDto.TipoAdquisicion?.Trim() ?? string.Empty,
                    FechaCompra = createEquipoDto.FechaCompra,
                    Procesador = createEquipoDto.Procesador?.Trim(),
                    Memoria = createEquipoDto.Memoria?.Trim(),
                    Disco = createEquipoDto.Disco?.Trim(),
                    FichaActivo = createEquipoDto.FichaActivo?.Trim(),
                    Facturas = createEquipoDto.Facturas?.Trim(),
                    Orden_compra = createEquipoDto.Orden_compra?.Trim(),
                    Estado = 2,
                    EmpresaId = createEquipoDto.EmpresaId,
                    DispositivoId = createEquipoDto.DispositivoId,
                    MarcasId = createEquipoDto.MarcasId
                };

                var createdEquipo = await _equipoRepository.CreateAsync(equipo);
                if (createdEquipo == null)
                    throw new InvalidOperationException("Error al crear el equipo");

                return MapToResponseDto(createdEquipo);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error en CreateEquipoAsync");
                throw new Exception($"Error al crear equipo: {ex.Message}", ex);
            }
        }

        public async Task<EquipoResponseDto?> UpdateEquipoAsync(long id, UpdateEquipoDto updateEquipoDto)
        {
            try
            {
                if (id <= 0)
                    throw new ArgumentException("ID inválido", nameof(id));

                if (updateEquipoDto == null)
                    throw new ArgumentNullException(nameof(updateEquipoDto));

                var existingEquipo = await _equipoRepository.GetByIdAsync(id);
                if (existingEquipo == null)
                    return null;

                existingEquipo.Hostname = updateEquipoDto.Hostname?.Trim() ?? string.Empty;
                existingEquipo.Serie = updateEquipoDto.Serie?.Trim() ?? string.Empty;
                existingEquipo.Modelo = updateEquipoDto.Modelo?.Trim() ?? string.Empty;
                existingEquipo.TipoAdquisicion = updateEquipoDto.TipoAdquisicion?.Trim() ?? string.Empty;
                existingEquipo.FechaCompra = updateEquipoDto.FechaCompra;
                existingEquipo.Procesador = updateEquipoDto.Procesador?.Trim();
                existingEquipo.Memoria = updateEquipoDto.Memoria?.Trim();
                existingEquipo.Disco = updateEquipoDto.Disco?.Trim();
                existingEquipo.FichaActivo = updateEquipoDto.FichaActivo?.Trim();
                existingEquipo.Facturas = updateEquipoDto.Facturas?.Trim();
                existingEquipo.Estado = updateEquipoDto.Estado;
                existingEquipo.Orden_compra = updateEquipoDto.Orden_compra?.Trim();
                existingEquipo.EmpresaId = updateEquipoDto.EmpresaId;
                existingEquipo.DispositivoId = updateEquipoDto.DispositivoId;
                existingEquipo.MarcasId = updateEquipoDto.MarcasId;

                var updatedEquipo = await _equipoRepository.UpdateAsync(existingEquipo);
                return MapToResponseDto(updatedEquipo);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error en UpdateEquipoAsync para ID: {Id}", id);
                throw new Exception($"Error al actualizar equipo: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteEquipoAsync(long id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger?.LogWarning("Intento de eliminar con ID inválido: {Id}", id);
                    return false;
                }

                return await _equipoRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error en DeleteEquipoAsync para ID: {Id}", id);
                throw new Exception($"Error al eliminar equipo: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<EquipoAutocompleteDto>> GetEquiposDisponiblesAsync(string? query = null)
        {
            try
            {
                var equiposDisponibles = await _equipoRepository.GetEquiposDisponiblesAsync(query);
                return equiposDisponibles.Select(e => new EquipoAutocompleteDto
                {
                    Id = e.Id,
                    Serie = e.Serie ?? string.Empty,
                    Hostname = e.Hostname ?? string.Empty,
                    Modelo = e.Modelo ?? string.Empty,
                    DisplayText = $"{e.Serie ?? "SIN SERIE"} - {e.Hostname ?? "SIN HOSTNAME"} ({e.Modelo ?? "SIN MODELO"})"
                });
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error en GetEquiposDisponiblesAsync");
                throw new Exception($"Error al obtener equipos disponibles: {ex.Message}", ex);
            }
        }

        public async Task<byte[]> GenerateEquiposExcelAsync()
        {
            try
            {
                var equipos = await _equipoRepository.GetAllAsync();

                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Equipos");

                // Encabezados
                worksheet.Cell(1, 1).Value = "Hostname";
                worksheet.Cell(1, 2).Value = "Serie";
                worksheet.Cell(1, 3).Value = "Modelo";
                worksheet.Cell(1, 4).Value = "Tipo Adquisición";
                worksheet.Cell(1, 5).Value = "Fecha Compra";
                worksheet.Cell(1, 6).Value = "Procesador";
                worksheet.Cell(1, 7).Value = "Memoria";
                worksheet.Cell(1, 8).Value = "Disco";
                worksheet.Cell(1, 9).Value = "Estado";
                worksheet.Cell(1, 10).Value = "Orden Compra";
                worksheet.Cell(1, 11).Value = "Empresa";
                worksheet.Cell(1, 12).Value = "Dispositivo";
                worksheet.Cell(1, 13).Value = "Marca";

                var headerRange = worksheet.Range(1, 1, 1, 13);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                int row = 2;
                foreach (var equipo in equipos)
                {
                    worksheet.Cell(row, 1).Value = equipo.Hostname ?? string.Empty;
                    worksheet.Cell(row, 2).Value = equipo.Serie ?? string.Empty;
                    worksheet.Cell(row, 3).Value = equipo.Modelo ?? string.Empty;
                    worksheet.Cell(row, 4).Value = equipo.TipoAdquisicion ?? string.Empty;

                    // CORRECCIÓN: Manejo correcto de DateTime nullable
                    if (equipo.FechaCompra.HasValue)
                    {
                        worksheet.Cell(row, 5).Value = equipo.FechaCompra.Value.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        worksheet.Cell(row, 5).Value = "Sin fecha";
                    }

                    worksheet.Cell(row, 6).Value = equipo.Procesador ?? string.Empty;
                    worksheet.Cell(row, 7).Value = equipo.Memoria ?? string.Empty;
                    worksheet.Cell(row, 8).Value = equipo.Disco ?? string.Empty;
                    worksheet.Cell(row, 9).Value = equipo.Estado == 1 ? "Activo" : "Inactivo";
                    worksheet.Cell(row, 10).Value = equipo.Orden_compra ?? string.Empty;
                    worksheet.Cell(row, 11).Value = equipo.Empresa?.NomEmpresa ?? string.Empty;
                    worksheet.Cell(row, 12).Value = equipo.Dispositivo?.NomDispositivo ?? string.Empty;
                    worksheet.Cell(row, 13).Value = equipo.Marcas?.NameMarca ?? string.Empty;
                    row++;
                }

                worksheet.ColumnsUsed().AdjustToContents();

                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                return stream.ToArray();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al generar Excel");
                throw new Exception($"Error al generar Excel: {ex.Message}", ex);
            }
        }

        public async Task<byte[]> GenerateBarcodeAsync(string serie)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(serie))
                    throw new ArgumentException("La serie no puede estar vacía", nameof(serie));

                var writer = new BarcodeWriterPixelData
                {
                    Format = BarcodeFormat.CODE_128,
                    Options = new EncodingOptions
                    {
                        Height = 100,
                        Width = 300,
                        Margin = 10
                    }
                };

                var pixelData = writer.Write(serie);

                using var bitmap = new Bitmap(pixelData.Width, pixelData.Height, PixelFormat.Format32bppRgb);
                var bitmapData = bitmap.LockBits(new Rectangle(0, 0, pixelData.Width, pixelData.Height),
                    ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);

                try
                {
                    System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
                }
                finally
                {
                    bitmap.UnlockBits(bitmapData);
                }

                var finalHeight = bitmap.Height + 60;
                using var finalBitmap = new Bitmap(bitmap.Width, finalHeight);
                using var graphics = Graphics.FromImage(finalBitmap);

                graphics.Clear(Color.White);
                graphics.DrawImage(bitmap, 0, 0);

                using var font = new Font("Arial", 10, FontStyle.Bold);
                using var brush = new SolidBrush(Color.Black);

                var stringFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                var textY = bitmap.Height + 10;
                var textRect = new Rectangle(0, textY, bitmap.Width, 20);
                graphics.DrawString($"SN: {serie}", font, brush, textRect, stringFormat);

                textRect.Y += 25;
                graphics.DrawString($"ACTIVO FIJO {DateTime.Now.Year}", font, brush, textRect, stringFormat);

                using var stream = new MemoryStream();
                finalBitmap.Save(stream, ImageFormat.Png);
                return stream.ToArray();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al generar código de barras para serie: {Serie}", serie);
                throw new Exception($"Error al generar código de barras: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<EquipoResponseDto>> ListarEquiposPorEmpresaYEstadoAsync(long empresaId, int estado)
        {
            try
            {
                _logger?.LogInformation("Listando equipos por EmpresaId: {EmpresaId} y Estado: {Estado}", empresaId, estado);

                var equipos = await _equipoRepository.GetEquiposFiltradosAsync(empresaId, estado);

                if (equipos == null || !equipos.Any())
                {
                    _logger?.LogWarning("No se encontraron equipos para EmpresaId: {EmpresaId} y Estado: {Estado}", empresaId, estado);
                    return new List<EquipoResponseDto>();
                }

                var equiposDto = equipos.Select(MapToResponseDto).ToList();

                _logger?.LogInformation("Se encontraron {Count} equipos para EmpresaId: {EmpresaId} y Estado: {Estado}",
                    equiposDto.Count, empresaId, estado);

                return equiposDto;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error en ListarEquiposPorEmpresaYEstadoAsync");
                throw new Exception($"Error al listar equipos por empresa y estado: {ex.Message}", ex);
            }
        }

        private static void ValidateRequiredFields(EquipoDTO dto)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.Hostname)) errors.Add("Hostname es requerido");
            if (string.IsNullOrWhiteSpace(dto.Serie)) errors.Add("Serie es requerida");
            if (string.IsNullOrWhiteSpace(dto.Modelo)) errors.Add("Modelo es requerido");
            if (string.IsNullOrWhiteSpace(dto.TipoAdquisicion)) errors.Add("TipoAdquisicion es requerido");
            if (dto.EmpresaId <= 0) errors.Add("EmpresaId debe ser mayor a 0");
            if (dto.DispositivoId <= 0) errors.Add("DispositivoId debe ser mayor a 0");
            if (dto.MarcasId <= 0) errors.Add("MarcasId debe ser mayor a 0");

            if (errors.Any())
                throw new ArgumentException($"Campos inválidos: {string.Join(", ", errors)}");
        }

        private static EquipoResponseDto MapToResponseDto(Equipo equipo)
        {
            if (equipo == null)
                throw new ArgumentNullException(nameof(equipo), "El equipo no puede ser nulo");

            try
            {
                return new EquipoResponseDto
                {
                    Id = equipo.Id,
                    Hostname = equipo.Hostname ?? string.Empty,
                    Serie = equipo.Serie ?? string.Empty,
                    Modelo = equipo.Modelo ?? string.Empty,
                    TipoAdquisicion = equipo.TipoAdquisicion ?? string.Empty,
                    FechaCompra = equipo.FechaCompra ?? DateTime.MinValue, // CORRECCIÓN
                    Procesador = equipo.Procesador ?? string.Empty,
                    Memoria = equipo.Memoria ?? string.Empty,
                    Disco = equipo.Disco ?? string.Empty,
                    FichaActivo = equipo.FichaActivo ?? string.Empty,
                    Facturas = equipo.Facturas ?? string.Empty,
                    Orden_compra = equipo.Orden_compra ?? string.Empty,
                    Estado = equipo.Estado,
                    EmpresaId = equipo.EmpresaId,
                    EmpresaNombre = GetSafeName(equipo.Empresa?.NomEmpresa, "Sin empresa"),
                    DispositivoId = equipo.DispositivoId,
                    DispositivoNombre = GetSafeName(equipo.Dispositivo?.NomDispositivo, "Sin dispositivo"),
                    MarcasId = equipo.MarcasId,
                    MarcasNombre = GetSafeName(equipo.Marcas?.NameMarca, "Sin marca")
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en mapeo de EquipoResponseDto: {ex.Message}", ex);
            }
        }

        private static string GetSafeName(string? name, string defaultValue)
        {
            return string.IsNullOrWhiteSpace(name) ? defaultValue : name.Trim();
        }

        public async Task<EquiposPaginadosResponseDto> GetEquiposPaginadosAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger?.LogInformation("Servicio: Obteniendo equipos paginados - Página: {PageNumber}, Tamaño: {PageSize}",
                    pageNumber, pageSize);

                var (equipos, totalCount) = await _equipoRepository.GetEquiposPaginadosAsync(pageNumber, pageSize);

                var equiposDto = equipos.Select(MapToResponseDto).ToList();

                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var response = new EquiposPaginadosResponseDto
                {
                    Equipos = equiposDto,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    HasPreviousPage = pageNumber > 1,
                    HasNextPage = pageNumber < totalPages
                };

                _logger?.LogInformation("Servicio: Se retornan {Count} equipos de {TotalCount} totales",
                    equiposDto.Count, totalCount);

                return response;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error en GetEquiposPaginadosAsync");
                throw new Exception($"Error al obtener equipos paginados: {ex.Message}", ex);
            }
        }

        public async Task<EquipoDetalleCompletoDto?> GetDetalleCompletoAsync(long equipoId)
        {
            try
            {
                if (equipoId <= 0)
                {
                    _logger?.LogWarning("ID de equipo inválido: {EquipoId}", equipoId);
                    return null;
                }

                _logger?.LogInformation("Servicio: Obteniendo detalle completo del equipo ID: {EquipoId}", equipoId);

                var equipo = await _equipoRepository.GetDetalleCompletoAsync(equipoId);

                if (equipo == null)
                {
                    _logger?.LogWarning("No se encontró el equipo con ID: {EquipoId}", equipoId);
                    return null;
                }

                var asignacionVigente = await _equipoRepository.GetAsignacionVigenteAsync(equipoId);

                var detalleCompleto = new EquipoDetalleCompletoDto
                {
                    EquipoId = equipo.Id,
                    Hostname = equipo.Hostname ?? string.Empty,
                    Serie = equipo.Serie ?? string.Empty,
                    Modelo = equipo.Modelo ?? string.Empty,
                    TipoAdquisicion = equipo.TipoAdquisicion ?? string.Empty,
                    FechaCompra = equipo.FechaCompra ?? DateTime.MinValue, // CORRECCIÓN
                    Procesador = equipo.Procesador ?? string.Empty,
                    Memoria = equipo.Memoria ?? string.Empty,
                    Disco = equipo.Disco ?? string.Empty,
                    FichaActivo = equipo.FichaActivo ?? string.Empty,
                    Facturas = equipo.Facturas ?? string.Empty,
                    Orden_compra = equipo.Orden_compra ?? string.Empty,
                    EstadoEquipo = equipo.Estado,
                    EmpresaId = equipo.EmpresaId,
                    EmpresaNombre = equipo.Empresa?.NomEmpresa ?? "Sin empresa",
                    EmpresaDireccion = equipo.Empresa?.Direccion ?? "Sin dirección",
                    DispositivoId = equipo.DispositivoId,
                    DispositivoNombre = equipo.Dispositivo?.NomDispositivo ?? "Sin dispositivo",
                    MarcaId = equipo.MarcasId,
                    MarcaNombre = equipo.Marcas?.NameMarca ?? "Sin marca",
                    TieneAsignacionVigente = asignacionVigente != null
                };

                if (asignacionVigente != null)
                {
                    detalleCompleto.AsignacionId = asignacionVigente.Id;
                    detalleCompleto.CodigoAsignacion = asignacionVigente.CodeAsigned ?? string.Empty;
                    detalleCompleto.FechaPrestamo = asignacionVigente.FPrestamo;
                    detalleCompleto.FechaDevolucion = asignacionVigente.FDevolucion;
                    detalleCompleto.Ubicacion = asignacionVigente.Ubicacion ?? string.Empty;
                    detalleCompleto.ObservacionesAsignacion = asignacionVigente.Observaciones ?? string.Empty;
                    detalleCompleto.EstadoAsignacion = asignacionVigente.StPrestamo;

                    if (asignacionVigente.Usuario != null)
                    {
                        detalleCompleto.UsuarioId = asignacionVigente.Usuario.Id;
                        detalleCompleto.UsuarioNombres = asignacionVigente.Usuario.Nombres ?? string.Empty;
                        detalleCompleto.UsuarioApellidos = asignacionVigente.Usuario.Apellidos ?? string.Empty;
                        detalleCompleto.UsuarioCorreo = asignacionVigente.Usuario.Correo ?? string.Empty;
                        detalleCompleto.UsuarioNombreCompleto =
                            $"{asignacionVigente.Usuario.Nombres ?? ""} {asignacionVigente.Usuario.Apellidos ?? ""}".Trim();

                        if (asignacionVigente.Usuario.Empresa != null)
                        {
                            detalleCompleto.UsuarioEmpresaId = asignacionVigente.Usuario.Empresa.Id;
                            detalleCompleto.UsuarioEmpresaNombre = asignacionVigente.Usuario.Empresa.NomEmpresa ?? string.Empty;
                        }

                        if (asignacionVigente.Usuario.Cargo != null)
                        {
                            detalleCompleto.CargoId = asignacionVigente.Usuario.Cargo.Id;
                            detalleCompleto.CargoNombre = asignacionVigente.Usuario.Cargo.name_cargo ?? string.Empty;
                        }
                    }
                }

                _logger?.LogInformation("Detalle completo obtenido exitosamente para equipo ID: {EquipoId}", equipoId);

                return detalleCompleto;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error en GetDetalleCompletoAsync para equipo ID: {EquipoId}", equipoId);
                throw new Exception($"Error al obtener detalle completo del equipo: {ex.Message}", ex);
            }
        }
    }
}