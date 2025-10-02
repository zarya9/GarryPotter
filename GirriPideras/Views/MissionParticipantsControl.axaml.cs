using Avalonia.Controls;

namespace GirriPideras.Views
{
    public partial class MissionParticipantsControl : UserControl
    {
        public MissionParticipantsControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
        }
    }
}

