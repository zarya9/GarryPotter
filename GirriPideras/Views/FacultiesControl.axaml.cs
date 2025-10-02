using Avalonia.Controls;
using Avalonia.Interactivity;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using System;

namespace GirriPideras.Views
{
    public partial class FacultiesControl : UserControl
    {
        private MainWindowViewModel? viewModel;

        public FacultiesControl()
        {
            InitializeComponent();
        }

        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);
            viewModel = DataContext as MainWindowViewModel;
        }

        private void OnAddClick(object? sender, RoutedEventArgs e)
        {
            if (viewModel != null)
            {
                viewModel.SetStatusMessage("Добавление факультета (в разработке)");
            }
        }

        private void OnDeleteClick(object? sender, RoutedEventArgs e)
        {
            if (viewModel != null && FacultiesGrid.SelectedItem is Faculty selectedFaculty)
            {
                viewModel.SetStatusMessage($"Удаление факультета {selectedFaculty.Name} (в разработке)");
            }
            else
            {
                viewModel?.SetStatusMessage("Выберите факультет для удаления");
            }
        }

        private void OnEditClick(object? sender, RoutedEventArgs e)
        {
            if (FacultiesGrid.SelectedItem is Faculty selectedFaculty)
            {
                viewModel?.SetStatusMessage($"Редактирование факультета {selectedFaculty.Name} (в разработке)");
            }
            else
            {
                viewModel?.SetStatusMessage("Выберите факультет для редактирования");
            }
        }

        private void OnFacultySelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (FacultiesGrid.SelectedItem is Faculty selectedFaculty)
            {
                viewModel?.SetStatusMessage($"Выбран: {selectedFaculty.Name}");
            }
        }
    }
}

