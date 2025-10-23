using TesteDeApi.Data.Dto.AuthorDto;
using TesteDeApi.Models;

namespace TesteDeApi.Services.Author
{
    public interface AuthorInterface
    {

        Task<ResponseModel<List<AuthorModel>>> ListAuthors();

        Task<ResponseModel<AuthorModel>> AuthorById(int idAuthor);

        Task<ResponseModel<AuthorModel>> AuthorByBookId(int idLivro);

        Task<ResponseModel<List<AuthorModel>>> CreationAuthor(AuthorCriacaoDto author);

        Task<ResponseModel<List<AuthorModel>>> EditAuthor(AuthorEdicaoDto authorDto);
        Task<ResponseModel<List<AuthorModel>>> DeleteAuthor(int idAuthor);
    }
}
