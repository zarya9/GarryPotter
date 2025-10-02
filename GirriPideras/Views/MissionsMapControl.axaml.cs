using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.VisualTree;
using Avalonia.Controls.ApplicationLifetimes;
using GirriPideras.Data;
using GirriPideras.ViewModels;

namespace GirriPideras.Views
{
    public partial class MissionsMapControl : UserControl
    {
        private MainWindowViewModel? viewModel;
        private RustyMission? selectedMission;
        private Dictionary<RustyMission, Button> missionMarkers = new();
        
        private Canvas? mapCanvas;
        private TextBlock? selectedMissionTitle;
        private TextBlock? selectedMissionDetails;
        private Button? viewDetailsButton;
        private Button? editMissionButton;
        private Button? deleteMissionButton;
        private ComboBox? statusFilter;
        private Border? applyPanel;
        private ComboBox? roleCombo;
        private Button? applyButton;
        
        private Button? temporaryMarker;

        public MissionsMapControl()
        {
            InitializeComponent();
            
            mapCanvas = this.FindControl<Canvas>("MapCanvas");
            selectedMissionTitle = this.FindControl<TextBlock>("SelectedMissionTitle");
            selectedMissionDetails = this.FindControl<TextBlock>("SelectedMissionDetails");
            viewDetailsButton = this.FindControl<Button>("ViewDetailsButton");
            editMissionButton = this.FindControl<Button>("EditMissionButton");
            deleteMissionButton = this.FindControl<Button>("DeleteMissionButton");
            statusFilter = this.FindControl<ComboBox>("StatusFilter");
            applyPanel = this.FindControl<Border>("ApplyPanel");
            roleCombo = this.FindControl<ComboBox>("ApplyRoleCombo");
            applyButton = this.FindControl<Button>("ApplyButton");
            
            if (mapCanvas != null)
                mapCanvas.PointerPressed += OnMapCanvasPointerPressed;
                
            if (statusFilter != null)
                statusFilter.SelectionChanged += OnStatusFilterChanged;
            if (applyButton != null)
                applyButton.Click += OnApplyToMission;

            PopulateRoles();
        }


        protected override void OnDataContextChanged(EventArgs e)
        {
            base.OnDataContextChanged(e);
            viewModel = DataContext as MainWindowViewModel;
            PopulateRoles();
            LoadMissionMarkers();
        }

        private void PopulateRoles()
        {
            try
            {
                if (roleCombo == null) return;
                var roles = viewModel?.MissionRoles;
                var hasRoles = roles != null && roles.Count > 0;

                roleCombo.IsEnabled = hasRoles;
                roleCombo.SelectedIndex = hasRoles ? 0 : -1;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки ролей: {ex.Message}");
            }
        }

        private void LoadMissionMarkers()
        {
            try
            {
                var allMissions = App.DbContext.RustyMissions.ToList();
                
                System.Diagnostics.Debug.WriteLine($"Загружено миссий из БД: {allMissions.Count}");
                
                if (allMissions == null || !allMissions.Any()) 
                {
                    System.Diagnostics.Debug.WriteLine("Нет миссий в базе данных");
                    return;
                }

                foreach (var marker in missionMarkers.Values)
                {
                    mapCanvas?.Children.Remove(marker);
                }
                missionMarkers.Clear();

                var filteredMissions = ApplyStatusFilter(allMissions);
                System.Diagnostics.Debug.WriteLine($"После фильтрации миссий: {filteredMissions.Count}");

                foreach (var mission in filteredMissions)
                {
                    CreateMissionMarker(mission);
                }
                
                System.Diagnostics.Debug.WriteLine($"Создано маркеров на карте: {missionMarkers.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки миссий: {ex.Message}");
            }
        }

        private void CreateMissionMarker(RustyMission mission)
        {
            try
            {
                var marker = new Button
                {
                    Content = GetMissionIcon(mission),
                    Width = 30,
                    Height = 30,
                    FontSize = 16,
                    Background = GetMissionColor(mission),
                    Foreground = Brushes.White,
                    BorderThickness = new Thickness(2),
                    BorderBrush = Brushes.Black,
                    CornerRadius = new CornerRadius(15),
                    Cursor = new Cursor(StandardCursorType.Hand)
                };

                var position = GetMissionPosition(mission);
                Canvas.SetLeft(marker, position.X);
                Canvas.SetTop(marker, position.Y);

                ToolTip.SetTip(marker, $"{mission.Title}\n{mission.StartLoc} → {mission.EndLoc}\n{mission.Date:dd.MM.yyyy}");

                marker.Click += (s, e) => OnMissionMarkerClick(mission);

                mapCanvas?.Children.Add(marker);
                missionMarkers[mission] = marker;
                
                System.Diagnostics.Debug.WriteLine($"Создан маркер для миссии {mission.IdMission}: {mission.Title} в позиции ({position.X}, {position.Y})");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка создания маркера для миссии {mission.IdMission}: {ex.Message}");
            }
        }

