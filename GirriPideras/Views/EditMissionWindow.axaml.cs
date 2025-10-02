using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using GirriPideras.Data;
using GirriPideras.ViewModels;

namespace GirriPideras.Views;

public partial class EditMissionWindow : Window
{
    private RustyMission? _mission;
    private bool _isEdit;

    public EditMissionWindow(RustyMission? mission = null)
    {
        InitializeComponent();
        _mission = mission;
        _isEdit = mission != null;
        
        var vm = new MainWindowViewModel();
        vm.RefreshData();
        DataContext = vm;

        if (_isEdit)
        {
            Title = "Редактировать миссию";
            vm.SelectedMission = _mission;
        }
        else
        {
            Title = "Добавить миссию";
            vm.SelectedMission = new RustyMission();
        }
    }

    private void Cancel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }

    private void Save_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var vm = DataContext as MainWindowViewModel;
        if (vm?.SelectedMission == null) return;

        try
        {
            if (_isEdit)
            {
                App.DbContext.RustyMissions.Update(vm.SelectedMission);
            }
            else
            {
                App.DbContext.RustyMissions.Add(vm.SelectedMission);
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
