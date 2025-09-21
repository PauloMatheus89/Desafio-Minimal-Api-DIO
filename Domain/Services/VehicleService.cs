using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MinimalAPI.Domain.Entities;
using MinimalAPI.Domain.Interfaces;
using MinimalAPI.Infrastructure.DataBases;

namespace MinimalAPI.Domain.Services
{
    public class VehicleService : IVehicleService
    {

        private readonly Context context;

        public VehicleService(Context _context)
        {
            context = _context;
        }

        public void DeleteVehicle(Vehicle vehicle)
        {
            context.Vehicles.Remove(vehicle);
            context.SaveChanges();
        }

        public List<Vehicle> GetAllVehicle(int? pagina = 1, string nome = null, string marca = null)
        {
             // Cria uma consulta (query) para a tabela Vehicles sem executar ainda (IQueryable)
            var query = context.Vehicles.AsQueryable();

            // Se o parâmetro 'nome' não for nulo nem vazio, aplica um filtro "LIKE"
            if (!string.IsNullOrEmpty(nome))
            {
                 // Filtra veículos cujo Nome contenha o texto passado
                query = query.Where(v => EF.Functions.Like(v.Nome.ToLower(), $"%{nome}%"));
            }

            // Define o número fixo de itens por página
            int itensPorPagina = 10;

            if (pagina != null)
            {
                // Pula os itens das páginas anteriores e pega só os da página pedida
                query = query.Skip(((int)pagina - 1) * itensPorPagina).Take(itensPorPagina);
            }
            // Executa a query no banco e retorna como lista
            return query.ToList();
        }

        public Vehicle GetById(int id)
        {
            var vehicle = context.Vehicles.Find(id);
            return vehicle;
        }

        public void IncludeVehicle(Vehicle vehicle)
        {
            context.Vehicles.Add(vehicle);
            context.SaveChanges();
        }

        public void UpdateVehicle(int id, Vehicle vehicle)
        {
            var updatedVehicle = context.Vehicles.Find(id);

            if (updatedVehicle == null)
            {
                System.Console.WriteLine("Vehicle not found!");
            }

            updatedVehicle.Nome = vehicle.Nome;
            updatedVehicle.Marca = vehicle.Marca;
            updatedVehicle.Ano = vehicle.Ano;

            context.SaveChanges();
        }
    }
}