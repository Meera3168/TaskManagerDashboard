using System;
using System.Windows.Input;

namespace TaskManagerDashboard.Commands
{
    public class RelayCommand : ICommand
    {
     
        private Action<object> executeMethod;
        private Func<object, bool> canExecuteMethod;
        public RelayCommand(Action<object> executeMethod, Func<object, bool> canExecuteMethod = null)
        {
            if (executeMethod == null)
            {
                throw new ArgumentNullException("executeMethod cannot be null");
            }
            this.executeMethod = executeMethod;
            this.canExecuteMethod = canExecuteMethod;
        }
        public event EventHandler CanExecuteChanged
        {
            add
            {
                CommandManager.RequerySuggested += value;
            }
            remove
            {
                CommandManager.RequerySuggested -= value;
            }
        }
        public bool CanExecute(object parameter)
        {
            if (canExecuteMethod == null)
            {
                return true;
            }
            bool result = canExecuteMethod(parameter);
            return result;
        }
        public void Execute(object parameter)
        {
            executeMethod(parameter);
        }
    }
}