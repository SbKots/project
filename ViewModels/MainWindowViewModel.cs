using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia.Controls;
using tasklists.Models;

namespace tasklists.ViewModels
{
    public class MainViewModel
    {
        public ObservableCollection<TaskItem> Tasks { get; } = new();
        public string NewTaskTitle { get; set; } = "";
        public string NewTaskDescription { get; set; } = "";
        public TaskItem? SelectedTask { get; set; }

        public ICommand AddTaskCommand { get; }
        public ICommand RemoveTaskCommand { get; }
        public ICommand EditTaskCommand { get; }

        public MainViewModel()
        {
            AddTaskCommand = new RelayCommand(AddTask);
            RemoveTaskCommand = new RelayCommand(RemoveTask);
            EditTaskCommand = new RelayCommand(EditTask);

            Tasks.Add(new TaskItem("Изучить Avalonia", "Создать первое приложение"));
        }

        private void AddTask()
        {
            if (!string.IsNullOrWhiteSpace(NewTaskTitle))
            {
                Tasks.Add(new TaskItem(NewTaskTitle, NewTaskDescription));
                NewTaskTitle = "";
                NewTaskDescription = "";
            }
        }

        private void RemoveTask()
        {
            if (SelectedTask != null)
                Tasks.Remove(SelectedTask);
        }

        private void EditTask()
        {
            if (SelectedTask == null) return;

            var window = new Views.EditTaskWindow();
            var vm = new EditTaskViewModel(SelectedTask, window);
            window.DataContext = vm;

            if (Avalonia.Application.Current.ApplicationLifetime
                is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
            {
                window.ShowDialog(desktop.MainWindow);
            }
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly System.Action _execute;
        public RelayCommand(System.Action execute) => _execute = execute;
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => _execute();
        public event System.EventHandler? CanExecuteChanged;
    }
}
