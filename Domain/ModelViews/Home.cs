using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MinimalAPI.Domain.DTOs.ModelViews
{
    public struct Home
    {
        public string Mensagem { get => "Bem vindo a nossa Home - Minimal API"; }

        public string Documentacao { get => "/swagger"; }
    }
}