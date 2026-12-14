using Microsoft.EntityFrameworkCore;
using Model;

namespace CadastroProjeto.Repository
{
    public class UsuarioRepository
    {
        private readonly UsuarioContext _context;

        public UsuarioRepository(UsuarioContext context)
        {
            _context = context;
        }

         public async Task Cadastrar(Usuarios usuario)
        {
            _context.Usuario.Add(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Emailexist(string Email)
        {
            return await _context.Usuario.AnyAsync(u => u.Email == Email);
       
        }

        public async Task<Usuarios?> FirstOrDefault(string Email)
        {
            return await _context.Usuario.FirstOrDefaultAsync(u => u.Email == Email);

        }

    }
}
