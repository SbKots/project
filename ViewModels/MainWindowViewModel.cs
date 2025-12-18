using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;
using System.Windows.Input;
using Avalonia.Controls;
using tasklists.Models;
using tasklists.Views;

namespace tasklists.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TaskItem> Tasks { get; } = new();
        private string _newTaskTitle = "";
        private string _newTaskDescription = "";
        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set { _newTaskTitle = value; OnPropertyChanged(); }
        }
        public string NewTaskDescription
        {
            get => _newTaskDescription;
            set { _newTaskDescription = value; OnPropertyChanged(); }
        }
        public TaskItem? SelectedTask { get; set; }

        public ICommand AddTaskCommand { get; }
        public ICommand RemoveCompletedTasksCommand { get; } // ← НОВАЯ КОМАНДА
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
            RemoveCompletedTasksCommand = new RelayCommand(RemoveCompletedTasks); // ← привязка
            EditTaskCommand = new RelayCommand(EditTask);
            ShowCompletedTasksCommand = new RelayCommand(ShowCompletedTasks);

            Tasks.Add(new TaskItem("Изучить Avalonia", "Создать первое приложение"));

            CurrentView = new MainPage { DataContext = this };
        }

        private void AddTask()
        {
            if (!string.IsNullOrWhiteSpace(NewTaskTitle))
            {
                Tasks.Add(new TaskItem(NewTaskTitle, NewTaskDescription));
                // ✅ Очищаем поля
                NewTaskTitle = "";
                NewTaskDescription = "";
            }
        }

        private void RemoveCompletedTasks()
        {
            // Удаляем ВСЕ выполненные задачи
            var completedTasks = Tasks.Where(t => t.IsCompleted).ToList();
            foreach (var task in completedTasks)
            {
                Tasks.Remove(task);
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