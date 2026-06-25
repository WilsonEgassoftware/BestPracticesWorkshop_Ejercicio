using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BestPracticesWorkshop.Factories
{
    internal class EscapeFactory : VehicleFactory
    {
        public override Vehicle CreateVehicle()
        {
            return new VehicleBuilder()
                .ConMarca  ("Ford")
                .ConModelo("Escape")
                .ConColor("White")
                .Build();
            
        }   
    }
}
