using Microsoft.AspNetCore.Mvc;
using tarea2_brandon.Models;

namespace tarea2_brandon.Controllers
{
    public class PeliculasController : Controller
    {
        // Simulación de datos
        private static List<Categoria> categorias = new List<Categoria>
        {
            new Categoria { Id = 1, Nombre = "Acción" },
            new Categoria { Id = 2, Nombre = "Comedia" },
            new Categoria { Id = 3, Nombre = "Terror" }
        };

        private static List<Pelicula> peliculas = new List<Pelicula>
        {
            new Pelicula { Id = 1, Titulo = "Rápidos y Furiosos", Director = "Justin Lin", CategoriaId = 1 },
            new Pelicula { Id = 2, Titulo = "Deadpool", Director = "Tim Miller", CategoriaId = 2 },
            new Pelicula { Id = 3, Titulo = "El Conjuro", Director = "James Wan", CategoriaId = 3 },
            new Pelicula { Id = 4, Titulo = "John Wick", Director = "Chad Stahelski", CategoriaId = 1 },
            new Pelicula { Id = 5, Titulo = "¿Qué pasó ayer?", Director = "Todd Phillips", CategoriaId = 2 }
        };

        public IActionResult Index()
{
    return View("~/Views/Home/Index.cshtml", categorias);  // 👈 Le pasa el modelo también
}


        public IActionResult PeliculasPorCategoria(int id)
        {
            var peliculasFiltradas = peliculas.Where(p => p.CategoriaId == id).ToList();
            ViewBag.NombreCategoria = categorias.FirstOrDefault(c => c.Id == id)?.Nombre;
            return View(peliculasFiltradas);
        }

        [HttpGet]
        public IActionResult AgregarDeseada()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AgregarDeseada(PeliculaDeseada model)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("Gracias", model);
            }

            return View(model);
        }

        public IActionResult Gracias(PeliculaDeseada model)
        {
            return View(model);
        }
    }
}
