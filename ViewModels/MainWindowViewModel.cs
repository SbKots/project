using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Linq;
using Avalonia.Controls;
using tasklists.Models;
using tasklists.Views;

namespace tasklists.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TaskItem> Tasks { get; } = new();
        public string NewTaskTitle { get; set; } = "";
        public string NewTaskDescription { get; set; } = "";
        public TaskItem? SelectedTask { get; set; }

        public ICommand AddTaskCommand { get; }
        public ICommand RemoveTaskCommand { get; }
        public ICommand EditTaskCommand { get; }
        public ICommand ShowCompletedTasksCommand { get; }

        private object? _currentView;
        public object? CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public MainViewModel()
        {
            AddTaskCommand = new RelayCommand(AddTask);
            RemoveTaskCommand = new RelayCommand(RemoveTask);
            EditTaskCommand = new RelayCommand(EditTask);
            ShowCompletedTasksCommand = new RelayCommand(ShowCompletedTasks);

            Tasks.Add(new TaskItem("Изучить Avalonia", "Создать первое приложение"));

            // Устанавливаем начальную страницу
            CurrentView = new MainPage { DataContext = this };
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

            var window = new EditTaskWindow();
            var vm = new EditTaskViewModel(SelectedTask, window);
            window.DataContext = vm;

            if (Avalonia.Application.Current.ApplicationLifetime
                is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
            {
                window.ShowDialog(desktop.MainWindow);
            }
        }

        private void ShowCompletedTasks()
        {
            var page = new CompletedTasksPage();
            var vm = new CompletedTasksViewModel(Tasks, GoBack);
            page.DataContext = vm;
            CurrentView = page;
        }

        private void GoBack()
        {
            CurrentView = new MainPage { DataContext = this };
        }

        // INotifyPropertyChanged
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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