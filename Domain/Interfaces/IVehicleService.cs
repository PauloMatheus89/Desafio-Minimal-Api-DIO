using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MinimalAPI.Domain.Entities;

namespace MinimalAPI.Domain.Interfaces
{
    public interface IVehicleService
    {
        List<Vehicle> GetAllVehicle(int? pagina = 1, string? nome = null, string? marca = null);
        Vehicle GetById(int id);
        void IncludeVehicle(Vehicle vehicle);
        void UpdateVehicle(int id, Vehicle vehicle);
        void DeleteVehicle(Vehicle vehicle);
    }
}