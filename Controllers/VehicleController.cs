using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MinimalAPI.Domain.DTOs;
using MinimalAPI.Domain.Entities;
using MinimalAPI.Domain.Interfaces;
using MinimalAPI.Domain.ModelViews;
using MinimalAPI.Domain.Services;
using MinimalAPI.Domain.Utils;

namespace MinimalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Tags("Vehicles")] //Mesma função do with tags, porem para controllers
    public class VehicleController : ControllerBase
    {

        public VehicleController(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;
        }
        public readonly IVehicleService _vehicleService;

        [HttpPost("IncludeVehicle")]
        public ActionResult<Vehicle> IncludeVehicle([FromBody] VehicleDTO vehicleDTO)
        {
            var validation = DTOValidator.VehiclesDTOValidation(vehicleDTO);

            if (validation.Messages.Count > 0)
            {
                return BadRequest(validation);
            }

            var vehicle = new Vehicle
            {
                Nome = vehicleDTO.Nome,
                Marca = vehicleDTO.Marca,
                Ano = vehicleDTO.Ano
            };

            _vehicleService.IncludeVehicle(vehicle);

            return CreatedAtAction(nameof(IncludeVehicle), new { id = vehicle.Id }, vehicle);
        }

        [HttpDelete("DeleteVehicle/{id}")]
        public ActionResult<Vehicle> DeleteVehicle(int id)
        {
            var vehicle = _vehicleService.GetById(id);

            _vehicleService.DeleteVehicle(vehicle);

            return NoContent();
        }

        [HttpGet("GetById/{id}")]
        public ActionResult<Vehicle> GetById(int id)
        {
            var vehicle = _vehicleService.GetById(id);

            if (vehicle is null)
            {
                return NotFound();
            }

            return Ok(vehicle);
        }

        [HttpPut("UpdateVehicle/{id}")]
        public ActionResult<Vehicle> UpdateVehicle([FromBody] VehicleDTO vehicleDto, int id)
        {
            var validation = DTOValidator.VehiclesDTOValidation(vehicleDto);

            if (validation.Messages.Count > 0)
            {
                return BadRequest(validation);
            }

            var vehicle = new Vehicle
            {
                Nome = vehicleDto.Nome,
                Marca = vehicleDto.Marca,
                Ano = vehicleDto.Ano
            };

            _vehicleService.UpdateVehicle(id, vehicle);

            return Ok();
        }

        [HttpGet("GetAllVehicles")]
        public ActionResult<Vehicle> GetAllVehicles([FromQuery] int? pagina)
        {
            var vehicles = _vehicleService.GetAllVehicle((int)pagina);

            return Ok(vehicles);
        }

    }
}