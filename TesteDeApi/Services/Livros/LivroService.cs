using Azure;
using Microsoft.EntityFrameworkCore;
using TesteDeApi.Data;
using TesteDeApi.Data.Dto.BookDto;
using TesteDeApi.Data.Dto.AuthorDto;
using TesteDeApi.Models;

namespace TesteDeApi.Services.Livros
{
    public class LivroService : LivrosInterface
    {
        // propriedade privada de leitura
        private readonly AppDbContext _context;
        // teremos acesso ao banco
        public LivroService(AppDbContext context)
        {
            _context = context;

        }

        /// <summary>
        /// Retorna a lista de livros
        /// </summary>
        /// <returns>lista livros presentes na base de dados</returns>
        public async Task<ResponseModel<List<LivrosModel>>> ListBooks()
        {
            ResponseModel<List<LivrosModel>> Resp = new ResponseModel<List<LivrosModel>>();

            try
            {
                var booksList = await _context.Livros.ToListAsync();

                Resp.Status = true;
                if (booksList == null)
                {
                    Resp.Mensagem = $"Lista de livros carregada com sucesso.";
                }
                else
                {
                    Resp.Dados = booksList;
                    Resp.Mensagem = $"Lista de livros carregada com sucesso.\nTotal de livros : {booksList.Count}";
                }
            }
            catch (Exception ex)
            {
                Resp.Mensagem = $"{"Não foram identificados livros"}";
                Resp.Status = false;
            }
            return Resp;
        }

        /// <summary>
        /// Busca por Livro baseado no Id
        /// </summary>
        /// <param name="idBook">Id do livro na base</param>
        /// <returns>Retorna o livro desejado</returns>
        public async Task<ResponseModel<LivrosModel>> SearchBookById(int idBook)
        {
            ResponseModel<LivrosModel> Resp = new ResponseModel<LivrosModel>();
            Resp.Status = true;

            try
            {
                var booksList = await _context.Livros.FirstOrDefaultAsync(fBook => fBook.Id == idBook);

                if (booksList != null)
                {
                    Resp.Dados = booksList;
                    Resp.Mensagem = $"Livro localizado.";

                }
                else
                {
                    Resp.Mensagem = $"Nenhum livro localizado com o Id : {idBook}";
                }
            }
            catch (Exception ex)
            {
                Resp.Mensagem = $"{ex.Message}";
                Resp.Status = false;
            }
            return Resp;
        }

        /// <summary>
        /// Cria um novo livro
        /// </summary>
        /// <param name="bookDto">informações base para a criação de um novo livro, nessas informações não consideramos id pois é autoencrementado</param>
        /// <returns> Retorna a lista de livros atualizada contendo o livro inserido no final com contexto de Fila</returns>
        public async Task<ResponseModel<List<LivrosModel>>> CreationBook(BookCreationDto bookDto, string AuthorName, string surname, DateTime DataDeNascimento)
        {
            var Resp = new ResponseModel<List<LivrosModel>>();

            // valida data de nascimento do autor, se superior a data atual quer dizer que é inválida, poderiamos ter inclusas outras validações porém como treino não há necessidade
            if (DataDeNascimento > DateTime.Now)
            {
                Resp.Mensagem = $"Data de Nascimento inválida pois é maior que a data atual({DateTime.Now.Date})";
                Resp.Status = false;
            }
            else
            {
                try
                {
                    // Buscar autor existente
                    AuthorModel author = await _context.Author
                        .FirstOrDefaultAsync(a =>
                            a.Name.ToLower() == AuthorName.ToUpper() &&
                            a.Sobrenome.ToLower() == surname.ToUpper() &&
                            a.DataNascimento.Date == DataDeNascimento.Date);


                    if (author == null)
                    {
                        // Criar novo autor
                        author = new AuthorModel
                        {
                            Name = AuthorName,
                            Sobrenome = surname,
                            DataNascimento = DataDeNascimento
                        };
                        _context.Author.Add(author);
                    }

                    // Criar o livro e associar o autor
                    var bookNew = new LivrosModel
                    {
                        Titulo = bookDto.Title.ToUpper(),
                        AuthorModel = author
                    };

                    _context.Livros.Add(bookNew);
                    await _context.SaveChangesAsync();

                    Resp.Dados = await _context.Livros
                        .Include(l => l.AuthorModel)
                        .ToListAsync();

                    Resp.Mensagem = "Livro criado com sucesso!";
                    Resp.Status = true;
                }
                catch (Exception ex)
                {
                    Resp.Mensagem = $"Falha ao criar livro: {ex.Message}";
                    Resp.Status = false;
                }
            }

            return Resp;
        }


