using System;
using System.Threading;
using System.Threading.Tasks;

namespace ConveyorLib
{
    public class Conveyor
    {
        private readonly Random _random = new Random();
        private readonly object _lock = new object();
        private readonly AutoResetEvent _materialsWaitHandle = new AutoResetEvent(false);
        private readonly AutoResetEvent _repairWaitHandle = new AutoResetEvent(false);
        private CancellationTokenSource _cts;
        private Task _productionTask;

        public event EventHandler MaterialsEmpty;
        public event EventHandler Breakdown;

        public string Name { get; }
        public int ProducedCount { get; private set; }
        public int Materials { get; private set; }
        public bool IsBroken { get; private set; }
        public bool IsOperating { get; private set; }

        public Conveyor(string name, int initialMaterials = 100)
        {
            Name = name;
            Materials = initialMaterials;
            IsBroken = false;
            IsOperating = false;
        }

        public void Start()
        {
            if (IsOperating) return;
            IsOperating = true;
            _cts = new CancellationTokenSource();
            _productionTask = Task.Run(() => ProductionLoop(_cts.Token));
        }

        public void Stop()
        {
            if (!IsOperating) return;
            IsOperating = false;
            _cts?.Cancel();
            _productionTask?.Wait(1000);
            _materialsWaitHandle.Set();
            _repairWaitHandle.Set();
        }

        private void ProductionLoop(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested && IsOperating)
            {
                // Проверка поломки (случайная)
                if (!IsBroken && _random.NextDouble() < 0.01) // 1% шанс поломки на цикл
                {
                    IsBroken = true;
                    OnBreakdown();
                }

                if (IsBroken)
                {
                    _repairWaitHandle.WaitOne(); // ждём ремонта
                    continue;
                }

                lock (_lock)
                {
                    if (Materials <= 0)
                    {
                        OnMaterialsEmpty();
                        _materialsWaitHandle.WaitOne(); // ждём дозагрузки
                        continue;
                    }

                    // Производство детали
                    Materials--;
                    ProducedCount++;
                }

                // Имитация времени производства
                Task.Delay(100, ct).Wait(ct);
            }
        }

        private void OnMaterialsEmpty() => MaterialsEmpty?.Invoke(this, EventArgs.Empty);
        private void OnBreakdown() => Breakdown?.Invoke(this, EventArgs.Empty);

        // Вызывается погрузчиком
        public void AddMaterials(int amount)
        {
            lock (_lock)
            {
                Materials += amount;
            }
            _materialsWaitHandle.Set(); // возобновляем конвейер
        }

        // Вызывается механиком
        public void Repair()
        {
            lock (_lock)
            {
                IsBroken = false;
            }
            _repairWaitHandle.Set();
        }
    }
}