using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.WebApi.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class LivrosController : ControllerBase
    {
        private readonly ILivroRepository _livroRepository;

        public LivrosController(ILivroRepository livroRepository)
        {
            _livroRepository = livroRepository;
        }

        /// <summary>Lista todos os livros.</summary>
        /// <response code="200">Lista de livros</response>
        /// <response code="500">Erro interno</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<Livro>), StatusCodes.Status200OK)]
        public IActionResult Listar()
        {
            try
            {
                return Ok(_livroRepository.Listar());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao listar os livros.", detalhe = ex.Message });
            }
        }

        /// <summary>Busca um livro pelo id.</summary>
        /// <response code="200">Livro encontrado</response>
        /// <response code="404">Livro não encontrado</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Livro), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult BuscarPorId(int id)
        {
            try
            {
                Livro livro = _livroRepository.BuscarPorId(id);

                if (livro == null)
                {
                    return NotFound(new { mensagem = "Livro não encontrado." });
                }

                return Ok(livro);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar o livro.", detalhe = ex.Message });
            }
        }

        /// <summary>Cadastra um novo livro (requer autenticação).</summary>
        /// <response code="201">Livro criado</response>
        /// <response code="400">Dados inválidos</response>
        /// <response code="401">Não autenticado</response>
        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(Livro), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult Cadastrar(Livro livro)
        {
            try
            {
                _livroRepository.Cadastrar(livro);
                return CreatedAtAction(nameof(BuscarPorId), new { id = livro.Id }, livro);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao cadastrar o livro.", detalhe = ex.Message });
            }
        }

        /// <summary>Atualiza um livro existente (requer autenticação).</summary>
        /// <response code="204">Atualizado com sucesso</response>
        /// <response code="400">Dados inválidos</response>
        /// <response code="401">Não autenticado</response>
        /// <response code="404">Livro não encontrado</response>
        [Authorize]
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Atualizar(int id, Livro livro)
        {
            try
            {
                bool atualizado = _livroRepository.Atualizar(id, livro);

                if (!atualizado)
                {
                    return NotFound(new { mensagem = "Livro não encontrado." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao atualizar o livro.", detalhe = ex.Message });
            }
        }

        /// <summary>Exclui um livro (requer autenticação).</summary>
        /// <response code="204">Excluído com sucesso</response>
        /// <response code="401">Não autenticado</response>
        /// <response code="404">Livro não encontrado</response>
        [Authorize]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Deletar(int id)
        {
            try
            {
                bool deletado = _livroRepository.Deletar(id);

                if (!deletado)
                {
                    return NotFound(new { mensagem = "Livro não encontrado." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao deletar o livro.", detalhe = ex.Message });
            }
        }
    }
}
