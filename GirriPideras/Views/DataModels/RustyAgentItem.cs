using GirriPideras.Data;

namespace GirriPideras.Views.DataModels
{
    public class RustyAgentItem
    {
        public string Fname { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public Faculty? Faculty { get; set; }
        public int MissionsCount { get; set; }
    }
}
