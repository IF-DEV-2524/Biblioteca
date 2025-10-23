using System.Text.Json.Serialization;

namespace TesteDeApi.Models
{
    public class LivrosModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        // chave estrangeira
        [JsonIgnore]
        public AuthorModel AuthorModel { get; set; }


    }
}
