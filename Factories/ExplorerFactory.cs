using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BestPracticesWorkshop.Factories
{
    internal class ExplorerFactory : VehicleFactory
    {
        public override Vehicle CreateVehicle()
        {
            return new VehicleBuilder()
                .ConMarca("Ford")
                .ConModelo("Explorer")
                .ConColor("Black")
                .Build();

        }
    }
}
