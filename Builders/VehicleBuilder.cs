using BestPracticesWorkshop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BestPracticesWorkshop.Builders
{
    public class VehicleBuilder
    {
        public VehicleBuilder()
        {
            Reset();
        } 
        public void Reset()
        {
            _vehicle = new Vehicle
            {
                //Requerimiento para agregar la fecha
                Año = DateTime.Now.Year,
                Marca = "Generico",
                Color = "Blanco"
            };
            for (int i= 1; i <= 20; i++)
            {
                _vehicle.PropiedadesPorDefecto.Add($"PropiedadDefecto_{i}", $"Valor_Siguiente_Sprint_{i}");
            }
            public VehicleBuilder ConMarca(string marca){

            _vehicle.Marca = marca;
            return this;
            }
            
            public VehicleBuilder ConModelo (string modelo)
            {

             _vehicle.Modelo = modelo;
              return this;
            }
            
            public VehicleBuilder ConAño (int año) { 
              
            {
              _vehicle.Año = año;
                return this;

            }
             public Vehicle Build()
             {
               Vehicle productoTerminado = _vehicle;
               Reset();
            return productoTerminado;

             }

        }

        
             

    

}
