namespace Parcial2_Peliculas_LeonardoVentura;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnMovieTapped(object sender, TappedEventArgs e)
    {
        if (sender is Border border && border.BindingContext is Models.Movie movie)
        {
            var viewModel = (ViewModels.PeliculasViewModel)BindingContext;
            viewModel.PeliculaSeleccionada = movie;
        }
    }
}