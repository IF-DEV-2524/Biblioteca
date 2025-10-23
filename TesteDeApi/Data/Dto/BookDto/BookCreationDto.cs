using System.Text.Json.Serialization;
using TesteDeApi.Data.Dto.AuthorDto;
using TesteDeApi.Models;

namespace TesteDeApi.Data.Dto.BookDto
{
    public class BookCreationDto
    {
        public string Title { get; set; }
        [JsonIgnore]
        public int AuthorId { get; set; }
    }
}
