using BestPracticesWorkshop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BestPracticesWorkshop.Repositories
{
    internal interface IVehicleRepository
    {
        void Add(Vehicle vehicle);
        IEnumerable<Vehicle> GetAll();
    }
}
