using Microsoft.AspNetCore.Mvc;
using PracticaMvcCore2MQMP.Models;
using PracticaMvcCore2MQMP.Repositories;

namespace PracticaMvcCore2MQMP.ViewComponents
{
    public class MenuGenerosViewComponent: ViewComponent
    {
        private RepositoryLibros repo;

        public MenuGenerosViewComponent (RepositoryLibros repo)
        {
            this.repo = repo;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Generos> generos = await this.repo.GetGenerosAsync();
            return View(generos);
        }
    }
}
