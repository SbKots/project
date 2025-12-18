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
        private readonly ObservableCollection<TaskItem> _allTasks = new();
        public ObservableCollection<TaskItem> Tasks => _allTasks;

        private readonly ObservableCollection<TaskItem> _visibleTasks = new();
        public ObservableCollection<TaskItem> VisibleTasks => _visibleTasks;

        private bool _areCompletedHidden = false;
        public bool AreCompletedHidden
        {
            get => _areCompletedHidden;
            set
            {
                if (_areCompletedHidden != value)
                {
                    _areCompletedHidden = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(HideCompletedButtonText));
                    RefreshVisibleTasks();
                }
            }
        }

        public string HideCompletedButtonText =>
            AreCompletedHidden ? "Показать выполненные" : "Скрыть выполненные";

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
        public ICommand ToggleHideCompletedCommand { get; }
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
            ToggleHideCompletedCommand = new RelayCommand(ToggleHideCompleted);
            EditTaskCommand = new RelayCommand(EditTask);
            ShowCompletedTasksCommand = new RelayCommand(ShowCompletedTasks);

            _allTasks.CollectionChanged += OnTasksCollectionChanged;

            _allTasks.Add(new TaskItem("Изучить Avalonia", "Создать первое приложение"));
            RefreshVisibleTasks();

            CurrentView = new MainPage { DataContext = this };
        }

        private void OnTasksCollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (TaskItem item in e.NewItems)
                {
                    item.PropertyChanged += OnTaskPropertyChanged;
                }
            }
            if (e.OldItems != null)
            {
                foreach (TaskItem item in e.OldItems)
                {
                    item.PropertyChanged -= OnTaskPropertyChanged;
                }
            }
            RefreshVisibleTasks();
        }

        private void OnTaskPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(TaskItem.IsCompleted))
            {
                RefreshVisibleTasks();
            }
        }

        private void RefreshVisibleTasks()
        {
            var source = _areCompletedHidden
                ? _allTasks.Where(t => !t.IsCompleted)
                : _allTasks;

            _visibleTasks.Clear();
            foreach (var t in source)
                _visibleTasks.Add(t);
        }

        private void ToggleHideCompleted()
        {
            AreCompletedHidden = !AreCompletedHidden;
        }

        private void AddTask()
        {
            if (!string.IsNullOrWhiteSpace(NewTaskTitle))
            {
                var task = new TaskItem(NewTaskTitle, NewTaskDescription);
                task.PropertyChanged += OnTaskPropertyChanged;
                _allTasks.Add(task);
                NewTaskTitle = "";
                NewTaskDescription = "";
            }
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
            var vm = new CompletedTasksViewModel(_allTasks, GoBack, DeleteAllCompleted);
            page.DataContext = vm;
            CurrentView = page;
        }

        private void DeleteAllCompleted()
        {
            var completed = _allTasks.Where(t => t.IsCompleted).ToList();
            foreach (var task in completed)
            {
                _allTasks.Remove(task);
                task.PropertyChanged -= OnTaskPropertyChanged;
            }
        }

        private void GoBack()
        {
            CurrentView = new MainPage { DataContext = this };
        }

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