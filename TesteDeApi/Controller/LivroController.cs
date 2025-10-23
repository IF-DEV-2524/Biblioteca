using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TesteDeApi.Models;
using TesteDeApi.Services.Author;
using TesteDeApi.Services.Livros;
using TesteDeApi.Data.Dto.BookDto;

namespace TesteDeApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class LivroController : ControllerBase
    {
        private readonly LivrosInterface _livrosInterface;
        public LivroController(LivrosInterface livrosInterface)
        {
            _livrosInterface = livrosInterface;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseModel<List<LivrosModel>>>> ListBooks()
        {
            var resp =  await _livrosInterface.ListBooks();
            if (resp.Status)
            {
                return Ok(resp);
            }
            else
            {
                return BadRequest(resp);
            }
        }


        [HttpGet("/idBook:{idBook}")]
        public async Task<ActionResult<ResponseModel<LivrosModel>>> SearchBookById(int idBook)
        {
            var resp = await _livrosInterface.SearchBookById(idBook);
            if (resp.Status)
            {
                return Ok(resp);
            }
            else
            {
                return BadRequest(resp);
            }
        }

        [HttpPost]
        public async Task<ActionResult<ResponseModel<List<LivrosModel>>>> CreationBook (BookCreationDto bookDto, string AuthorName,string surname, DateTime DataDeNascimento)
        {
            var resp = await _livrosInterface.CreationBook(bookDto, AuthorName, surname, DataDeNascimento);
            if (resp.Status)
            {
                return Ok(resp);
            }
            else
            {
                return BadRequest(resp);
            }
        }

        [HttpPut]
        public async Task<ActionResult<ResponseModel<List<LivrosModel>>>> EditionBook(BookEditionDto bookDto, string titleNew)
        {
            var resp = await _livrosInterface.EditionBook(bookDto, titleNew);
            if (resp.Status)
            {
                return Ok(resp);
            }
            else
            {
                return BadRequest(resp);
            }
        }

        [HttpDelete("{idBook}")]
        public async Task<ActionResult<ResponseModel<List<LivrosModel>>>> DeleteBook(int idBook)
        {
            var resp = await _livrosInterface.DeleteBook(idBook);
            if (resp.Status)
            {
                return Ok(resp);
            }
            else
            {
                return BadRequest(resp);
            }
        }


    }
}
