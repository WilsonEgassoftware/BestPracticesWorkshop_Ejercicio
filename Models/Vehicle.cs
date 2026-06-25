using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BestPracticesWorkshop.Models
{
    internal class Vehicle
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Color { get; set; }
        public int Año { get; set; } 


        public Dictionary <string,object> PropiedadesPorDefecto { get; set; } = new Dictionary<string, object>();

        public void MostrarDetalles()
        {
            Console.WriteLine($"Marca: {Marca} | Modelo: {Modelo} | Color: {Color} | Año: {Año}");
            if (PropiedadesPorDefecto.Count > 0)
                { 
                Console.WriteLine("Propiedades adicionales por defecto aplicadas.");
            }

        }
}}
