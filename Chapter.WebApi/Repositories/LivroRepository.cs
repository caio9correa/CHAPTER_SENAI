using Chapter.WebApi.Contexts;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;

namespace Chapter.WebApi.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly ChapterContext _context;

        public LivroRepository(ChapterContext context)
        {
            _context = context;
        }

        public List<Livro> Listar()
        {
            return _context.Livros.ToList();
        }

        public Livro BuscarPorId(int id)
        {
            return _context.Livros.Find(id);
        }

        public void Cadastrar(Livro livro)
        {
            // O Id é gerado pelo banco (IDENTITY)
            livro.Id = 0;
            _context.Livros.Add(livro);
            _context.SaveChanges();
        }

        public bool Atualizar(int id, Livro livro)
        {
            Livro livroBuscado = _context.Livros.Find(id);

            if (livroBuscado == null)
            {
                return false;
            }

            livroBuscado.Titulo = livro.Titulo;
            livroBuscado.QuantidadePaginas = livro.QuantidadePaginas;
            livroBuscado.Disponivel = livro.Disponivel;

            _context.SaveChanges();
            return true;
        }

        public bool Deletar(int id)
        {
            Livro livroBuscado = _context.Livros.Find(id);

            if (livroBuscado == null)
            {
                return false;
            }

            _context.Livros.Remove(livroBuscado);
            _context.SaveChanges();
            return true;
        }
    }
}
