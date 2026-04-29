using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ConveyorLib;

namespace ConveyorApp
{
    public class ConveyorViewModel : INotifyPropertyChanged
    {
        private readonly Conveyor _conveyor;

        public ConveyorViewModel(Conveyor conveyor)
        {
            _conveyor = conveyor;
            _conveyor.Start();
            // Подписка на изменения свойств конвейера (таймер или события)
            var timer = new System.Timers.Timer(100);
            timer.Elapsed += (s, e) => UpdateProperties();
            timer.Start();
        }

        public string Name => _conveyor.Name;
        public int ProducedCount => _conveyor.ProducedCount;
        public int Materials => _conveyor.Materials;
        public bool IsBroken => _conveyor.IsBroken;
        public bool IsOperating => _conveyor.IsOperating;

        private void UpdateProperties()
        {
            OnPropertyChanged(nameof(ProducedCount));
            OnPropertyChanged(nameof(Materials));
            OnPropertyChanged(nameof(IsBroken));
        }

        public ICommand ForceBreakdownCommand => new RelayCommand(_ => ForceBreakdown());

        private void ForceBreakdown()
        {
            // Используем рефлексию для доступа к полю _isBroken (демонстрация)
            var field = typeof(Conveyor).GetField("IsBroken", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null) field.SetValue(_conveyor, true);
            // Вызов события поломки через рефлексию
            var method = typeof(Conveyor).GetMethod("OnBreakdown", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            method?.Invoke(_conveyor, null);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object parameter) => _execute(parameter);
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}