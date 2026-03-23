using Microsoft.EntityFrameworkCore;
using PracticaMvcCore2MQMP.Data;
using PracticaMvcCore2MQMP.Models;

namespace PracticaMvcCore2MQMP.Repositories
{
    public class RepositoryLibros
    {
        private LibrosContext context;

        public RepositoryLibros(LibrosContext context)
        {
            this.context = context;
        }

        public async Task<List<Libros>> GetLibrosAsync()
        {
            return await this.context.Libros.ToListAsync();
        }

        public async Task<List<Generos>> GetGenerosAsync()
        {
            return await this.context.Generos.ToListAsync();
        }

        public async Task<List<Libros>> GetLibrosByGeneroAsync(int idGenero)
        {
            return await this.context.Libros.Where(l => l.IdGenero == idGenero).ToListAsync();
        }

        public async Task<Libros> GetLibroByIdAsync(int idLibro)
        {
            return await this.context.Libros.FirstOrDefaultAsync(l => l.IdLibro == idLibro);
        }

        public async Task<List<Libros>> GetLibrosByIdsAsync(List<int> ids)
        {
            return await this.context.Libros.Where(l => ids.Contains(l.IdLibro)).ToListAsync();
        }

        public async Task InsertarPedidoAsync(int idUsuario, List<int> idsLibros)
        {
            int idFactura = this.context.Pedidos.Max(p => p.IdFactura) + 1;
            foreach(int id in idsLibros)
            {
                int idPedido = this.context.Pedidos.Max(p => p.IdPedido) + 1;
                int cantidad = 1;
                DateTime fecha = DateTime.Now;
                Pedido pedido = new Pedido
                {
                    IdPedido = idPedido,
                    IdFactura = idFactura,
                    Fecha = fecha,
                    IdUsuario = idUsuario,
                    Cantidad = cantidad,
                    IdLibro = id
                };
                this.context.Pedidos.Add(pedido);
            }
            await this.context.SaveChangesAsync();
        }

        public async Task<List<VistaPedidos>> GetVistaPedidosUsuarioAsync(int idUsuario)
        {
            return await this.context.VistaPedidos.Where(v => (int)v.IdUsuario == (int)idUsuario).ToListAsync();
        }

        public async Task<Usuarios> LogInUsuarioAsync(string username, string password)
        {
            return await this.context.Usuarios.Where(e => e.Pass == password && e.Nombre == username).FirstOrDefaultAsync();
        }

        public async Task<Usuarios> GetUsuarioAsync(int idUsuario)
        {
            return await this.context.Usuarios.FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);
        }
    }
}
