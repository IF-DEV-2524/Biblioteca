using Microsoft.EntityFrameworkCore;
using TesteDeApi.Models;

namespace TesteDeApi.Data
{
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Construtor do contexto do banco de dados
        /// </summary>
        /// <param name="options">Opções de conexão com o banco de dados</param>
        ///  Como base temos as opções que seram recebidas
        ///  Recebe informações de conexão com o banco de dados como servidor, etc
        ///  informação esatara em appSettings.json
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        // Define suas DbSets aqui
        public DbSet<AuthorModel> Author { get; set; }
        public DbSet<LivrosModel> Livros { get; set; }
    }
}
