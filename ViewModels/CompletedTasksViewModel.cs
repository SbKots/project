using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using tasklists.Models;

namespace tasklists.ViewModels
{
    public class CompletedTasksViewModel
    {
        public IReadOnlyList<TaskItem> CompletedTasks { get; }
        public ICommand GoBackCommand { get; }
        public ICommand DeleteAllCompletedCommand { get; }

        public CompletedTasksViewModel(IEnumerable<TaskItem> allTasks, System.Action goBack, System.Action deleteAll)
        {
            CompletedTasks = allTasks.Where(t => t.IsCompleted).ToList();
            GoBackCommand = new RelayCommand(goBack);
            DeleteAllCompletedCommand = new RelayCommand(deleteAll);
        }
    }
}