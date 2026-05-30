using TaskManagerDashboard.Helper_INotify_;

namespace TaskManagerDashboard.Model
{
    public enum Priority
    {
        Low,
        Medium,
        High
    }
    public class TaskItem : ObservableBase
    {
        private string _title;
        private Priority _priority;
        private bool _isCompleted;

        // The name of the task
        public string Title
        {
            get
            {
                return _title;
            }
            set
            {
                _title = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        // The priority of the task — Low, Medium, or High
        public Priority Priority
        {
            get
            {
                return _priority;
            }
            set
            {
                _priority = value;
                OnPropertyChanged(nameof(Priority));
            }
        }

        // Whether the task has been completed or not
        public bool IsCompleted
        {
            get
            {
                return _isCompleted;
            }
            set
            {
                _isCompleted = value;
                OnPropertyChanged(nameof(IsCompleted));
            }
        }
    }
}
