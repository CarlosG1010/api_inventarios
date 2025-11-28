


namespace Api_arquitectura.Data.Dto
{
    public class ActualizacionCreateDto
    {
        public string Nombre { get; set; }
        public string Serie { get; set; }
        public string Model { get; set; }
        public string Marca { get; set; }
        public DateTime FCompra { get; set; }
        public string Orden_compra { get; set; }
        public string? Observaciones { get; set; }
        public long EquipoId { get; set; }
        public IFormFile? File { get; set; }  // PDF opcional
    }

    public class ActualizacionUpdateDto
    {
        public string Nombre { get; set; }
        public string Serie { get; set; }
        public string Model { get; set; }
        public string Marca { get; set; }
        public DateTime FCompra { get; set; }
        public string Orden_compra { get; set; }
        public string? Observaciones { get; set; }
        public long EquipoId { get; set; }
        public IFormFile? File { get; set; }  // puede reemplazar al existente
    }

    public class ActualizacionResponseDto
    {
        public long Id { get; set; }
        public string Nombre { get; set; }
        public string Serie { get; set; }
        public string Model { get; set; }
        public string Marca { get; set; }
        public DateTime FCompra { get; set; }
        public string Orden_compra { get; set; }
        public string? Observaciones { get; set; }
        public string? Facturas { get; set; }
        public long EquipoId { get; set; }
        public string? EquipoSerie { get; set; }
        public string? EquipoHostname { get; set; }
    }
}
