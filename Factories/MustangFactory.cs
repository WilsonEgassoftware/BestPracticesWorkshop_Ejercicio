using System;
using BestPracticesWorkshop.Models;

namespace BestPracticesWorkshop.Factories
{
	public class MustangFactory : VehicleFactory
	{
		public override Vehicle CreateVehicle()
		{
			return new VehicleBuilder()
				.ConMarca("Ford")
				.ConModelo("Mustang")
				.ConColor("Blue")
				.Build();
            
		}
	}
}