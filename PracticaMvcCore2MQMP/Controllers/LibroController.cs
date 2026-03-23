using Microsoft.AspNetCore.Mvc;
using PracticaMvcCore2MQMP.Extensions;
using PracticaMvcCore2MQMP.Filters;
using PracticaMvcCore2MQMP.Models;
using PracticaMvcCore2MQMP.Repositories;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PracticaMvcCore2MQMP.Controllers
{
    public class LibroController : Controller
    {
        private RepositoryLibros repo;

        public LibroController (RepositoryLibros repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index(int? idLibro, int? idGenero)
        {
            if (idLibro != null)
            {
                List<int> carrito;
                if (HttpContext.Session.GetObject<List<int>>("CARRITO") != null)
                {
                    carrito = HttpContext.Session.GetObject<List<int>>("CARRITO");
                }
                else
                {
                    carrito = new List<int>();
                }
                carrito.Add(idLibro.Value);
                HttpContext.Session.SetObject("CARRITO", carrito);
            }

            List<Libros> libros;
            if (idGenero != null)
            {
                libros = await this.repo.GetLibrosByGeneroAsync(idGenero.Value);
            }
            else
            {
               libros  = await this.repo.GetLibrosAsync();
            }
            return View(libros);
        }

        public async Task<IActionResult> Details(int idLibro)
        {
            Libros libro = await this.repo.GetLibroByIdAsync(idLibro);
            return View(libro);
        }

        #region CARRITO
        public async Task<IActionResult> Carrito(int? idEliminar)
        {
            List<int> carrito = HttpContext.Session.GetObject<List<int>>("CARRITO");
            if (carrito == null)
            {
                return View();
            }
            else
            {
                int total = 0;
                if (idEliminar != null)
                {
                    carrito.Remove(idEliminar.Value);
                    if (carrito.Count() == 0)
                    {
                        HttpContext.Session.Remove("CARRITO");
                    }
                    else
                    {
                        HttpContext.Session.SetObject("CARRITO", carrito);
                    }
                }
                List<Libros> libros = await this.repo.GetLibrosByIdsAsync(carrito);
                foreach (Libros libro in libros)
                {
                    total += libro.Precio;
                }
                ViewBag.Total = total;
                return View(libros);
            }
        }
        #endregion

        #region COMPRAR
        [AuthorizeUsuarios]
        public async Task<IActionResult> Comprar()
        {
            int idUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            List<int> cubos = HttpContext.Session.GetObject<List<int>>("CARRITO");
            await this.repo.InsertarPedidoAsync(idUsuario, cubos);
            HttpContext.Session.Remove("CARRITO");
            return RedirectToAction("MisCompras");
        }
        #endregion

        #region MIS COMPRAS
        public async Task<IActionResult> MisCompras()
        {
            int idUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            List<VistaPedidos> pedidos = await this.repo.GetVistaPedidosUsuarioAsync(idUsuario);
            return View(pedidos);
        }
        #endregion

        #region USUARIO
        [AuthorizeUsuarios]
        public async Task<IActionResult> Perfil()
        {
            int idUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            Usuarios user = await this.repo.GetUsuarioAsync(idUsuario);
            return View(user);
        }
        #endregion
    }
}
