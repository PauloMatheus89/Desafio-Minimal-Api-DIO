using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MinimalAPI.Domain.DTOs
{
    public class AdminstratorDTO
    {
        public string Senha { get; set; }

        public string Email { get; set; }

        public string Perfil { get; set; }
    }
}