using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using TaskManagerDashboard.Commands;
using TaskManagerDashboard.Helper_INotify_;
using TaskManagerDashboard.Model;
using TaskManagerDashboard.Services;

namespace TaskManagerDashboard.ViewModel
{
    public class MainViewModel : ObservableBase
    {
        // This service is responsible for saving and loading tasks.json file
        private readonly JsonTaskService _taskService = new JsonTaskService();

        private string _newTaskTitle = string.Empty;
        private Priority _newTaskPriority = Priority.Medium;
        private string _selectedFilter = "All";
        private TaskItem _selectedTask = null;
        private string _searchText = string.Empty;
        private string _sortOption = "Default";

        public MainViewModel()
        {   
            List<TaskItem> savedTasks = _taskService.LoadTasks();

            AllTasks = new ObservableCollection<TaskItem>(savedTasks);
            AddTaskCommand = new RelayCommand(AddTask, CanAddTask);
            CompleteCommand = new RelayCommand(MarkComplete, CanMarkComplete);
            DeleteCommand = new RelayCommand(DeleteTask, CanDeleteTask);
            FilterChangeCommand = new RelayCommand(ChangeFilter);
            RefreshFilteredTasks();
        }
        public ObservableCollection<TaskItem> AllTasks { get; }

        private ObservableCollection<TaskItem> _filteredTasks;

        public ObservableCollection<TaskItem> FilteredTasks
        {
            get
            {
                return _filteredTasks;
            }
            private set
            {
                _filteredTasks = value;
                OnPropertyChanged(nameof(FilteredTasks));
            }
        }
        public string NewTaskTitle
        {
            get
            {
                return _newTaskTitle;
            }
            set
            {
                _newTaskTitle = value;
                OnPropertyChanged(nameof(NewTaskTitle));
            }
        }
        public Priority NewTaskPriority
        {
            get
            {
                return _newTaskPriority;
            }
            set
            {
                _newTaskPriority = value;
                OnPropertyChanged(nameof(NewTaskPriority));
            }
        }
        public string SearchText
        {
            get
            {
                return _searchText;
            }
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));

