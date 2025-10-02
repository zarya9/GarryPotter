using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using GirriPideras.Data;
using Microsoft.EntityFrameworkCore;

namespace GirriPideras.Views
{
    public partial class AssignPointsWindow : Window
    {
        private TextBlock? wizardTextBlock;
        private ComboBox? achievementComboBox;
        private ComboBox? missionComboBox;
        private DatePicker? datePicker;
        private TextBlock? approvedByTextBlock;
        private TextBlock? pointsInfo;
        private TextBlock? achievementDescription;

        private Wizard? selectedWizard;

        public AssignPointsWindow(Wizard? wizard = null)
        {
            selectedWizard = wizard;
            InitializeComponent();
            
            wizardTextBlock = this.FindControl<TextBlock>("WizardTextBlock");
            achievementComboBox = this.FindControl<ComboBox>("AchievementComboBox");
            missionComboBox = this.FindControl<ComboBox>("MissionComboBox");
            datePicker = this.FindControl<DatePicker>("DatePicker");
            approvedByTextBlock = this.FindControl<TextBlock>("ApprovedByTextBlock");
            pointsInfo = this.FindControl<TextBlock>("PointsInfo");
            achievementDescription = this.FindControl<TextBlock>("AchievementDescription");
            
            LoadData();
            
            if (achievementComboBox != null)
                achievementComboBox.SelectionChanged += OnAchievementSelectionChanged;
        }

        private void LoadData()
        {
            try
            {
                if (wizardTextBlock != null && selectedWizard != null)
                {
                    wizardTextBlock.Text = $"{selectedWizard.Fname} {selectedWizard.Name}";
                }
                else if (wizardTextBlock != null)
                {
                    wizardTextBlock.Text = "Волшебник не выбран";
                }
                
                if (datePicker != null)
                {
                    datePicker.SelectedDate = DateTimeOffset.Now;
                }

                var achievements = App.DbContext.Achievments
                    .Include(a => a.Category)
                    .ToList();
                
                if (achievementComboBox != null)
                {
                    achievementComboBox.ItemsSource = achievements;
                    achievementComboBox.DisplayMemberBinding = new Avalonia.Data.Binding("Name");
                }

                var missions = App.DbContext.RustyMissions.ToList();
                
                if (missionComboBox != null)
                {
                    missionComboBox.ItemsSource = missions;
                    missionComboBox.DisplayMemberBinding = new Avalonia.Data.Binding("Title");
                }

                if (approvedByTextBlock != null)
                {
                    var currentWizard = App.DbContext.Wizards
                        .Include(w => w.User)
                        .FirstOrDefault(w => w.User != null && w.User.IdUser == App.CurrentUser.IdUser);
                    
                    if (currentWizard != null)
                    {
                        approvedByTextBlock.Text = $"{currentWizard.Fname} {currentWizard.Name}";
                    }
                    else
                    {
                        approvedByTextBlock.Text = "Неизвестный пользователь";
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void OnAchievementSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (achievementComboBox?.SelectedItem is Achievment achievement)
            {
                if (pointsInfo != null)
                {
                    var pointsText = achievement.Points >= 0 ? $"+{achievement.Points}" : achievement.Points.ToString();
                    pointsInfo.Text = $"Очки: {pointsText} ⭐";
                }
                
                if (achievementDescription != null)
                {
                    achievementDescription.Text = $"Категория: {achievement.Category?.Name ?? "Не указана"}";
                }
            }
        }

        private void OnAssignClick(object? sender, RoutedEventArgs e)
        {
            try
            {
                var selectedAchievement = achievementComboBox?.SelectedItem as Achievment;
                var selectedMission = missionComboBox?.SelectedItem as RustyMission;
                var selectedDate = datePicker?.SelectedDate;
                
                var currentWizard = App.DbContext.Wizards
                    .FirstOrDefault(w => w.User != null && w.User.IdUser == App.CurrentUser.IdUser);

                if (selectedWizard == null)
                {
                    ShowError("Волшебник не выбран!");
                    return;
                }
                
                if (selectedAchievement == null)
                {
                    ShowError("Выберите достижение!");
                    return;
                }

                var existingAssignment = App.DbContext.WizardAchievments
                    .FirstOrDefault(wa => wa.WizardId == selectedWizard.IdWizard && 
                                         wa.AchievmentId == selectedAchievement.IdAchievment);

                if (existingAssignment != null)
                {
                    ShowError("Это достижение уже назначено данному волшебнику!");
                    return;
                }

                var wizardAchievement = new WizardAchievment
                {
                    WizardId = selectedWizard.IdWizard,
                    AchievmentId = selectedAchievement.IdAchievment,
                    RustyMissionId = selectedMission?.IdMission,
                    ApprovedId = currentWizard?.IdWizard
                };

                App.DbContext.WizardAchievments.Add(wizardAchievement);
                App.DbContext.SaveChanges();

                ShowSuccess($"Очки успешно назначены! Волшебник {selectedWizard.Fname} получил {selectedAchievement.Points} очков за достижение '{selectedAchievement.Name}'");
                
                Close();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка назначения очков: {ex.Message}");
            }
        }

        private void OnCancelClick(object? sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ShowError(string message)
        {
            Title = $"Ошибка: {message}";
        }

        private void ShowSuccess(string message)
        {
            Title = $"Успех: {message}";
        }
    }
}
