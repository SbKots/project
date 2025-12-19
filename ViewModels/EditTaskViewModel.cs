using System.Windows.Input;
using Avalonia.Controls;
using tasklists.Models;

namespace tasklists.ViewModels
{
    public class EditTaskViewModel
    {
        private readonly TaskItem _originalTask;
        public TaskItem EditedTask { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private readonly Window _window;

        public EditTaskViewModel(TaskItem originalTask, Window window)
        {
            _originalTask = originalTask;
            _window = window;

            EditedTask = new TaskItem(originalTask.Title ?? "", originalTask.Description ?? "")
            {
                IsCompleted = originalTask.IsCompleted
            };

            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(Cancel);
        }

        private void Save()
        {
            _originalTask.Title = EditedTask.Title;
            _originalTask.Description = EditedTask.Description;
            _originalTask.IsCompleted = EditedTask.IsCompleted;
            _window.Close(true);
        }

        private void Cancel()
        {
            _window.Close(false);
        }
    }
}