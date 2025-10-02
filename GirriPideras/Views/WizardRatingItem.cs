using GirriPideras.Data;

namespace GirriPideras.Views
{
    public class WizardRatingItem
    {
        public int Position { get; set; }
        public Wizard Wizard { get; set; } = null!;
        public Faculty Faculty { get; set; } = null!;
        public string FullName => $"{Wizard.Fname} {Wizard.Name}";
        public int TotalPoints { get; set; }
    }
}
