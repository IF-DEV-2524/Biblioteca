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
                }
                else
                {
                    Resp.Dados = author;
                    Resp.Mensagem = "Author localizado";
                }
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

                    // não podemos ter livros sem ter o seu respectivo author
                    if (livro == null)
                    {
                        Resp.Mensagem = "Nenhum registro localizado";
                        return Resp;

                    }

                    Resp.Dados = livro.AuthorModel;
                    Resp.Mensagem = "Author localizado";
                }
                else
                {
                    Resp.Mensagem = "Nenhum registro de author na base de dados";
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

        //Cria novo author
        public async Task<ResponseModel<List<AuthorModel>>> CreationAuthor(AuthorCriacaoDto author)
        {
            ResponseModel<List<AuthorModel>> Resp = new ResponseModel<List<AuthorModel>>();

            try
            {
                ValidacaoDeAuthor(author: author);

                // podemos implementar mais validações como por exemplo garantir que a diferença entre o ano inserido na data de nascimento - data atual é inferior a 150 anos, atualmente pela minha pesquisa o máximo registrado foi 122 anos
                // validação simples para data de nascimento
                if (author.DtaNascimento.Date > DateTime.Now.Date)
                    throw new Exception($"A data informada({author.DtaNascimento.ToString("dd/MM/yyyy")}) é superior ao data corrente({DateTime.Now.ToString("dd/MM/yyyy")})");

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

        // Edita author
        public async Task<ResponseModel<List<AuthorModel>>> EditAuthor(AuthorEdicaoDto authorDto)
        {
            ResponseModel<List<AuthorModel>> Resp = new ResponseModel<List<AuthorModel>>();

            try
            {
                var authorUpdate = await _context.Author.FirstOrDefaultAsync(fAuth => fAuth.Id == authorDto.Id);

                Resp.Status = true;

                // verifica se o author existe/foi encontrado
                if (authorUpdate == null)
                {
                    Resp.Mensagem = $"Author não localizado";
                    return Resp;
                }

                // valida informações do author
                ValidacaoDeAuthor(authordto: authorDto);

                // indica se é necessário atualizar o banco
                bool needsUpdating = false;

                #region Valida campos de Edição
                if (!authorUpdate.Name.Equals(authorDto.Name))
                {
                    needsUpdating = true;
                    authorUpdate.Name = authorDto.Name;
                }

                if (!authorUpdate.Sobrenome.Equals(authorDto.Sobrenome))
                {
                    needsUpdating = true;
                    authorUpdate.Sobrenome = authorDto.Sobrenome;
                }

                if (authorUpdate.DataNascimento.Date != authorDto.DataNascimento.Date)
                {
                    needsUpdating = true;
                    authorUpdate.DataNascimento = authorDto.DataNascimento;
                }
                #endregion

                // a ideia aqui é evitar que o banco seja atualizado sem necessidade
                if (needsUpdating)
                {
                    // atualiza as informações
                    // update no banco
                    _context.Author.Update(authorUpdate);

                    // salva as alterações
                    await _context.SaveChangesAsync();
                    // atualiza a lista

                    Resp.Mensagem = "Author Editado com sucesso";
                }
                else
                {
                    Resp.Mensagem = $"Nenhum campo alterado pois as informações passadas são iguais as que já existem para o author {authorUpdate.Name}";
                }

                Resp.Dados = await _context.Author.ToListAsync();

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
                // busca identificar o author que desejamos deletar
                var authorDel = await _context.Author.FirstOrDefaultAsync(fAuth => fAuth.Id == idAuthor);

                Resp.Status = true;

                if (authorDel == null)
                {
                    Resp.Mensagem = $"Não existe author cujo id seja: {idAuthor}";
                    return Resp;
                }

                // busca os livros relacionados a esse author
                var livrosDoAuthor = await _context.Livros.Include(i => i.AuthorModel).Where(w => w.AuthorModel.Id == idAuthor).ToListAsync();

                // verifica se existe livros relacionados a esse author
                if (livrosDoAuthor.Count != 0)
                {
                    _context.Livros.RemoveRange(livrosDoAuthor);
                }

                // remove author  no banco
                _context.Author.Remove(authorDel);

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

        /// <summary>
        /// verifica que as informações do author são válidas em caso de criação e update
        /// </summary>
        /// <param name="author">author de criação</param>
        /// <param name="authordto">author de edição</param>
        /// <exception cref="Exception"></exception>
        private static void ValidacaoDeAuthor(AuthorCriacaoDto author = null, AuthorEdicaoDto authordto = null)
        {

            string name = null;
            string sobrenome = null;
            DateTime dtanasc = new DateTime();

            #region Verifica qual Objeto passou informações
            // verifica qual objeto foi passado
            if (author != null)
            {
                name = author.Name;
                sobrenome = author.Sobrenome;
                dtanasc = author.DtaNascimento;
            }

            if (authordto != null)
            {
                name = authordto.Name;
                sobrenome = authordto.Sobrenome;
                dtanasc = authordto.DataNascimento;
            }

            if (author != null && authordto != null)
            {
                throw new Exception("Validação de author inválida.\nFavor analisar informações passadas.");
            }
            #endregion

            // campos não podem ser nulos ou vazios e a data não pode ser igual a data atual pois não tem como um livri ser feito por alguém que nasceu na data corrente.
            // seria interessante colocar uma data mínima de idade do author porém essa informação varia demais e depende de muitos fatores
            if (name.ToLower().Equals("string") || sobrenome.ToLower().Equals("string") || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(sobrenome) || dtanasc == DateTime.Now)
            {
                throw new Exception("Author possui dados inválidos(Campos vazios).\nFavor analisar informações passadas.");
            }
        }

    }
}