        /// <summary>
        /// Edita Livro
        /// </summary>
        /// <param name="bookDto">Informações do livro que serão utilizadas para identificar o livro buscado e para Editar</param>
        /// <returns>Retorna o livro atualizado em caso de sucesso(livro identificado e atualizado). Caso não encontre o livro será sinalizado que õ livro não foi encontrado</returns>
        public async Task<ResponseModel<LivrosModel>> EditionBook(BookEditionDto bookDto, string titleNew)
        {
            ResponseModel<LivrosModel> Resp = new ResponseModel<LivrosModel>();
            Resp.Status = true;
            try
            {
                var book = await _context.Livros.FirstOrDefaultAsync(fBook => fBook.Id == bookDto.Id);

                if (book != null)
                {
                    if (!book.Titulo.Trim().ToUpper().Equals(titleNew.Trim().ToUpper()))
                    {
                        // atribui novo título de livro
                        book.Titulo = titleNew.ToUpper();

                        _context.Livros.Update(book);

                        await _context.SaveChangesAsync();

                        Resp.Dados = book;
                        Resp.Mensagem = $"Livro Atualizado.";
                    }
                    else
                    {
                        Resp.Mensagem = $"Nenhuma diferença entre o título existente e o novo título.";
                    }
                }
                else
                {
                    Resp.Mensagem = $"Nenhum livro localizado com o Id : {bookDto.Id}";
                }

            }
            catch (Exception ex)
            {
                Resp.Mensagem = $"{ex.Message}";
                Resp.Status = false;
            }
            return Resp;
        }

        /// <summary>
        ///  Método de deleção
        /// </summary>
        /// <param name="idBook">Id de identificação do livro</param>
        /// <returns>Após realizar a deleção, ele retorna a lista atualizada de livros, caso não existe um livro com o idInformado então informamos que o livro em questão não existe</returns>
        public async Task<ResponseModel<List<LivrosModel>>> DeleteBook(int idBook)
        {
            ResponseModel<List<LivrosModel>> Resp = new ResponseModel<List<LivrosModel>>();

            Resp.Status = true;

            try
            {
                LivrosModel bookDelete = await _context.Livros.Include(i => i.AuthorModel).FirstOrDefaultAsync(fBook => fBook.Id == idBook);

                if (bookDelete != null)
                {
                    int qtdAuthor = Convert.ToInt32(_context.Livros.Include(i => i.AuthorModel).Count(s => s.AuthorModel.Id == bookDelete.AuthorModel.Id)); // buscamos por todos os livros que possuem o autorautor

                    if (qtdAuthor != 0) // quanto tivermos apenas um autor relacionado ao livro, podemos deletar o author da base pois na livrartia já não temos livros desse author
                    {
                        var author = await _context.Author.FirstOrDefaultAsync(fa => fa.Id == bookDelete.AuthorModel.Id);

                        if (author != null)
                        {
                            _context.Author.Remove(author);
                        }
                    }

                    _context.Livros.Remove(bookDelete); // já podemos remover o livro pois o mesmo foi encontrado

                    await _context.SaveChangesAsync();

                    Resp.Dados = await _context.Livros.ToListAsync();
                    Resp.Mensagem = "Livro deletado com sucesso";
                }
                else
                {
                    Resp.Mensagem = "Nenhum livro localizado para exclusão";
                }
            }
            catch (Exception Ex)
            {
                Resp.Mensagem = "Falha ao deletar livro";
                Resp.Status = false;
            }
            return Resp;
        }
    }
}
