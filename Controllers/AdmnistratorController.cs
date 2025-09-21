using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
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
    [Tags("Admnistrator")]
     // 🔒 exige JWT válido em todas as ações do controller
    public class AdmnistratorController : ControllerBase
    {
        private readonly JwtServices _jwtServices;
        private readonly IAdmnistratorServices _admnistratorService;

        public AdmnistratorController(IAdmnistratorServices admnistratorServices, JwtServices jwtServices)
        {
            _admnistratorService = admnistratorServices;
            _jwtServices = jwtServices;

        }

        [AllowAnonymous] // ❌ exceção: este endpoint NÃO exige token
        [HttpPost("LoginAdmnistrator")]
        public IActionResult LoginAdmnistrator([FromBody] LoginDTO loginDTO)
        {
            var adm = _admnistratorService.Login(loginDTO);

            string token = _jwtServices.GenerateJwtToken(adm);

            if (_admnistratorService.Login(loginDTO) != null)
            {
                return Ok(new LoggedAdmnistrator
                {
                    Email = adm.Email,
                    Perfil = adm.Perfil,
                    Token = token
                });
            }
            else
            {
                return Unauthorized();
            }
        }

        [Authorize(Roles = "adm,Editor")]
        [HttpPost("IncludeAdmnistrator")]
        public IActionResult Create([FromBody] AdminstratorDTO adminstratorDTO)
        {
            var validationErrors = DTOValidator.AdmnistratorDTOValidation(adminstratorDTO);

            if (validationErrors.Messages.Count > 0)
            {
                return BadRequest(validationErrors);
            }

            var newAdmnistrator = new Administrator
            {
                Email = adminstratorDTO.Email,
                Senha = adminstratorDTO.Senha,
                Perfil = adminstratorDTO.Perfil
            };

            _admnistratorService.Create(newAdmnistrator);

            return CreatedAtAction(nameof(Create), new { id = newAdmnistrator.Id }, newAdmnistrator);
        }

        //Por meio dessas roles, e por meio do token jwt, definimos quem pode ter acesso a determinadas rotas
        [Authorize(Roles = "adm")]
        [HttpPut("UpdateAdmnistrator/{id}")]
        public IActionResult UpdateAdmnistrator([FromBody] AdminstratorDTO adminstratorDTO, int id)
        {
            var validation = DTOValidator.AdmnistratorDTOValidation(adminstratorDTO);

            if (validation.Messages.Count > 0)
            {
                return BadRequest();
            }

            var administrator = new Administrator
            {
                Email = adminstratorDTO.Email,
                Senha = adminstratorDTO.Senha,
                Perfil = adminstratorDTO.Perfil
            };

            _admnistratorService.UpdateAdmnistrator(id, administrator);

            return Ok();
        }

        [Authorize(Roles = "adm")]
        [HttpDelete("DeleteAdmnistrator/{id}")]
        public IActionResult DeleteAdmnistrator(int id)
        {
            var administrator = _admnistratorService.GetByIdForDelete(id);

            _admnistratorService.Delete(administrator);

            return Ok();
        }

        [Authorize(Roles = "adm,Editor,Programador")]
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            var administrator = _admnistratorService.GetById(id);

            if (administrator is null)
            {
                return NotFound();
            }

            return Ok(administrator);
        }

        [Authorize(Roles = "adm,Editor,Programador")]
        [HttpGet("GetAllAdmnistrators")]
        public IActionResult GetAllVehicles(int pagina = 1)
        {
            var administrators = _admnistratorService.GetAllAdmnistrators(pagina);

            return Ok(administrators);
        }


    }
}