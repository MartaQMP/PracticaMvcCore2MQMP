using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using PracticaMvcCore2MQMP.Models;
using PracticaMvcCore2MQMP.Repositories;
using System.Security.Claims;

namespace PracticaMvcCore2MQMP.Controllers
{
    public class ManagedController : Controller
    {
        private RepositoryLibros repo;

        public ManagedController(RepositoryLibros repo)
        {
            this.repo = repo;
        }

        public IActionResult LogIn()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> LogIn(string username, string password)
        {
            Usuarios user = await this.repo.LogInUsuarioAsync(username, password);
            if (user != null)
            {
                ClaimsIdentity identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);
                Claim claimName = new Claim(ClaimTypes.Name, user.Nombre);
                identity.AddClaim(claimName);
                ClaimsPrincipal principal = new ClaimsPrincipal(identity);
                Claim claimId = new Claim(ClaimTypes.NameIdentifier, user.IdUsuario.ToString());
                identity.AddClaim(claimId);
                Claim claimImagen = new Claim("IMAGEN", user.Foto);
                identity.AddClaim(claimImagen);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                string controller = TempData["controller"].ToString();
                string action = TempData["action"].ToString();
                Console.WriteLine("------------------------------");
                Console.WriteLine("------------------------------");
                Console.WriteLine("------------------------------");
                Console.WriteLine("CONTROLLER: " + controller);
                Console.WriteLine("ACTION: " + action);
                Console.WriteLine("------------------------------");
                Console.WriteLine("------------------------------");
                Console.WriteLine("------------------------------");
                if (TempData["id"] != null)
                {
                    string id = TempData["id"].ToString();
                    return RedirectToAction(action, controller, new { id = id });
                }
                else
                {
                    return RedirectToAction(action, controller);
                }
            }
            else
            {
                ViewBag.Mensaje = "Credenciales incorrectas";
                return View();
            }
        }

        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Empleado");
        }

        public IActionResult ErrorAcceso()
        {
            return View();
        }
    }
}
