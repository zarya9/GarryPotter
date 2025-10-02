using GirriPideras.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using GirriPideras.Views;

namespace GirriPideras.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public List<User> Users { get; set; } = new();
        public List<Login> Logins { get; set; } = new();
        public List<Wizard> Wizards { get; set; } = new();
        public List<Achievment> Achievments { get; set; } = new();
        public List<AchievCat> AchievCats { get; set; } = new();
        public List<Rating> Ratings { get; set; } = new();
        public List<WizardAchievment> WizardAchievments { get; set; } = new();
        public List<WizardRatingItem> WizardRatings { get; set; } = new();
        public Wizard? TopWizard { get; set; }
        public WizardRatingItem? TopWizardItem { get; set; }
        public List<VolandemortLoyality> VolandemortLoyalities { get; set; } = new();
        public List<RustyMission> RustyMissions { get; set; } = new();
        public List<MissionParticipant> MissionParticipants { get; set; } = new();
        public List<MissionRole> MissionRoles { get; set; } = new();
        public List<Spell> Spells { get; set; } = new();
        public List<WizardSpell> WizardSpells { get; set; } = new();
        public List<Faculty> Faculties { get; set; } = new();
        public List<UserRole> UserRoles { get; set; } = new();

        public bool IsAdmin => App.CurrentUser?.RoleId == 2;

        private string statusMessage = "Готов к работе";
        public string StatusMessage 
        { 
            get => statusMessage; 
            set => SetProperty(ref statusMessage, value); 
        }

        // Selected items for editing
        public Wizard? SelectedWizard { get; set; }
        public Spell? SelectedSpell { get; set; }
        public Achievment? SelectedAchievement { get; set; }
        public Faculty? SelectedFaculty { get; set; }
        public RustyMission? SelectedMission { get; set; }
        public Rating? SelectedRating { get; set; }

        // Current user info
        public User? CurrentUser => App.CurrentUser;
        private Wizard? _currentWizard;
        public Wizard? CurrentWizard 
        { 
            get => _currentWizard; 
            set 
            { 
                _currentWizard = value; 
                OnPropertyChanged(); 
            } 
        }

        // Statistics for dashboard
        public int TotalWizards => Wizards?.Count ?? 0;
        public int TotalUsers => Users?.Count ?? 0;
        public int TotalFaculties => Faculties?.Count ?? 0;
        public int TotalSpells => Spells?.Count ?? 0;
        public int TotalAchievements => Achievments?.Count ?? 0;
        public int TotalMissions => RustyMissions?.Count ?? 0;
        public int DarkMarkWizards => Wizards?.Count(w => w.DarkMark == true) ?? 0;
        public int RustyAccessWizards => Wizards?.Count(w => w.RustyAccess == true) ?? 0;
        public int VoldemortAllies => Wizards?.Count(w => w.Vlid == 1) ?? 0;
        public int VoldemortEnemies => Wizards?.Count(w => w.Vlid == 2) ?? 0;
        public int SuccessfulMissions => RustyMissions?.Count(m => m.Success == true) ?? 0;

        // Faculty statistics
        public int GryffindorCount => Wizards?.Count(w => w.Faculty?.Name == "Гриффиндор") ?? 0;
        public int SlytherinCount => Wizards?.Count(w => w.Faculty?.Name == "Слизерин") ?? 0;
        public int RavenclawCount => Wizards?.Count(w => w.Faculty?.Name == "Когтевран") ?? 0;
        public int HufflepuffCount => Wizards?.Count(w => w.Faculty?.Name == "Пуффендуй") ?? 0;

        // Топ-10 волшебников с порядковыми номерами
        public List<TopWizardItem> TopWizardsWithNumbers
        {
            get
            {
                var topWizards = GetTopWizards(10);
                var result = new List<TopWizardItem>();
                
                for (int i = 0; i < topWizards.Count; i++)
                {
                    result.Add(new TopWizardItem
                    {
                        Number = i + 1,
                        Wizard = topWizards[i],
                        Fname = topWizards[i].Fname ?? string.Empty,
                        Name = topWizards[i].Name ?? string.Empty,
                        Faculty = topWizards[i].Faculty,
                        Ratings = topWizards[i].Ratings
                    });
                }
                
                return result;
            }
        }

        public void SetStatusMessage(string message)
        {
            StatusMessage = message;
        }

        public MainWindowViewModel()
        {
            RefreshData();
        }

        // Rating calculation methods
        public int CalculateWizardRating(Wizard wizard)
        {
            if (wizard.Ratings == null || !wizard.Ratings.Any())
                return 0;

            return wizard.Ratings.Sum(r => r.Rating1 ?? 0);
        }

        public List<Wizard> GetTopWizards(int count = 10)
        {
            if (Wizards == null) return new List<Wizard>();
            
            return Wizards
                .OrderByDescending(w => CalculateWizardRating(w))
                .Take(count)
                .ToList();
        }

        public List<Wizard> GetWizardsByFaculty(int facultyId)
        {
            if (Wizards == null) return new List<Wizard>();
            return Wizards.Where(w => w.FacultyId == facultyId).ToList();
        }

        public List<Wizard> GetDarkMarkWizards()
        {
            if (Wizards == null) return new List<Wizard>();
            return Wizards.Where(w => w.DarkMark == true).ToList();
        }

        public List<Wizard> GetRustyAccessWizards()
        {
            if (Wizards == null) return new List<Wizard>();
            return Wizards.Where(w => w.RustyAccess == true).ToList();
        }

        public List<Wizard> GetVoldemortAllies()
        {
            if (Wizards == null) return new List<Wizard>();
            return Wizards.Where(w => w.Vlid == 1).ToList();
        }

        public List<Wizard> GetVoldemortEnemies()
        {
            if (Wizards == null) return new List<Wizard>();
            return Wizards.Where(w => w.Vlid == 2).ToList();
        }

        // Свойства для отображения в LoyaltiesControl
        public List<Wizard> VoldemortAlliesWizards => GetVoldemortAllies();
        public List<Wizard> VoldemortEnemiesWizards => GetVoldemortEnemies();

        // Доступные наставники (исключая текущего волшебника при редактировании)
        public List<Wizard> AvailableMentors => Wizards?.ToList() ?? new List<Wizard>();

        // Свойства для диаграмм
        public List<ISeries> FacultySeries { get; set; } = new();
        public List<ISeries> RatingSeries { get; set; } = new();
        public List<ISeries> MissionSeries { get; set; } = new();
        public List<Axis> RatingXAxes { get; set; } = new();
        public List<Axis> RatingYAxes { get; set; } = new();
        public List<Axis> MissionXAxes { get; set; } = new();
        public List<Axis> MissionYAxes { get; set; } = new();
        
        // Personal profile chart properties
        public List<ISeries> PersonalRatingSeries { get; set; } = new();
        public List<Axis> PersonalRatingXAxes { get; set; } = new();
        public List<Axis> PersonalRatingYAxes { get; set; } = new();

        public void RefreshData()
        {
            Users = App.DbContext.Users
                .Include(u => u.Role)
                .Include(u => u.Wizards)
                .ToList();
            OnPropertyChanged(nameof(Users));

            Logins = App.DbContext.Logins
                .Include(l => l.User)
                .ToList();
            OnPropertyChanged(nameof(Logins));

            Wizards = App.DbContext.Wizards
                .Include(w => w.User)
                .Include(w => w.Faculty)
                .Include(w => w.Vl)
                .Include(w => w.Mentor)
                .Include(w => w.MissionParticipants).ThenInclude(mp => mp.Mission)
                .Include(w => w.MissionParticipants).ThenInclude(mp => mp.MissionRole)
                .Include(w => w.WizardAchievmentWizards).ThenInclude(wa => wa.Achievment)
                .Include(w => w.WizardAchievmentApprovedNavigations).ThenInclude(wa => wa.Achievment)
                .Include(w => w.WizardSpells)
                .Include(w => w.Ratings)
                .ToList();
            OnPropertyChanged(nameof(Wizards));

            Achievments = App.DbContext.Achievments
                .Include(a => a.Category)
                .Include(a => a.WizardAchievments)
                .ToList();
            OnPropertyChanged(nameof(Achievments));

            AchievCats = App.DbContext.AchievCats
                .Include(c => c.Achievments)
                .ToList();
            OnPropertyChanged(nameof(AchievCats));

            Ratings = App.DbContext.Ratings
                .Include(r => r.Wizard)
                .ToList();
            OnPropertyChanged(nameof(Ratings));

            WizardAchievments = App.DbContext.WizardAchievments
                .Include(wa => wa.Wizard)
                .Include(wa => wa.Achievment)
                .ToList();
            OnPropertyChanged(nameof(WizardAchievments));

            VolandemortLoyalities = App.DbContext.VolandemortLoyalities
                .Include(v => v.Wizards)
                .ToList();
            OnPropertyChanged(nameof(VolandemortLoyalities));

            RustyMissions = App.DbContext.RustyMissions
                .Include(m => m.MissionParticipants)
                .ToList();
            OnPropertyChanged(nameof(RustyMissions));

            MissionParticipants = App.DbContext.MissionParticipants
                .Include(mp => mp.Mission)
                .Include(mp => mp.MissionRole)
                .Include(mp => mp.Wizard)
                .ToList();
            OnPropertyChanged(nameof(MissionParticipants));

            MissionRoles = App.DbContext.MissionRoles
                .Include(mr => mr.MissionParticipants)
                .ToList();
            OnPropertyChanged(nameof(MissionRoles));

            Spells = App.DbContext.Spells
                .ToList();
            OnPropertyChanged(nameof(Spells));

            WizardSpells = App.DbContext.WizardSpells
                .Include(ws => ws.Wizard)
                .ToList();
            OnPropertyChanged(nameof(WizardSpells));

            Faculties = App.DbContext.Faculties
                .Include(f => f.Wizards)
                .ToList();
            OnPropertyChanged(nameof(Faculties));

            UserRoles = App.DbContext.UserRoles
                .Include(ur => ur.Users)
                .ToList();
            OnPropertyChanged(nameof(UserRoles));

            // Notify property changes for statistics
            OnPropertyChanged(nameof(TotalWizards));
            OnPropertyChanged(nameof(TotalUsers));
            OnPropertyChanged(nameof(TotalFaculties));
            OnPropertyChanged(nameof(TotalSpells));
            OnPropertyChanged(nameof(TotalAchievements));
            OnPropertyChanged(nameof(TotalMissions));
            OnPropertyChanged(nameof(DarkMarkWizards));
            OnPropertyChanged(nameof(GryffindorCount));
            OnPropertyChanged(nameof(SlytherinCount));
            OnPropertyChanged(nameof(RavenclawCount));
            OnPropertyChanged(nameof(HufflepuffCount));
            OnPropertyChanged(nameof(RustyAccessWizards));
            OnPropertyChanged(nameof(VoldemortAllies));
            OnPropertyChanged(nameof(VoldemortEnemies));
            OnPropertyChanged(nameof(VoldemortAlliesWizards));
            OnPropertyChanged(nameof(VoldemortEnemiesWizards));

            // Рассчитываем рейтинг волшебников
            CalculateWizardRatings();

            StatusMessage = $"Данные загружены: {TotalWizards} волшебников, {TotalUsers} пользователей, {TotalFaculties} факультетов";
        }

        private void CalculateWizardRatings()
        {
            // Рассчитываем общее количество очков для каждого волшебника
            var wizardPoints = Wizards.Select(w => new
            {
                Wizard = w,
                TotalPoints = w.WizardAchievmentWizards?.Sum(wa => wa.Achievment?.Points ?? 0) ?? 0
            })
            .OrderByDescending(wp => wp.TotalPoints)
            .ToList();

            // Создаем список рейтинга
            WizardRatings = wizardPoints.Select((wp, index) => new WizardRatingItem
            {
                Position = index + 1,
                Wizard = wp.Wizard,
                Faculty = wp.Wizard.Faculty ?? new Faculty { Name = "Не указан", ColorCode = "#808080", EmblemUrl = "/Assets/avalonia-logo.ico" },
                TotalPoints = wp.TotalPoints
            }).ToList();

            // Устанавливаем топ-1 волшебника
            TopWizard = wizardPoints.FirstOrDefault()?.Wizard;
            TopWizardItem = WizardRatings.FirstOrDefault();

            OnPropertyChanged(nameof(WizardRatings));
            OnPropertyChanged(nameof(TopWizard));
            OnPropertyChanged(nameof(TopWizardItem));
        }
    }

    // Класс для отображения топ-волшебников с порядковыми номерами
    public class TopWizardItem
    {
        public int Number { get; set; }
        public Wizard Wizard { get; set; } = null!;
        public string Fname { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public Faculty? Faculty { get; set; }
        public ICollection<Rating>? Ratings { get; set; }
    }
}