        private string GetMissionIcon(RustyMission mission)
        {
            return mission.Success == true ? "✅" : "❌";
        }

        private IBrush GetMissionColor(RustyMission mission)
        {
            return mission.Success == true ? Brushes.Green : Brushes.Red;
        }

        private Avalonia.Point GetMissionPosition(RustyMission mission)
        {
            if (!string.IsNullOrEmpty(mission.StartLoc))
            {
                try
                {
                    string coordsString = mission.StartLoc;
                    if (coordsString.Contains("Позиция"))
                    {
                        coordsString = coordsString.Replace("Позиция ", "");
                    }

                    var coords = coordsString.Split(',');
                    if (coords.Length == 2 && 
                        double.TryParse(coords[0].Trim(), out double coordX) && 
                        double.TryParse(coords[1].Trim(), out double coordY))
                    {
                        coordX = Math.Max(50, Math.Min(coordX, 1150));
                        coordY = Math.Max(50, Math.Min(coordY, 750));
                        return new Avalonia.Point(coordX, coordY);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка парсинга координат для миссии {mission.IdMission}: {ex.Message}");
                }
            }
            var baseX = 100;
            var baseY = 100;
            var spacing = 150;
            var id = mission.IdMission;
            var x = baseX + (id % 6) * spacing;
            var y = baseY + (id / 6) * spacing;

            return new Avalonia.Point(x, y);
        }

        private List<RustyMission> ApplyStatusFilter(List<RustyMission> missions)
        {
            if (statusFilter?.SelectedIndex == null) return missions;

            return statusFilter.SelectedIndex switch
            {
                0 => missions.Where(m => m.Success == false).ToList(),
                1 => missions.Where(m => m.Success == true).ToList(),
                _ => missions
            };
        }

        private void OnStatusFilterChanged(object? sender, SelectionChangedEventArgs e)
        {
            LoadMissionMarkers();
        }

        private void OnMissionMarkerClick(RustyMission mission)
        {
            selectedMission = mission;
            UpdateMissionDetails();
            ShowEditDeleteButtons();

            if (applyPanel != null)
            {
                applyPanel.IsVisible = mission.Success == false;
            }

            PopulateRoles();
        }

        private async void OnApplyToMission(object? sender, RoutedEventArgs e)
        {
            if (selectedMission == null || roleCombo == null || viewModel?.CurrentWizard == null) return;

            var selectedRole = roleCombo.SelectedItem as MissionRole;
            if (selectedRole == null) return;
            if (selectedRole.Name?.Contains("рулем", StringComparison.OrdinalIgnoreCase) == true ||
                selectedRole.Name?.Contains("вод", StringComparison.OrdinalIgnoreCase) == true)
            {
                if (viewModel.CurrentWizard.RustyAccess != true)
                {
                    viewModel.SetStatusMessage("Для роли водителя требуется доступ к Ржавью");
                    return;
                }
            }

            var already = App.DbContext.MissionParticipants.Any(mp => mp.MissionId == selectedMission.IdMission && mp.WizardId == viewModel.CurrentWizard.IdWizard);
            if (already)
            {
                viewModel.SetStatusMessage("Вы уже участвуете в этой миссии");
                return;
            }

            var mpNew = new MissionParticipant
            {
                MissionId = selectedMission.IdMission,
                WizardId = viewModel.CurrentWizard.IdWizard,
                MissionRoleId = selectedRole.IdMissionRole
            };

            App.DbContext.MissionParticipants.Add(mpNew);
            await App.DbContext.SaveChangesAsync();

            viewModel.RefreshData();
            viewModel.SetStatusMessage("Заявка отправлена");
        }

        private void UpdateMissionDetails()
        {
            if (selectedMission == null) return;

            selectedMissionTitle!.Text = selectedMission.Title ?? "Без названия";
            selectedMissionDetails!.Text = $"📍 Начало: {selectedMission.StartLoc} | " +
                                       $"🎯 Конец: {selectedMission.EndLoc} | " +
                                       $"📅 Дата: {selectedMission.Date:dd.MM.yyyy} | " +
                                       $"{(selectedMission.Success == true ? "✅ Успешная" : selectedMission.Success == false ? "❌ Неудачная" : "⏳ В процессе")}";

            viewDetailsButton!.IsEnabled = true;
            editMissionButton!.IsEnabled = true;
            
            if (deleteMissionButton != null)
            {
                deleteMissionButton.IsEnabled = viewModel?.IsAdmin == true;
            }
        }

        private void ShowEditDeleteButtons()
        {
            if (viewModel?.IsAdmin == true)
            {
                editMissionButton!.IsVisible = true;
                deleteMissionButton!.IsVisible = true;
            }
        }

        private void HideEditDeleteButtons()
        {
            editMissionButton!.IsVisible = false;
            deleteMissionButton!.IsVisible = false;
        }

        private void OnAddClick(object? sender, RoutedEventArgs e)
        {
            var centerX = mapCanvas?.Width / 2 ?? 400;
            var centerY = mapCanvas?.Height / 2 ?? 300;
            
            var addMissionWindow = new AddMissionWindow(centerX, centerY);
            var parentWindow = this.FindAncestorOfType<Window>();
            
            if (parentWindow != null)
            {
                addMissionWindow.ShowDialog(parentWindow);
            }
            else if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && desktop.MainWindow != null)
            {
                addMissionWindow.ShowDialog(desktop.MainWindow);
            }
            else
            {
                addMissionWindow.Show();
            }

            viewModel?.RefreshData();
            LoadMissionMarkers();
        }

