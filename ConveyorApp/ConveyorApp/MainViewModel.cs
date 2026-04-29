using System.Collections.ObjectModel;
using System.Windows.Input;
using ConveyorLib;

namespace ConveyorApp
{
    public class MainViewModel
    {
        public ObservableCollection<ConveyorViewModel> Conveyors { get; } = new ObservableCollection<ConveyorViewModel>();

        public ICommand AddConveyorCommand => new RelayCommand(_ => AddConveyor());
        public ICommand RemoveConveyorCommand => new RelayCommand(_ => RemoveConveyor(), _ => SelectedConveyor != null);

        public ConveyorViewModel SelectedConveyor { get; set; }

        private int _nextId = 1;

        private void AddConveyor()
        {
            var conveyor = new Conveyor($"Конвейер {_nextId++}", 100);
            var loader = new Loader();
            var mechanic = new Mechanic();
            loader.Subscribe(conveyor);
            mechanic.Subscribe(conveyor);
            Conveyors.Add(new ConveyorViewModel(conveyor));
        }

        private void RemoveConveyor()
        {
            if (SelectedConveyor != null)
            {
                // Остановка и удаление
                var conveyor = Conveyors[Conveyors.IndexOf(SelectedConveyor)];
                // Рефлексия для доступа к полю _conveyor (упрощённо)
                var field = typeof(ConveyorViewModel).GetField("_conveyor", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var conv = field?.GetValue(conveyor) as Conveyor;
                conv?.Stop();
                Conveyors.Remove(conveyor);
            }
        }
    }
}