using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TesteDeApi.Data.Dto.AuthorDto;
using TesteDeApi.Models;
using TesteDeApi.Services.Author;

namespace TesteDeApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly AuthorInterface _authorInterface;
        public AuthorController(AuthorInterface authorInterface)
        {
            _authorInterface = authorInterface;
        }

        [HttpGet()]
        public async Task<ActionResult<ResponseModel<List<AuthorModel>>>> Authors()
        {
            var resp = await _authorInterface.ListAuthors();
            if (resp.Status)
            {
                return Ok(resp);
            }
            else
            {
                return BadRequest(resp);
            }
        }

        [HttpGet("id:{id}")]
        public async Task<ActionResult<ResponseModel<List<AuthorModel>>>> AuthorById(int id)
        {
            var resp = await _authorInterface.AuthorById(id);
            if (resp.Status)
            {
                return Ok(resp);
            }
            else
            {
                return BadRequest(resp);
            }
        }

        [HttpGet("idLivro:{idLivroAuthor}")]
        public async Task<ActionResult<ResponseModel<List<AuthorModel>>>> AuthorByBookId(int idLivroAuthor)
        {
            var resp = await _authorInterface.AuthorByBookId(idLivroAuthor);
            if (resp.Status)
            {
                return Ok(resp);
            }
            else
            {
                return BadRequest(resp);
            }
        }

        [HttpPost("")]
        public async Task<ActionResult<ResponseModel<List<AuthorModel>>>> CreationAuthor(AuthorCriacaoDto author)
        {
            var autores = await _authorInterface.CreationAuthor(author);

            if (autores.Status)
            {
                return Ok(autores);
            }
            else
            {
                return BadRequest(autores);
            }
        }


        [HttpDelete("{idAuthor}")]
        public async Task<ActionResult<ResponseModel<List<AuthorModel>>>> DeleteAuthor(int idAuthor)
        {
            var autores = await _authorInterface.DeleteAuthor(idAuthor);

            if (autores.Status)
            {
                return Ok(autores);
            }
            else
            {
                return BadRequest(autores);
            }
        }

        [HttpPut("")]
        public async Task<ActionResult<ResponseModel<List<AuthorModel>>>> Author(AuthorEdicaoDto author)
        {
            var autores = await _authorInterface.EditAuthor(author);

            if (autores.Status)
            {
                return Ok(autores);
            }
            else
            {
                return BadRequest(autores);
            }
        }

    }
    
}
