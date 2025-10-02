using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Controls.ApplicationLifetimes;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using Wizard = GirriPideras.Data.Wizard;

namespace GirriPideras.Views;

public partial class EditWizardWindow : Window
{
    private Wizard? selectedWizard;
    private MainWindowViewModel? viewModel;

    public EditWizardWindow(Wizard? wizard = null)
    {
        InitializeComponent();
        selectedWizard = wizard;
        
        viewModel = new MainWindowViewModel();
        viewModel.RefreshData();
        DataContext = viewModel;
        
        SetupMentorsList();
        
        if (wizard != null)
        {
            Title = "Редактировать волшебника";
            LoadWizardData(wizard);
        }
        else
        {
            Title = "Добавить волшебника";
        }
    }

    private void SetupMentorsList()
    {
        if (viewModel?.Wizards == null) return;

        var availableMentors = selectedWizard != null 
            ? viewModel.Wizards.Where(w => w.IdWizard != selectedWizard.IdWizard).ToList()
            : viewModel.Wizards.ToList();

        MentorBox.ItemsSource = availableMentors;
    }

    private void LoadWizardData(Wizard wizard)
    {
        FnameBox.Text = wizard.Fname ?? "";
        NameBox.Text = wizard.Name ?? "";
        AgeBox.Text = wizard.Age?.ToString() ?? "";
        NumberGroupBox.Text = wizard.NumberGroup?.ToString() ?? "";
        AvatarUrlBox.Text = wizard.AvatarUrl ?? "";
        RustyAccessBox.IsChecked = wizard.RustyAccess;
        DarkMarkBox.IsChecked = wizard.DarkMark;
        
        if (wizard.FacultyId.HasValue)
        {
            var faculty = viewModel?.Faculties?.FirstOrDefault(f => f.IdFaculty == wizard.FacultyId.Value);
            if (faculty != null)
            {
                FacultyBox.SelectedItem = faculty;
            }
        }
        
        if (wizard.MentorId.HasValue)
        {
            var availableMentors = viewModel?.Wizards?.Where(w => w.IdWizard != wizard.IdWizard).ToList();
            var mentor = availableMentors?.FirstOrDefault(w => w.IdWizard == wizard.MentorId.Value);
            if (mentor != null)
            {
                MentorBox.SelectedItem = mentor;
            }
        }
        
        if (wizard.User != null)
        {
            var login = App.DbContext.Logins.FirstOrDefault(l => l.UserId == wizard.User.IdUser);
            if (login != null)
            {
                LoginBox.Text = login.Login1 ?? "";
                PasswordBox.Text = login.Password ?? "";
            }
        }
    }

    private void Save_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FnameBox.Text))
        {
            ShowValidationError("Поле 'Имя' не может быть пустым!");
            return;
        }

        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            ShowValidationError("Поле 'Фамилия' не может быть пустым!");
            return;
        }

        if (!int.TryParse(AgeBox.Text, out int age) || age < 0)
        {
            ShowValidationError("Поле 'Возраст' должно содержать корректное числовое значение!");
            return;
        }

        if (string.IsNullOrWhiteSpace(LoginBox.Text))
        {
            ShowValidationError("Поле 'Логин' не может быть пустым!");
            return;
        }

        if (string.IsNullOrWhiteSpace(PasswordBox.Text))
        {
            ShowValidationError("Поле 'Пароль' не может быть пустым!");
            return;
        }

        try
        {
            if (selectedWizard == null)
            {
                var newUser = new User
                {
                    Username = LoginBox.Text,
                    RoleId = 1
                };
                App.DbContext.Users.Add(newUser);
                App.DbContext.SaveChanges();

                var newLogin = new Login
                {
                    Login1 = LoginBox.Text,
                    Password = PasswordBox.Text,
                    UserId = newUser.IdUser
                };
                App.DbContext.Logins.Add(newLogin);

                var newWizard = new Wizard
                {
                    Fname = FnameBox.Text,
                    Name = NameBox.Text,
                    Age = age,
                    FacultyId = (FacultyBox.SelectedItem as Faculty)?.IdFaculty,
                    MentorId = (MentorBox.SelectedItem as Wizard)?.IdWizard,
                    Vlid = 3,
                    NumberGroup = NumberGroupBox.Text,
                    AvatarUrl = AvatarUrlBox.Text,
                    RustyAccess = RustyAccessBox.IsChecked ?? false,
                    DarkMark = DarkMarkBox.IsChecked ?? false,
                    UserId = newUser.IdUser
                };
                
                App.DbContext.Wizards.Add(newWizard);
            }
            else
            {
                var wizardDb = App.DbContext.Wizards.FirstOrDefault(x => x.IdWizard == selectedWizard.IdWizard);
                if (wizardDb != null)
                {
                    wizardDb.Fname = FnameBox.Text;
                    wizardDb.Name = NameBox.Text;
                    wizardDb.Age = age;
                    wizardDb.FacultyId = (FacultyBox.SelectedItem as Faculty)?.IdFaculty;
                    wizardDb.MentorId = (MentorBox.SelectedItem as Wizard)?.IdWizard;
                    wizardDb.NumberGroup = NumberGroupBox.Text;
                    wizardDb.AvatarUrl = AvatarUrlBox.Text;
                    wizardDb.RustyAccess = RustyAccessBox.IsChecked ?? false;
                    wizardDb.DarkMark = DarkMarkBox.IsChecked ?? false;

                    if (wizardDb.User != null)
                    {
                        var login = App.DbContext.Logins.FirstOrDefault(l => l.UserId == wizardDb.User.IdUser);
                        if (login != null)
                        {
                            login.Login1 = LoginBox.Text;
                            login.Password = PasswordBox.Text;
                        }
                    }
                }
            }
            
            App.DbContext.SaveChanges();
            viewModel?.RefreshData();
            
            var mainWindow = Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop ? desktop.MainWindow : null;
            if (mainWindow?.DataContext is MainWindowViewModel mainViewModel)
            {
                mainViewModel.RefreshData();
            }
            
            Close();
        }
        catch (Exception ex)
        {
            ShowValidationError($"Ошибка сохранения: {ex.Message}");
        }
    }

    private void Cancel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }

    private void ShowValidationError(string message)
    {
        var errorWindow = new Window
        {
            Title = "Ошибка валидации",
            Width = 300,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = Avalonia.Media.Brushes.DarkSlateGray,
            Content = new StackPanel
            {
                Children =
                {
                    new TextBlock
                    {
                        Text = message,
                        Margin = new Thickness(20),
                        TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                        Foreground = Avalonia.Media.Brushes.Beige
                    },
                    new Button
                    {
                        Content = "OK",
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                        Margin = new Thickness(10),
                        Background = Avalonia.Media.Brushes.Green,
                        Foreground = Avalonia.Media.Brushes.White
                    }
                }
            }
        };

        var okButton = (Button)((StackPanel)errorWindow.Content).Children[1];
        okButton.Click += (s, e) => errorWindow.Close();

        errorWindow.ShowDialog(this);
    }
}
