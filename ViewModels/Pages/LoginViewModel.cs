using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text.Json;
using TManager.Api.Interfaces;
using TManager.utils;

namespace TManager.ViewModels.Pages;

public partial class LoginViewModel : ObservableObject
{
    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    private readonly ITManagerApiConnection _apiConnection;

    /// <summary>
    /// Disparado quando o login é validado com sucesso.
    /// A MainWindow escuta esse evento para trocar para a tela principal.
    /// </summary>
    public event EventHandler? LoginSucceeded;

    public LoginViewModel(ITManagerApiConnection apiConnection)
    {
        _apiConnection = apiConnection;
    }

    [RelayCommand]
    private async Task Login()
    {
        var token = await _apiConnection.loginAsync(Email, Password);
        using JsonDocument doc = JsonDocument.Parse(token);
        token = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;

        if (token == null)
        {
            HasError = true;
            ErrorMessage = "Login failed. Please check your credentials.";
            return;
        }

        Redis.Set("token", token);

        HasError = false;
        ErrorMessage = string.Empty;
        LoginSucceeded?.Invoke(this, EventArgs.Empty);
    }
}