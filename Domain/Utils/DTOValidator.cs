using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MinimalAPI.Domain.DTOs;
using MinimalAPI.Domain.ModelViews;

namespace MinimalAPI.Domain.Utils
{
    public static class DTOValidator
    {
        public static ValidationErrors VehiclesDTOValidation(VehicleDTO vehicleDTO)
        {
            var validation = new ValidationErrors
            {
                Messages = new List<string>()
            };

            if (string.IsNullOrEmpty(vehicleDTO.Nome))
            {
                validation.Messages.Add("O nome não pode ser vazio");
            }

            if (string.IsNullOrEmpty(vehicleDTO.Marca))
            {
                validation.Messages.Add("A Marca não pode ficar em branco");
            }

            if (vehicleDTO.Ano < 1886)
            {
                validation.Messages.Add("Erro! Digite um valor válido para o Ano (Valores Superiores a 1886)!");
            }

            return validation;
        }

        public static ValidationErrors AdmnistratorDTOValidation(AdminstratorDTO adminstratorDTO)
        {
            var validation = new ValidationErrors
            {
                Messages = new List<string>()
            };

            if (string.IsNullOrEmpty(adminstratorDTO.Email))
            {
                validation.Messages.Add("Email não pode ser Vazio!");
            }
            if (string.IsNullOrEmpty(adminstratorDTO.Senha))
            {
                validation.Messages.Add("Senha não pode ser Vazia!");
            }
            if (string.IsNullOrEmpty(adminstratorDTO.Perfil))
            {
                validation.Messages.Add("Perfil não pode ser vazio!");
            }

            return validation;
        }
    }
}