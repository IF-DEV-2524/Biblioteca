using System.Text.Json.Serialization;

namespace TesteDeApi.Models
{
    public class AuthorModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Sobrenome { get; set; }
        public DateTime DataNascimento { get; set; }
        [JsonIgnore] // no json de criação é ignorado pq é apenas para relacionar o livro model e author model
        public ICollection<LivrosModel> Livros { get; set; }
    }
}
