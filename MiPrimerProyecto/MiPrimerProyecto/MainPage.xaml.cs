
using MiPrimerProyecto.Data;
using MiPrimerProyecto.Models;

namespace MiPrimerProyecto;

public partial class MainPage : ContentPage
{
    private readonly DatabaseService _database;

    public MainPage()
    {
        InitializeComponent();

        _database = new DatabaseService();

        CargarUsuarios();
    }

    private async void CargarUsuarios()
    {
        try
        {
            await _database.InicializarAsync();

            var usuarios = await _database.ObtenerUsuariosAsync();

            listaUsuarios.ItemsSource = usuarios;
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Error",
                "No se pudieron cargar los usuarios: " + ex.Message,
                "Aceptar");
        }
    }

    private async void GuardarUsuario_Clicked(
        object sender, EventArgs e)
    {
        string nombre = txtNombre.Text?.Trim() ?? "";
        string correo = txtCorreo.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(nombre) ||
            string.IsNullOrWhiteSpace(correo))
        {
            await DisplayAlert(
                "Aviso",
                "Debes completar todos los campos.",
                "Aceptar");

            return;
        }

        try
        {
            Usuario nuevoUsuario = new Usuario
            {
                Nombre = nombre,
                Correo = correo
            };

            await _database.GuardarUsuarioAsync(nuevoUsuario);

            txtNombre.Text = "";
            txtCorreo.Text = "";

            await CargarUsuariosAsync();

            await DisplayAlert(
                "Éxito",
                "El usuario fue guardado correctamente.",
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Error",
                "No se pudo guardar el usuario: " + ex.Message,
                "Aceptar");
        }
    }

    private async Task CargarUsuariosAsync()
    {
        var usuarios = await _database.ObtenerUsuariosAsync();

        listaUsuarios.ItemsSource = usuarios;
    }
}
