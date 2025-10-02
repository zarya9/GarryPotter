using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using GirriPideras.Data;
using GirriPideras.ViewModels;
using GirriPideras.Views.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GirriPideras.Views
{
    public partial class SpecializedRatingsControl : UserControl
    {
        private MainWindowViewModel? viewModel;

        public SpecializedRatingsControl()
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
                LoadSpecializedRatings();
            }
        }

        private void LoadSpecializedRatings()
        {
            if (viewModel == null) return;

            LoadVoldemortEnemies();
            LoadRustyAgents();
            LoadFacultyRankings();
            LoadMagicSpecializations();
        }

        private void LoadVoldemortEnemies()
        {
            if (viewModel?.Wizards == null) return;

            var enemies = viewModel.Wizards
                .Where(w => w.Vlid == 3)
                .Select(w => new VoldemortEnemyItem
                {
                    Fname = w.Fname ?? string.Empty,
                    Name = w.Name ?? string.Empty,
                    Faculty = w.Faculty,
                    Rating = viewModel.CalculateWizardRating(w)
                })
                .OrderByDescending(w => w.Rating)
                .Take(10)
                .ToList();

            var enemiesList = this.FindControl<ListBox>("VoldemortEnemiesList");
            if (enemiesList != null)
            {
                enemiesList.ItemsSource = enemies;
            }
        }

        private void LoadRustyAgents()
        {
            if (viewModel?.Wizards == null || viewModel?.RustyMissions == null) return;

            var agents = viewModel.Wizards
                .Where(w => w.RustyAccess == true)
                .Select(w => new RustyAgentItem
                {
                    Fname = w.Fname ?? string.Empty,
                    Name = w.Name ?? string.Empty,
                    Faculty = w.Faculty,
                    MissionsCount = viewModel.RustyMissions
                        .Count(m => m.MissionParticipants?.Any(mp => mp.WizardId == w.IdWizard) == true)
                })
                .OrderByDescending(w => w.MissionsCount)
                .Take(10)
                .ToList();

            var agentsList = this.FindControl<ListBox>("RustyAgentsList");
            if (agentsList != null)
            {
                agentsList.ItemsSource = agents;
            }
        }

        private void LoadFacultyRankings()
        {
            if (viewModel?.Faculties == null) return;

            var facultyRankings = viewModel.Faculties
                .Select(f => new FacultyRankingItem
                {
                    Name = f.Name ?? string.Empty,
                    ColorCode = f.ColorCode ?? string.Empty,
                    EmblemUrl = f.EmblemUrl ?? string.Empty,
                    WizardsCount = f.Wizards?.Count ?? 0
                })
                .OrderByDescending(f => f.WizardsCount)
                .ToList();

            var facultyList = this.FindControl<ListBox>("FacultyRankingsList");
            if (facultyList != null)
            {
                facultyList.ItemsSource = facultyRankings;
            }
        }

        private void LoadMagicSpecializations()
        {
            var specializations = new List<SpecializationItem>
            {
                new SpecializationItem { Name = "Защита от темных искусств", Description = "Борьба с темными силами", PractitionersCount = GetSpecializationCount("Защита") },
                new SpecializationItem { Name = "Зельеварение", Description = "Искусство создания зелий", PractitionersCount = GetSpecializationCount("Зелье") },
                new SpecializationItem { Name = "Трансфигурация", Description = "Превращение предметов", PractitionersCount = GetSpecializationCount("Транс") },
                new SpecializationItem { Name = "Заклинания", Description = "Магические заклинания", PractitionersCount = GetSpecializationCount("Заклинание") },
                new SpecializationItem { Name = "Прорицание", Description = "Предсказание будущего", PractitionersCount = GetSpecializationCount("Прориц") },
                new SpecializationItem { Name = "Уход за магическими существами", Description = "Работа с животными", PractitionersCount = GetSpecializationCount("Существа") },
                new SpecializationItem { Name = "Астрономия", Description = "Изучение звезд", PractitionersCount = GetSpecializationCount("Астро") },
                new SpecializationItem { Name = "История магии", Description = "Изучение прошлого", PractitionersCount = GetSpecializationCount("История") }
            };

            var specializationsList = this.FindControl<ListBox>("SpecializationsList");
            if (specializationsList != null)
            {
                specializationsList.ItemsSource = specializations;
            }
        }

        private int GetSpecializationCount(string specialization)
        {
            if (viewModel?.Wizards == null) return 0;

            return viewModel.Wizards
                .Count(w => w.WizardAchievmentWizards?.Any(wa => 
                    wa.Achievment?.Name?.Contains(specialization) == true) == true);
        }
    }
}
