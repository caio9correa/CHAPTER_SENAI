using Chapter.WebApi.Contexts;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;

namespace Chapter.WebApi.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ChapterContext _context;

        public UsuarioRepository(ChapterContext context)
        {
            _context = context;
        }

        public Usuario Login(string email, string senha)
        {
            // Obs.: o db.sql guarda a senha em texto puro. Em um sistema real
            // o ideal é armazenar um hash (ex.: BCrypt) e comparar o hash.
            return _context.Usuarios.FirstOrDefault(u => u.Email == email && u.Senha == senha);
        }
    }
}
