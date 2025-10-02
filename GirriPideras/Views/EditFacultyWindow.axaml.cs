using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using GirriPideras.Data;
using GirriPideras.ViewModels;

namespace GirriPideras.Views;

public partial class EditFacultyWindow : Window
{
    private Faculty? _faculty;
    private bool _isEdit;

    public EditFacultyWindow(Faculty? faculty = null)
    {
        InitializeComponent();
        _faculty = faculty;
        _isEdit = faculty != null;
        
        var vm = new MainWindowViewModel();
        vm.RefreshData();
        DataContext = vm;

        if (_isEdit)
        {
            Title = "Редактировать факультет";
            vm.SelectedFaculty = _faculty;
        }
        else
        {
            Title = "Добавить факультет";
            vm.SelectedFaculty = new Faculty();
        }
    }

    private void Cancel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }

    private void Save_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var vm = DataContext as MainWindowViewModel;
        if (vm?.SelectedFaculty == null) return;

        try
        {
            if (_isEdit)
            {
                App.DbContext.Faculties.Update(vm.SelectedFaculty);
            }
            else
            {
                App.DbContext.Faculties.Add(vm.SelectedFaculty);
            }
            
            App.DbContext.SaveChanges();
            vm.RefreshData();
            Close();
        }
        catch (Exception ex)
        {
            vm.SetStatusMessage($"Ошибка сохранения: {ex.Message}");
        }
    }
}
