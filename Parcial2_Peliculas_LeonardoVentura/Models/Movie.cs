using System.Text.Json.Serialization;

namespace Parcial2_Peliculas_LeonardoVentura.Models
{
    public class Movie
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("overview")]
        public string Overview { get; set; }

        [JsonPropertyName("release_date")]
        public string ReleaseDate { get; set; }

        [JsonPropertyName("vote_average")]
        public double VoteAverage { get; set; }

        [JsonPropertyName("poster_path")]
        public string PosterPath { get; set; }

        public string PosterUrl => string.IsNullOrEmpty(PosterPath)
            ? "https://via.placeholder.com/500x750?text=No+Image"
            : $"https://image.tmdb.org/t/p/w500{PosterPath}";
    }
}