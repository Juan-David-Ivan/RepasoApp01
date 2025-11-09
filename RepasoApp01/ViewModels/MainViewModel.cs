using System.Threading.Tasks;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RepasoApp01.Data;
using RepasoApp01.Services;

namespace RepasoApp01.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] private string _greeting = "Welcome to Avalonia!";
    [ObservableProperty] private string imageUrl;
    [ObservableProperty] private AvaloniaList<Usuario> listaUsuarios=new();

    [RelayCommand]
    public async Task ObtenerUsuariosAsync()
    {
        ListaUsuarios = await new DBService().ObtenerTodosLosUsuarios();
    }

    [RelayCommand]
    public async Task RegisterUserAsync()
    {
        var authservice = new GoogleAuthService();
        Usuario usuario = await authservice.LoginAsync(new Usuario());
        ImageUrl = usuario.ImageUrl;

    }

    [RelayCommand]
    public async Task LoginUsuarioAsync(Usuario user)
    {
        var authservice = new GoogleAuthService();
        var usuario = await authservice.LoginAsync(user);
    }
}