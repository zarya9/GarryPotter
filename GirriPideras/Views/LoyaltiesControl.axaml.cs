using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using System;
using System.Linq;

namespace GirriPideras.Views
{
    public partial class LoyaltiesControl : UserControl
    {
        private MainWindowViewModel? viewModel;

        public LoyaltiesControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
        }

        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);
            viewModel = DataContext as MainWindowViewModel;
            
            if (viewModel != null)
            {
                LoadLoyaltiesData();
            }
        }

        private void LoadLoyaltiesData()
        {
            LoadVoldemortAllies();
            LoadVoldemortEnemies();
        }

        private void LoadVoldemortAllies()
        {
            if (viewModel?.Wizards == null) return;

            var allies = viewModel.Wizards
                .Where(w => w.Vlid == 1)
                .OrderBy(w => w.Fname)
                .ToList();

            var alliesList = this.FindControl<ListBox>("VoldemortAlliesList");
            if (alliesList != null)
            {
                alliesList.ItemsSource = allies;
            }
        }

        private void LoadVoldemortEnemies()
        {
            if (viewModel?.Wizards == null) return;

            var enemies = viewModel.Wizards
                .Where(w => w.Vlid == 3)
                .OrderBy(w => w.Fname)
                .ToList();

            var enemiesList = this.FindControl<ListBox>("VoldemortEnemiesList");
            if (enemiesList != null)
            {
                enemiesList.ItemsSource = enemies;
            }
        }

        private void OnAddLoyaltyClick(object? sender, RoutedEventArgs e)
        {
            var addLoyaltyWindow = new EditLoyaltyWindow();
            var parentWindow = this.FindAncestorOfType<Window>();
            
            if (parentWindow != null)
            {
                addLoyaltyWindow.ShowDialog(parentWindow);
            }
            else if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && desktop.MainWindow != null)
            {
                addLoyaltyWindow.ShowDialog(desktop.MainWindow);
            }
            else
            {
                addLoyaltyWindow.Show();
            }

            viewModel?.RefreshData();
            LoadLoyaltiesData();
        }

        private void OnEditLoyaltyClick(object? sender, RoutedEventArgs e)
        {
            viewModel?.SetStatusMessage("Функция редактирования лояльности будет реализована");
        }

        private void OnDeleteLoyaltyClick(object? sender, RoutedEventArgs e)
        {
            viewModel?.SetStatusMessage("Функция удаления лояльности будет реализована");
        }
    }
}