                RefreshFilteredTasks();
            }
        }

        public string SortOption
        {
            get
            {
                return _sortOption;
            }
            set
            {
                _sortOption = value;
                OnPropertyChanged(nameof(SortOption));

                RefreshFilteredTasks();
            }
        }
        public string[] SortOptions
        {
            get
            {
                string[] options = new string[]
                {
                    "All Tasks",
                    "Task Name(A-Z)",
                    "Task Name(Z-A)",
                    "Highest Priority First",
                    "Lowest Priority First"
                };
                return options;
            }
        }
        public Priority[] PriorityOptions
        {
            get
            {
                Priority[] options = new Priority[]
                {
                    Priority.Low,
                    Priority.Medium,
                    Priority.High
                };
                return options;
            }
        }
        public string SelectedFilter
        {
            get
            {
                return _selectedFilter;
            }
            set
            {
                _selectedFilter = value;
                OnPropertyChanged(nameof(SelectedFilter));
                RefreshFilteredTasks();
            }
        }
        public TaskItem SelectedTask
        {
            get
            {
                return _selectedTask;
            }
            set
            {
                _selectedTask = value;
                OnPropertyChanged(nameof(SelectedTask));
            }
        }
        public ICommand AddTaskCommand { get; }
        public ICommand CompleteCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand FilterChangeCommand { get; }

        // Total number of tasks
        public int TotalCount
        {
            get
            {
                return AllTasks.Count;
            }
        }

        // Number of tasks that are NOT yet completed
        public int PendingCount
        {
            get
            {
                int count = 0;
                foreach (TaskItem task in AllTasks)
                {
                    if (task.IsCompleted == false)
                    {
                        count = count + 1;
                    }
                }
                return count;
            }
        }

        // Number of tasks that ARE completed
        public int CompletedCount
        {
            get
            {
                int count = 0;
                foreach (TaskItem task in AllTasks)
                {
                    if (task.IsCompleted == true)
                    {
                        count = count + 1;
                    }
                }
                return count;
            }
        }
        private bool CanAddTask(object parameter)
        {
            if (string.IsNullOrWhiteSpace(NewTaskTitle))
            {
                return false; // title is empty — disable the button
            }
            return true;      // title has text — enable the button
        }
        private bool CanMarkComplete(object parameter)
        {
            if (SelectedTask == null)
            {
                return false;
            }

            if (SelectedTask.IsCompleted == true)
            {
                return false;
            }
            return true;
        }

        // Delete button: which only enabled when a task is selected
        private bool CanDeleteTask(object parameter)
        {
            if (SelectedTask == null)
            {
                return false;
            }
            return true;
        }

        // Runs when user clicks the Add Task button
        private void AddTask(object parameter)
        {
            TaskItem newTask = new TaskItem();
            newTask.Title = NewTaskTitle.Trim();
            newTask.Priority = NewTaskPriority;
            newTask.IsCompleted = false;

            AllTasks.Add(newTask);
            NewTaskTitle = string.Empty;
            Save();
            RefreshFilteredTasks();
            UpdateCounts();
        }

        private void MarkComplete(object parameter)
        {
            if (SelectedTask == null)
            {
                return;
            }
            SelectedTask.IsCompleted = true;
            Save();
            RefreshFilteredTasks();
            UpdateCounts();
        }
        private void DeleteTask(object parameter)
        {
            if (SelectedTask == null)
            {
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Are you sure you want to delete \"{SelectedTask.Title}\"?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                AllTasks.Remove(SelectedTask);

                Save();
                RefreshFilteredTasks();
                UpdateCounts();

                SelectedTask = null;
            }
        }
        private void ChangeFilter(object parameter)
        {
            if (parameter == null)
            {
                SelectedFilter = "All";
            }
            else
            {
                SelectedFilter = parameter.ToString();
            }
        }

        private void RefreshFilteredTasks()
        {
            // Start with every task in AllTasks
            IEnumerable<TaskItem> result = AllTasks;

            if (SelectedFilter == "Pending")
            {
                result = result.Where(FilterPending);
            }
            else if (SelectedFilter == "Completed")
            {
                result = result.Where(FilterCompleted);
            }

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                result = result.Where(MatchesSearch);
            }

            switch (SortOption)
            {
                case "Task Name(A-Z)":
                    result = result.OrderBy(SortByTitleAscending);
                    break;

                case "Task Name(Z-A)":
                    result = result.OrderByDescending(SortByTitleDescending);
                    break;

                case "Lowest Priority First":
                    result = result.OrderBy(SortByPriorityAscending);
                    break;

                case "Highest Priority First":
                    result = result.OrderByDescending(SortByPriorityDescending);
                    break;

                default:
                    break;
            }
            FilteredTasks = new ObservableCollection<TaskItem>(result);
        }

        private bool FilterPending(TaskItem task)
        {
            if (task.IsCompleted == false)
            {
                return true;
            }
            return false;
        }

        private bool FilterCompleted(TaskItem task)
        {
            if (task.IsCompleted == true)
            {
                return true;
            }
            return false;
        }

        private bool MatchesSearch(TaskItem task)
        {
            int position = task.Title.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase);
            if (position >= 0)
            {
                return true;
            }
            return false;
        }


        private string SortByTitleAscending(TaskItem task)
        {
            return task.Title;
        }

        private string SortByTitleDescending(TaskItem task)
        {
            return task.Title;
        }

        private Priority SortByPriorityAscending(TaskItem task)
        {
            return task.Priority;
        }

        private Priority SortByPriorityDescending(TaskItem task)
        {
            return task.Priority;
        }

        private void UpdateCounts()
        {
            OnPropertyChanged(nameof(TotalCount));
            OnPropertyChanged(nameof(PendingCount));
            OnPropertyChanged(nameof(CompletedCount));
        }

        private void Save()
        {
            _taskService.SaveTasks(AllTasks);
        }
    }
}