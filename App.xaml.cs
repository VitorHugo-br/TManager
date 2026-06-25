using System.Configuration;
using System.Data;
using System.Windows;
using TManager.ViewModels.Pages;
using TManager.ViewModels.Windows;

namespace TManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var loginViewModel = new LoginViewModel();
            var mainWindowViewModel = new MainWindowViewModel(loginViewModel);

            var mainWindow = new MainWindow
            {
                DataContext = mainWindowViewModel
            };

            mainWindow.Show();
        }
    }

}
