using Api_arquitectura.Entity;
using Api_arquitectura.Repositories;
using ClosedXML.Excel; 


namespace Api_arquitectura.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }
        public async Task InsertAsync(Usuario usuario)
        {
            await _repository.InsertAsync(usuario);
        }

        public async Task UpdateAsync(Usuario usuario)
        {
            await _repository.UpdateAsync(usuario);
        }
        public async Task<Usuario?> FindByIdAsync(long id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Usuario>> FindAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<Usuario>> BuscarPorNombresAsync(string nombres)
        {
            return await _repository.FindByNombresContainingAsync(nombres);
        }

        public async Task<IEnumerable<Usuario>> ListAllUsersDescAsync()
        {
            return await _repository.GetAllDescendingAsync();
        }

        public async Task<byte[]> ExportAllUsersToExcelAsync()
        {
            var usuarios = await _repository.FindUsuarioWithEmpresaAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Usuarios");

            string[] headers = { "ID", "NOMBRES", "APELLIDOS", "CORREO", "CARGO", "ESTADO USUARIO", "EMPRESA" };
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
            }

            int row = 2;
            foreach (var usuario in usuarios)
            {
                worksheet.Cell(row, 1).Value = usuario.Id;
                worksheet.Cell(row, 2).Value = usuario.Nombres;
                worksheet.Cell(row, 3).Value = usuario.Apellidos;
                worksheet.Cell(row, 4).Value = usuario.Correo;
                worksheet.Cell(row, 5).Value = usuario.Cargo?.name_cargo ?? "";

                string estadoTexto = usuario.Estado == 1 ? "ACTIVO" : "DE BAJA";
                worksheet.Cell(row, 6).Value = estadoTexto;

                worksheet.Cell(row, 7).Value = usuario.Empresa?.NomEmpresa ?? "";
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public async Task<Usuario> CambiarEstadoAsync(long id, int nuevoEstado)
        {
            if (nuevoEstado != 0 && nuevoEstado != 1)
            {
                throw new ArgumentException("El estado debe ser 0 (Devuelto) o 1 (Vigente)");
            }
            var usuario = await _repository.GetByIdAsync(id);
            if (usuario == null)
            {
                throw new InvalidOperationException($"Usuario con ID {id} no encontrado.");
            }

            usuario.Estado = nuevoEstado;
            return await _repository.UpdateAsync(usuario);
        }

        public async Task<IEnumerable<Usuario>> ListarPorEmpresaYEstadoAsync(long empresaId, int estado)
        {
            return await _repository.FindByEmpresaIdAndEstadoAsync(empresaId, estado);
        }
    }
}