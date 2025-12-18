using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace tasklists.Views
{
    public partial class CompletedTasksPage : UserControl
    {
        public CompletedTasksPage()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}