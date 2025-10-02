using Avalonia.Controls;
using Avalonia.Interactivity;
using GirriPideras.ViewModels;
using System.Linq;

namespace GirriPideras.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            DataContext = new LoginViewModel();
        }

        private void InitializeComponent()
        {
            Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
        }

        private async void OnLoginClick(object? sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
            {
                var loginTxt = this.FindControl<TextBox>("LoginTxt");
                var passwordTxt = this.FindControl<TextBox>("PasswordTxt");
                
                if (loginTxt != null)
                {
                    vm.Username = loginTxt.Text ?? string.Empty;
                }
                if (passwordTxt != null)
                {
                    vm.Password = passwordTxt.Text ?? string.Empty;
                }
                
                var ok = await vm.TryLoginAsync();
                if (ok && Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
                {
                    var mainViewModel = new MainWindowViewModel();
                    var main = new MainWindow
                    {
                        DataContext = mainViewModel
                    };
                    
                    if (App.CurrentUser != null)
                    {
                        var wizard = mainViewModel.Wizards?.FirstOrDefault(w => w.UserId == App.CurrentUser.IdUser);
                        if (wizard != null)
                        {
                            mainViewModel.CurrentWizard = wizard;
                        }
                    }
                    
                    desktop.MainWindow = main;
                    main.Show();
                    Close(true);
                }
            }
        }

        private void OnCloseClick(object? sender, RoutedEventArgs e)
        {
            Close(false);
        }
    }
}

