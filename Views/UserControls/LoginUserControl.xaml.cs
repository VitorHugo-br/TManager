using System.Windows.Controls;
using TManager.ViewModels.Pages;

namespace TManager.Views.UserControls;

public partial class LoginUserControl : UserControl
{
    public LoginUserControl()
    {
        InitializeComponent();
    }

    public LoginUserControl(LoginViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}