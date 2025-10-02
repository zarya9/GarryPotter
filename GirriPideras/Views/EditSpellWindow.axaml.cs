using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Controls.ApplicationLifetimes;
using GirriPideras.Data;
using GirriPideras.ViewModels;

namespace GirriPideras.Views;

public partial class EditSpellWindow : Window
{
    private Spell? selectedSpell;
    private MainWindowViewModel? viewModel;

    public EditSpellWindow(Spell? spell = null)
    {
        InitializeComponent();
        selectedSpell = spell;
        
        viewModel = new MainWindowViewModel();
        viewModel.RefreshData();
        DataContext = viewModel;
        
        if (spell != null)
        {
            Title = "Редактировать заклинание";
            LoadSpellData(spell);
        }
        else
        {
            Title = "Добавить заклинание";
        }
    }

    private void LoadSpellData(Spell spell)
    {
        NameBox.Text = spell.Name ?? "";
        DifficultBox.Text = spell.Difficult?.ToString() ?? "";
    }

    private void Save_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            ShowValidationError("Поле 'Название заклинания' не может быть пустым!");
            return;
        }

        if (!int.TryParse(DifficultBox.Text, out int difficult) || difficult < 1 || difficult > 10)
        {
            ShowValidationError("Поле 'Сложность' должно содержать число от 1 до 10!");
            return;
        }

        try
        {
            if (selectedSpell == null)
            {
                var newSpell = new Spell
                {
                    Name = NameBox.Text,
                    Difficult = difficult
                };
                
                App.DbContext.Spells.Add(newSpell);
            }
            else
            {
                var spellDb = App.DbContext.Spells.FirstOrDefault(x => x.IdSpell == selectedSpell.IdSpell);
                if (spellDb != null)
                {
                    spellDb.Name = NameBox.Text;
                    spellDb.Difficult = difficult;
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
