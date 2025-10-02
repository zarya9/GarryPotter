using System;

namespace GirriPideras.Views.DataModels
{
    public class DuelTournamentItem
    {
        public string Title { get; set; } = string.Empty;
        public string Participants { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Type { get; set; } = string.Empty;
    }
}
