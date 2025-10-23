using Microsoft.EntityFrameworkCore;
using TesteDeApi.Data;
using TesteDeApi.Data.Dto.AuthorDto;
using TesteDeApi.Models;

namespace TesteDeApi.Services.Author
{
    public class AuthorService : AuthorInterface
    {
        // propriedade privada de leitura
        private readonly AppDbContext _context;
        // teremos acesso ao banco
        public AuthorService(AppDbContext context)
        {
            _context = context;
        }
        // Busca individual
        public async Task<ResponseModel<AuthorModel>> AuthorById(int idAuthor)
        {
            ResponseModel<AuthorModel> Resp = new ResponseModel<AuthorModel>();
            try
            {
                var author = await _context.Author.FirstOrDefaultAsync(fAuthor => fAuthor.Id == idAuthor);

                Resp.Status = true;

                if (author == null)
                {
                    Resp.Mensagem = "Nenhum registro localizado";
                    return Resp;
                }

                Resp.Dados = author;
                Resp.Mensagem = "EditAuthor localizado";

            }
            catch (Exception ex)
            {

                Resp.Mensagem = ex.Message;
                Resp.Status = false;
            }

            return Resp;
        }
        // Busca relacionando author ao seu respectivo livro
        public async Task<ResponseModel<AuthorModel>> AuthorByBookId(int idLivro)
        {
            ResponseModel<AuthorModel> Resp = new ResponseModel<AuthorModel>();

            try
            {
                // verifica se temos author em nossa base
                int qtdAuthors = await _context.Author.CountAsync();

                if (qtdAuthors != 0)
                {
                    var livro = await _context.Livros.Include(i => i.AuthorModel).FirstOrDefaultAsync(fLivro => fLivro != null && fLivro.Id == idLivro);

                    Resp.Status = true;

                    if (livro == null)
                    {
                        Resp.Mensagem = "Nenhum registro localizado";
                        return Resp;

                    }

                    Resp.Dados = livro.AuthorModel;
                    Resp.Mensagem = "EditAuthor localizado";
                }
                else 
                {
                    Resp.Mensagem = "Nenhum registro de author na base de dados";
                    return Resp;
                }


            }
            catch (Exception ex)
            {

                Resp.Mensagem = ex.Message;
                Resp.Status = false;
            }

            return Resp;
        }
        // lista de authores
        public async Task<ResponseModel<List<AuthorModel>>> ListAuthors()
        {
            ResponseModel<List<AuthorModel>> Resp = new ResponseModel<List<AuthorModel>>();
            try
            {
                var author = await _context.Author.ToListAsync();

                Resp.Dados = author;
                Resp.Mensagem = "Lista de autores carregada com sucesso";
                Resp.Status = true;

            }
            catch (Exception ex)
            {

                Resp.Mensagem = ex.Message;
                Resp.Status = false;

            }

            return Resp;
        }
        // cria novo author
        public async Task<ResponseModel<List<AuthorModel>>> CreationAuthor(AuthorCriacaoDto author)
        {
            ResponseModel<List<AuthorModel>> Resp = new ResponseModel<List<AuthorModel>>();

            try
            {
                // preenche objeto novo author
                var novoAuthor = new AuthorModel()
                {
                    Name = author.Name,
                    Sobrenome = author.Sobrenome,
                    DataNascimento = author.DtaNascimento
                };

                // adiciona no banco
                _context.Author.Add(novoAuthor);

                // salva as alterações
                await _context.SaveChangesAsync();

                // atualiza a lista
                Resp.Dados = await _context.Author.ToListAsync();
                Resp.Mensagem = "Author criado com sucesso";
                Resp.Status = true;
            }
            catch (Exception ex)
            {
                Resp.Mensagem = ex.Message;
                Resp.Status = false;
            }
            return Resp;
        }
        //edita author
        public async Task<ResponseModel<List<AuthorModel>>> EditAuthor(AuthorEdicaoDto authorDto)
        {
            ResponseModel<List<AuthorModel>> Resp = new ResponseModel<List<AuthorModel>>();

            try
            {
                var authorUpdate = await _context.Author.FirstOrDefaultAsync(fAuth => fAuth.Id == authorDto.Id);

                Resp.Status = true;

                if (authorUpdate == null)
                {
                    Resp.Mensagem = $"DeleteAuthor não localizado";
                    return Resp;
                }

                authorUpdate.Name = authorDto.Name;
                authorUpdate.Sobrenome = authorDto.Sobrenome;
                authorUpdate.DataNascimento = authorDto.DataNascimento;

                // update no banco
                _context.Author.Update(authorUpdate);

                // salva as alterações
                await _context.SaveChangesAsync();

                // atualiza a lista
                Resp.Dados = await _context.Author.ToListAsync();
                Resp.Mensagem = "DeleteAuthor Editado com sucesso";

            }
            catch (Exception ex)
            {
                Resp.Mensagem = ex.Message;
                Resp.Status = false;
            }
            return Resp;
        }
        // Deleta author
        public async Task<ResponseModel<List<AuthorModel>>> DeleteAuthor(int idAuthor)
        {

            ResponseModel<List<AuthorModel>> Resp = new ResponseModel<List<AuthorModel>>();

            try
            {

                var authorDel = await _context.Author.FirstOrDefaultAsync(fAuth => fAuth.Id == idAuthor);

                Resp.Status = true;

                if (authorDel == null)
                {
                    Resp.Mensagem = $"Não existe author cujo id seja: {idAuthor}";
                    return Resp;
                }

                // remove no banco
                _context.Author.Remove(authorDel);

                var livrosDoAuthor = await _context.Livros.Include(i => i.AuthorModel).Where(w => w.AuthorModel.Id == idAuthor).ToListAsync();

                if (livrosDoAuthor.Count != 0)
                {
                    _context.Livros.RemoveRange(livrosDoAuthor);
                }

                // salva as alterações
                await _context.SaveChangesAsync();

                // atualiza a lista
                Resp.Dados = await _context.Author.ToListAsync();
                Resp.Mensagem = "Author deletado com sucesso";

            }
            catch (Exception ex)
            {
                Resp.Mensagem = "Erro ao deletar Author";
                Resp.Status = false;
            }
            return Resp;

        }
    }
}
