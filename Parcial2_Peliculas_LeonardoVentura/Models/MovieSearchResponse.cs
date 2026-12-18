using System.Text.Json.Serialization;

namespace Parcial2_Peliculas_LeonardoVentura.Models
{
    public class MovieSearchResponse
    {
        [JsonPropertyName("results")]
        public List<Movie> Results { get; set; }
    }
}