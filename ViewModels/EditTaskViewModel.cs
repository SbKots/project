using System.Windows.Input;
using Avalonia.Controls;
using tasklists.Models;

namespace tasklists.ViewModels
{
    public class EditTaskViewModel
    {
        public TaskItem Task { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private Window _window;

        public EditTaskViewModel(TaskItem task, Window window)
        {
            Task = task;
            _window = window;

            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(Cancel);
        }

        private void Save() => _window.Close(true);
        private void Cancel() => _window.Close(false);
    }
}
