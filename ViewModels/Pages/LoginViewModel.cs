using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace TManager.ViewModels.Pages;

public partial class LoginViewModel : ObservableObject
{
    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    /// <summary>
    /// Disparado quando o login é validado com sucesso.
    /// A MainWindow escuta esse evento para trocar para a tela principal.
    /// </summary>
    public event EventHandler? LoginSucceeded;

    [RelayCommand]
    private void Login()
    {
        // TODO: substituir pela validação real (API, banco, serviço de auth, etc.)
        if (Username == "admin" && Password == "1234")
        {
            HasError = false;
            ErrorMessage = string.Empty;
            LoginSucceeded?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            HasError = true;
            ErrorMessage = "Usuário ou senha inválidos.";
        }
    }
}