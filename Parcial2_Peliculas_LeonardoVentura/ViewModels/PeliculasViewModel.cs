using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Parcial2_Peliculas_LeonardoVentura.Helpers;
using Parcial2_Peliculas_LeonardoVentura.Models;

namespace Parcial2_Peliculas_LeonardoVentura.ViewModels
{
    public class PeliculasViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly HttpClient _httpClient;
        private const string API_KEY = "6f145e6e0b440cf23a8ab2be7b780cfd";
        private const string BASE_URL = "https://api.themoviedb.org/3/search/movie";

        public ObservableCollection<Movie> Peliculas { get; set; }

        private string textoBusqueda;
        public string TextoBusqueda
        {
            get => textoBusqueda;
            set { textoBusqueda = value; OnPropertyChanged(); }
        }

        private bool estaBuscando;
        public bool EstaBuscando
        {
            get => estaBuscando;
            set { estaBuscando = value; OnPropertyChanged(); }
        }

        private Movie peliculaSeleccionada;
        public Movie PeliculaSeleccionada
        {
            get => peliculaSeleccionada;
            set
            {
                if (peliculaSeleccionada != value)
                {
                    peliculaSeleccionada = value;
                    OnPropertyChanged();
                    if (value != null)
                    {
                        MostrarDetalles(value);
                    }
                }
            }
        }

        public ICommand BuscarCommand { get; set; }

        public PeliculasViewModel()
        {
            _httpClient = new HttpClient();
            Peliculas = new ObservableCollection<Movie>();
            BuscarCommand = new RelayCommand(async () => await BuscarPeliculas());
        }

        private async Task BuscarPeliculas()
        {
            if (string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                await App.Current.Windows[0].Page.DisplayAlert("Aviso", "Ingresa el nombre de una película.", "OK");
                return;
            }

            EstaBuscando = true;
            Peliculas.Clear();

            try
            {
                string url = $"{BASE_URL}?api_key={API_KEY}&query={TextoBusqueda}&language=es-ES";
                var response = await _httpClient.GetFromJsonAsync<MovieSearchResponse>(url);

                if (response?.Results != null)
                {
                    foreach (var movie in response.Results)
                    {
                        Peliculas.Add(movie);
                    }
                }
            }
            catch (HttpRequestException)
            {
                await App.Current.Windows[0].Page.DisplayAlert("Error de Red", "No se pudo conectar a internet.", "OK");
            }
            catch (Exception ex)
            {
                await App.Current.Windows[0].Page.DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
            }
            finally
            {
                EstaBuscando = false;
            }
        }

        private async void MostrarDetalles(Movie movie)
        {
            var pagina = App.Current?.Windows[0].Page;
            if (pagina != null)
            {
                await pagina.DisplayAlert(
                    movie.Title,
                    $"Año: {movie.ReleaseDate}\nCalificación: ⭐ {movie.VoteAverage:F1}/10\n\nSinopsis:\n{movie.Overview}",
                    "Cerrar");
            }
            PeliculaSeleccionada = null;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}