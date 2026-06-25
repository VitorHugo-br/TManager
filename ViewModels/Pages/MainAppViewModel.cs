using CommunityToolkit.Mvvm.ComponentModel;

namespace TManager.ViewModels.Pages;

public partial class MainAppViewModel : ObservableObject
{
    [ObservableProperty]
    private string _welcomeMessage = "Bem-vindo! Login realizado com sucesso.";
}