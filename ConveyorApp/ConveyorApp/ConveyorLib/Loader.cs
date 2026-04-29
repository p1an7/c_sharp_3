using System;

namespace ConveyorLib
{
    public class Loader
    {
        private readonly int _batchSize;

        public Loader(int batchSize = 100)
        {
            _batchSize = batchSize;
        }

        public void Subscribe(Conveyor conveyor)
        {
            conveyor.MaterialsEmpty += OnMaterialsEmpty;
        }

        private void OnMaterialsEmpty(object sender, EventArgs e)
        {
            var conveyor = sender as Conveyor;
            if (conveyor != null)
            {
                // Имитация загрузки материалов
                conveyor.AddMaterials(_batchSize);
            }
        }
    }
}