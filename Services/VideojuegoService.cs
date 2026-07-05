using GestionVideojuegos.Models;
using System.Linq;

namespace GestionVideojuegos.Services
{
    public class VideojuegoService
    {
        private List<Videojuego> videojuegos = new List<Videojuego>();

        public List<Videojuego> ObtenerTodos()
        {
            return videojuegos;
        }

        public bool Agregar(Videojuego videojuego)
        {
            if (videojuegos.Any(v => v.Id == videojuego.Id))
                return false;

            videojuegos.Add(videojuego);
            return true;
        }

        public bool Eliminar(int id)
        {
            var juego = videojuegos.FirstOrDefault(v => v.Id == id);

            if (juego == null)
                return false;

            videojuegos.Remove(juego);
            return true;
        }
    }
}