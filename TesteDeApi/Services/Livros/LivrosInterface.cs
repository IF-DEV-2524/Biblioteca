using TesteDeApi.Data.Dto.BookDto;
using TesteDeApi.Models;

namespace TesteDeApi.Services.Livros
{
    public interface LivrosInterface
    {
        // Lista todos os livros
        Task<ResponseModel<List<LivrosModel>>> ListBooks();
        // lista livro por id
        Task<ResponseModel<LivrosModel>> SearchBookById(int idbook);
        // Cadastra um novo livro
        Task<ResponseModel<List<LivrosModel>>> CreationBook(BookCreationDto bookDto, string AuthorName, string surname, DateTime DataDeNascimento);
        // Edita um livro
        Task<ResponseModel<LivrosModel>> EditionBook(BookEditionDto bookDto, string titleNew);
        // Deleta um livro
        Task<ResponseModel<List<LivrosModel>>> DeleteBook(int idBook);
    }
}
