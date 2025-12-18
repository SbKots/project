using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace tasklists.Views
{
    public partial class EditTaskWindow : Window
    {
        public EditTaskWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
