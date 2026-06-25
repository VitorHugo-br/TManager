using CommunityToolkit.Mvvm.ComponentModel;
using TManager.ViewModels.Pages;

namespace TManager.ViewModels.Windows;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private string _applicationTitle = "TManager";

    [ObservableProperty]
    private object? _currentView;

    public LoginViewModel LoginViewModel { get; }

    public MainWindowViewModel(LoginViewModel loginViewModel)
    {
        LoginViewModel = loginViewModel;
        LoginViewModel.LoginSucceeded += OnLoginSucceeded;

        // Tela inicial: login
        CurrentView = LoginViewModel;
    }

    private void OnLoginSucceeded(object? sender, EventArgs e)
    {
        CurrentView = new MainAppViewModel();
    }
}