
using SQLite;

namespace MiPrimerProyecto.Models
{
    public class Usuario
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(150)]
        public string Correo { get; set; } = string.Empty;
    }
}