        private void OnEditClick(object? sender, RoutedEventArgs e)
        {
            if (selectedMission != null)
            {
                var editWindow = new EditMissionWindow(selectedMission);
                var parentWindow = this.FindAncestorOfType<Window>();
            if (parentWindow != null)
            {
                editWindow.ShowDialog(parentWindow);
            }
            else if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && desktop.MainWindow != null)
            {
                editWindow.ShowDialog(desktop.MainWindow);
            }
            else
            {
                editWindow.Show();
            }
                LoadMissionMarkers();
            }
        }

        private void OnDeleteClick(object? sender, RoutedEventArgs e)
        {
            if (selectedMission != null)
            {
                try
                {
                    App.DbContext.RustyMissions.Remove(selectedMission);
                    App.DbContext.SaveChanges();
                    viewModel?.RefreshData();
                    LoadMissionMarkers();
                    ClearSelection();
                    viewModel?.SetStatusMessage($"Миссия {selectedMission.Title} удалена");
                }
                catch (Exception ex)
                {
                    viewModel?.SetStatusMessage($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void OnRefreshClick(object? sender, RoutedEventArgs e)
        {
            viewModel?.RefreshData();
            LoadMissionMarkers();
            ClearSelection();
        }

        private void OnViewDetailsClick(object? sender, RoutedEventArgs e)
        {
            if (selectedMission != null)
            {
            }
        }

        private void OnMapCanvasPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (viewModel == null) return;

            var position = e.GetPosition(mapCanvas);
            
            ShowTemporaryMarker(position);
            
            var addMissionWindow = new AddMissionWindow(position.X, position.Y);
            var parentWindow = this.FindAncestorOfType<Window>();
            
            if (parentWindow != null)
            {
                addMissionWindow.ShowDialog(parentWindow);
            }
            else if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && desktop.MainWindow != null)
            {
                addMissionWindow.ShowDialog(desktop.MainWindow);
            }
            else
            {
                addMissionWindow.Show();
            }

            HideTemporaryMarker();
            
            viewModel.RefreshData();
            LoadMissionMarkers();
        }

        private void OnEditMissionClick(object? sender, RoutedEventArgs e)
        {
            if (selectedMission != null)
            {
                var editWindow = new EditMissionWindow(selectedMission);
                var parentWindow = this.FindAncestorOfType<Window>();
            if (parentWindow != null)
            {
                editWindow.ShowDialog(parentWindow);
            }
            else if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop && desktop.MainWindow != null)
            {
                editWindow.ShowDialog(desktop.MainWindow);
            }
            else
            {
                editWindow.Show();
            }
                LoadMissionMarkers();
            }
        }

        private void ClearSelection()
        {
            selectedMission = null;
            selectedMissionTitle!.Text = "Выберите миссию на карте";
            selectedMissionDetails!.Text = "";
            viewDetailsButton!.IsEnabled = false;
            editMissionButton!.IsEnabled = false;
            
            if (deleteMissionButton != null)
            {
                deleteMissionButton.IsEnabled = false;
            }
            
            HideEditDeleteButtons();
        }

        private void OnDeleteMissionClick(object? sender, RoutedEventArgs e)
        {
            if (selectedMission != null)
            {
                try
                {
                    var missionTitle = selectedMission.Title;
                    App.DbContext.RustyMissions.Remove(selectedMission);
                    App.DbContext.SaveChanges();
                    viewModel?.RefreshData();
                    LoadMissionMarkers();
                    ClearSelection();
                    viewModel?.SetStatusMessage($"Миссия {missionTitle} удалена");
                }
                catch (Exception ex)
                {
                    viewModel?.SetStatusMessage($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void ShowTemporaryMarker(Avalonia.Point position)
        {
            if (mapCanvas == null) return;

            temporaryMarker = new Button
            {
                Content = "📍",
                Width = 30,
                Height = 30,
                Background = Brushes.Yellow,
                Foreground = Brushes.Red,
                FontSize = 16,
                CornerRadius = new CornerRadius(15),
                BorderThickness = new Thickness(2),
                BorderBrush = Brushes.Red
            };

            Canvas.SetLeft(temporaryMarker, position.X - 15);
            Canvas.SetTop(temporaryMarker, position.Y - 15);

            mapCanvas.Children.Add(temporaryMarker);
        }

        private void HideTemporaryMarker()
        {
            if (temporaryMarker != null && mapCanvas != null)
            {
                mapCanvas.Children.Remove(temporaryMarker);
                temporaryMarker = null;
            }
        }
    }
}
