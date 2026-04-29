using System;
using System.Reflection;
using System.Threading.Tasks;

namespace ConveyorLib
{
    public class Mechanic : IMechanic
    {
        public void Subscribe(Conveyor conveyor)
        {
            conveyor.Breakdown += OnBreakdown;
        }

        private void OnBreakdown(object sender, EventArgs e)
        {
            var conveyor = sender as Conveyor;
            if (conveyor != null)
            {
                // Используем рефлексию для вызова метода Repair
                RepairViaReflection(conveyor);
            }
        }

        private void RepairViaReflection(Conveyor conveyor)
        {
            // Рефлексия: получаем метод Repair и вызываем его
            MethodInfo repairMethod = typeof(Conveyor).GetMethod("Repair", BindingFlags.Public | BindingFlags.Instance);
            if (repairMethod != null)
            {
                // Имитация времени ремонта (задержка)
                Task.Delay(500).Wait();
                repairMethod.Invoke(conveyor, null);
            }
        }

        // Явная реализация интерфейса (не используется напрямую, но требуется)
        void IMechanic.Repair(Conveyor conveyor)
        {
            RepairViaReflection(conveyor);
        }
    }
}