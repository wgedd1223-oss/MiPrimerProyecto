
using SQLite;
using MiPrimerProyecto.Models;

namespace MiPrimerProyecto.Data
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService()
        {
            string ruta = Path.Combine(
                FileSystem.AppDataDirectory,
                "usuarios.db3");

            _database = new SQLiteAsyncConnection(ruta);
        }

        public async Task InicializarAsync()
        {
            await _database.CreateTableAsync<Usuario>();
        }

        public async Task<int> GuardarUsuarioAsync(Usuario usuario)
        {
            await InicializarAsync();

            return await _database.InsertAsync(usuario);
        }

        public async Task<List<Usuario>> ObtenerUsuariosAsync()
        {
            await InicializarAsync();

            return await _database.Table<Usuario>()
                                  .ToListAsync();
        }
    }
}
